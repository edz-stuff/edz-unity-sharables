using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace EdzUtils
{
    /// <summary>
    /// The strip of buttons in the Project window's toolbar, just right of the "+" button:
    /// back / forward arrows, then one button per bookmarked folder.
    ///
    /// It is a UI Toolkit element laid on top of the Project window (see ProjectNavBarInjector
    /// for how it gets there). The bar itself ignores the mouse; only its buttons catch
    /// clicks, so the Project window's own toolbar underneath still works around them.
    /// </summary>
    public class ProjectNavBar : VisualElement
    {
        /// <summary>Name used to find an existing bar, so a window never gets two.</summary>
        public const string ElementName = "EdzUtils-ProjectNavBar";

        // Layout, in editor points. These place the bar inside Unity's own toolbar, so they
        // depend on Unity's layout rather than on gameplay: kept here, next to the code they fit.
        private const float LeftOffset = 36f;       // just right of the "+ ▾" button
        private const float RightReserve = 300f;     // room kept free for the search field and its buttons
        private const float ToolbarHeight = 20f;
        private const float ArrowWidth = 22f;
        private const float GapAfterArrows = 6f;
        private const float IconSize = 14f;          // folder icon on a bookmark button
        private const float IconGap = 2f;            // between that icon and the folder name
        private const long WidthCheckMs = 500;

        private readonly EditorWindow window;
        private readonly ToolbarButton backButton;
        private readonly ToolbarButton forwardButton;
        private readonly VisualElement bookmarkRow;

        public ProjectNavBar(EditorWindow window)
        {
            this.window = window;
            name = ElementName;

            style.position = Position.Absolute;
            style.top = 0f;
            style.left = LeftOffset;
            style.height = ToolbarHeight;
            style.flexDirection = FlexDirection.Row;
            style.overflow = Overflow.Hidden;
            pickingMode = PickingMode.Ignore;

            backButton = MakeArrowButton("‹", SelectionHistory.GoBack);
            forwardButton = MakeArrowButton("›", SelectionHistory.GoForward);
            forwardButton.style.marginRight = GapAfterArrows;
            Add(backButton);
            Add(forwardButton);

            bookmarkRow = new VisualElement();
            bookmarkRow.style.flexDirection = FlexDirection.Row;
            bookmarkRow.pickingMode = PickingMode.Ignore;
            Add(bookmarkRow);

            RegisterCallback<AttachToPanelEvent>(OnAttach);
            RegisterCallback<DetachFromPanelEvent>(OnDetach);

            // The window can be resized at any time; keep the bar clear of the search field.
            schedule.Execute(UpdateMaxWidth).Every(WidthCheckMs);
        }

        private void OnAttach(AttachToPanelEvent attachEvent)
        {
            FolderBookmarkData.Changed += RebuildBookmarks;
            SelectionHistory.Changed += RefreshArrows;
            RebuildBookmarks();
            RefreshArrows();
            UpdateMaxWidth();
        }

        private void OnDetach(DetachFromPanelEvent detachEvent)
        {
            FolderBookmarkData.Changed -= RebuildBookmarks;
            SelectionHistory.Changed -= RefreshArrows;
        }

        private static ToolbarButton MakeArrowButton(string label, Action onClick)
        {
            ToolbarButton button = new ToolbarButton(onClick);
            button.text = label;
            button.style.width = ArrowWidth;
            button.style.unityTextAlign = TextAnchor.MiddleCenter;
            button.style.unityFontStyleAndWeight = FontStyle.Bold;
            button.style.fontSize = 14;
            return button;
        }

        /// <summary>Greys out an arrow when there is nowhere to go, and names the target in its tooltip.</summary>
        private void RefreshArrows()
        {
            Object back = SelectionHistory.PeekBack();
            Object forward = SelectionHistory.PeekForward();

            backButton.SetEnabled(back != null);
            forwardButton.SetEnabled(forward != null);

            backButton.tooltip = back != null ? $"Back to {back.name} (Alt+Left)" : "Back (Alt+Left)";
            forwardButton.tooltip = forward != null ? $"Forward to {forward.name} (Alt+Right)" : "Forward (Alt+Right)";
        }

        private void RebuildBookmarks()
        {
            bookmarkRow.Clear();

            foreach (string guid in FolderBookmarkData.Guids)
            {
                bookmarkRow.Add(MakeBookmarkButton(guid));
            }
        }

        /// <summary>
        /// One bookmark: folder icon + folder name. Left-click opens the folder,
        /// right-click offers "Delete Bookmark". A folder that was deleted shows greyed
        /// as "Missing folder", so you can still right-click it away.
        /// </summary>
        private VisualElement MakeBookmarkButton(string guid)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            bool folderExists = AssetDatabase.IsValidFolder(path);

            ToolbarButton button = new ToolbarButton(() => OpenFolder(guid));
            button.tooltip = folderExists ? path : $"This folder no longer exists (GUID {guid}). Right-click to delete.";
            button.style.flexShrink = 0f;
            button.style.flexDirection = FlexDirection.Row;
            button.style.alignItems = Align.Center;

            // A small icon of our own instead of the button's built-in iconImage, which
            // stretches the folder icon to its full texture size and makes the button wide.
            Image icon = new Image();
            icon.image = folderExists ? AssetDatabase.GetCachedIcon(path) : null;
            icon.scaleMode = ScaleMode.ScaleToFit;
            icon.style.width = IconSize;
            icon.style.height = IconSize;
            icon.style.flexShrink = 0f;
            icon.style.marginRight = IconGap;
            icon.pickingMode = PickingMode.Ignore;
            button.Add(icon);

            Label label = new Label(folderExists ? System.IO.Path.GetFileName(path) : "Missing folder");
            label.style.paddingLeft = 0f;
            label.style.paddingRight = 0f;
            label.pickingMode = PickingMode.Ignore;
            button.Add(label);

            if (!folderExists)
                button.style.opacity = 0.5f;

            button.RegisterCallback<PointerUpEvent>(pointerEvent =>
            {
                bool isRightClick = pointerEvent.button == (int)MouseButton.RightMouse;
                if (!isRightClick)
                    return;

                GenericMenu menu = new GenericMenu();
                menu.AddItem(new GUIContent("Delete Bookmark"), false, () => FolderBookmarkData.Remove(guid));
                menu.ShowAsContext();
                pointerEvent.StopPropagation();
            });

            return button;
        }

        /// <summary>
        /// Selects the folder and shows its contents in this Project window, the same as
        /// double-clicking it. Unity has no public call for "show this folder", so we call
        /// the Project window's own (internal) ShowFolderContents. If a future Unity renames
        /// it, we fall back to selecting and highlighting the folder.
        /// </summary>
        private void OpenFolder(string guid)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Object folder = AssetDatabase.LoadAssetAtPath<Object>(path);
            if (folder == null)
            {
                NavLog.Warning($"Bookmarked folder {guid} no longer exists.");
                return;
            }

            Selection.activeObject = folder;

            if (!TryShowFolderContents(folder))
                EditorGUIUtility.PingObject(folder);
        }

        private bool TryShowFolderContents(Object folder)
        {
            try
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

                foreach (MethodInfo method in window.GetType().GetMethods(flags))
                {
                    ParameterInfo[] parameters = method.GetParameters();
                    bool isMatch = method.Name == "ShowFolderContents"
                        && parameters.Length == 2
                        && parameters[1].ParameterType == typeof(bool);
                    if (!isMatch)
                        continue;

                    object folderId = MakeFolderId(folder, parameters[0].ParameterType);
                    if (folderId == null)
                        continue;

                    method.Invoke(window, new object[] { folderId, true });
                    return true;
                }

                NavLog.Warning("Project window has no ShowFolderContents in this Unity version; only selecting the folder.");
                return false;
            }
            catch (Exception exception)
            {
                NavLog.Error($"Could not open folder {folder.name} in the Project window. {exception.Message}");
                return false;
            }
        }

        /// <summary>
        /// The folder's ID in the form the method wants: an int instance ID in older Unity,
        /// an EntityId in newer Unity (6.2+). Null if neither fits.
        /// </summary>
        private static object MakeFolderId(Object folder, Type idType)
        {
            if (idType == typeof(int))
                return folder.GetInstanceID();

            MethodInfo getEntityId = typeof(Object).GetMethod("GetEntityId", BindingFlags.Instance | BindingFlags.Public);
            if (getEntityId != null && getEntityId.ReturnType == idType)
                return getEntityId.Invoke(folder, null);

            return null;
        }

        /// <summary>Stops the bar before the search field, however wide the window is.</summary>
        private void UpdateMaxWidth()
        {
            if (window == null)
                return;

            style.maxWidth = Mathf.Max(0f, window.position.width - LeftOffset - RightReserve);
        }
    }
}
