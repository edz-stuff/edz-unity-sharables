using System;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEditorInternal;

namespace EdzUtils
{
    /// <summary>
    /// The ways to step through <see cref="SelectionHistory"/> besides the arrow buttons:
    ///
    /// - Keyboard: Alt+Left / Alt+Right. These are registered with Unity's Shortcut Manager
    ///   (Edit > Shortcuts, under "EdzUtils"), so they can be rebound there. Arrow keys sit in
    ///   the same place on AZERTY and QWERTY.
    /// - Mouse thumb buttons (back/forward), while the mouse is over the Inspector or the
    ///   Project window. Unity's own UI does not pass these buttons on, so on Windows we ask
    ///   Windows directly whether they are down, a few times per second, from the editor loop.
    /// </summary>
    [InitializeOnLoad]
    public static class SelectionHistoryInput
    {
        /// <summary>Windows' codes for the mouse thumb buttons (XBUTTON1 = back, XBUTTON2 = forward).</summary>
        private const int MouseBackKey = 0x05;
        private const int MouseForwardKey = 0x06;

        /// <summary>The editor windows over which the thumb buttons work (internal Unity types, matched by name).</summary>
        private static readonly string[] windowTypeNames =
        {
            "UnityEditor.InspectorWindow",
            "UnityEditor.PropertyEditor",
            "UnityEditor.ProjectBrowser",
        };

        /// <summary>Whether each thumb button was down on the previous check, so one press steps once.</summary>
        private static bool backWasDown;
        private static bool forwardWasDown;

        static SelectionHistoryInput()
        {
#if UNITY_EDITOR_WIN
            EditorApplication.update -= PollMouseButtons;
            EditorApplication.update += PollMouseButtons;
#endif
        }

        [Shortcut("EdzUtils/Navigate Back", UnityEngine.KeyCode.LeftArrow, ShortcutModifiers.Alt)]
        private static void NavigateBack()
        {
            SelectionHistory.GoBack();
        }

        [Shortcut("EdzUtils/Navigate Forward", UnityEngine.KeyCode.RightArrow, ShortcutModifiers.Alt)]
        private static void NavigateForward()
        {
            SelectionHistory.GoForward();
        }

#if UNITY_EDITOR_WIN
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int key);

        /// <summary>
        /// Runs every editor update. Steps back/forward on the moment a thumb button goes
        /// down, but only when Unity is the active app and the mouse is over a window we want.
        /// </summary>
        private static void PollMouseButtons()
        {
            try
            {
                bool backIsDown = IsKeyDown(MouseBackKey);
                bool forwardIsDown = IsKeyDown(MouseForwardKey);

                bool backPressed = backIsDown && !backWasDown;
                bool forwardPressed = forwardIsDown && !forwardWasDown;

                backWasDown = backIsDown;
                forwardWasDown = forwardIsDown;

                if (!backPressed && !forwardPressed)
                    return;

                if (!InternalEditorUtility.isApplicationActive || !IsMouseOverNavigableWindow())
                    return;

                if (backPressed)
                    SelectionHistory.GoBack();
                else
                    SelectionHistory.GoForward();
            }
            catch (Exception exception)
            {
                // Stop polling rather than log the same error every frame.
                EditorApplication.update -= PollMouseButtons;
                NavLog.Error($"Mouse back/forward buttons switched off after an error. {exception.Message}");
            }
        }

        /// <summary>The top bit of GetAsyncKeyState means "down right now".</summary>
        private static bool IsKeyDown(int key)
        {
            return (GetAsyncKeyState(key) & 0x8000) != 0;
        }

        private static bool IsMouseOverNavigableWindow()
        {
            EditorWindow window = EditorWindow.mouseOverWindow;
            if (window == null)
                return false;

            string typeName = window.GetType().FullName;
            return Array.IndexOf(windowTypeNames, typeName) >= 0;
        }
#endif
    }
}
