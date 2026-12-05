using UnityEngine;
using UnityEditor;

namespace EdzUtils
{
    [InitializeOnLoad]
    public static class FolderColorDrawer
    {
        private const float ListViewMaxHeight = 20f;
        private const float UnderlayAlphaDark = 0.25f;
        private const float UnderlayAlphaLight = 0.30f;
        private const float LabelPadding = 2f;

        static FolderColorDrawer()
        {
            EditorApplication.projectWindowItemOnGUI -= OnProjectWindowItemGUI;
            EditorApplication.projectWindowItemOnGUI += OnProjectWindowItemGUI;
        }

        private static void OnProjectWindowItemGUI(string guid, Rect selectionRect)
        {
            int colorIndex;
            if (!FolderColorData.TryGetColor(guid, out colorIndex))
                return;

            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!AssetDatabase.IsValidFolder(path))
                return;

            Color color = FolderColorPalette.GetColor(colorIndex);
            string folderName = System.IO.Path.GetFileName(path);

            if (selectionRect.height <= ListViewMaxHeight)
            {
                DrawListView(selectionRect, color, folderName);
            }
            else
            {
                DrawTileView(selectionRect, color, folderName);
            }
        }

        private static void DrawListView(Rect selectionRect, Color color, string folderName)
        {
            float iconSize = selectionRect.height;
            float labelX = selectionRect.x + iconSize + LabelPadding;
            GUIContent labelContent = new GUIContent(folderName);
            float labelWidth = EditorStyles.label.CalcSize(labelContent).x;

            Rect labelRect = new Rect(
                labelX - LabelPadding,
                selectionRect.y,
                labelWidth + LabelPadding * 2f,
                selectionRect.height
            );

            float alpha = EditorGUIUtility.isProSkin ? UnderlayAlphaDark : UnderlayAlphaLight;
            Color underlay = new Color(color.r, color.g, color.b, alpha);
            EditorGUI.DrawRect(labelRect, underlay);
        }

        private static void DrawTileView(Rect selectionRect, Color color, string folderName)
        {
            GUIContent labelContent = new GUIContent(folderName);
            float labelWidth = EditorStyles.label.CalcSize(labelContent).x;
            float labelHeight = EditorStyles.label.CalcSize(labelContent).y;

            float labelX = selectionRect.x + (selectionRect.width - labelWidth) * 0.5f;
            float labelY = selectionRect.yMax - labelHeight;

            Rect labelRect = new Rect(
                labelX - LabelPadding,
                labelY,
                labelWidth + LabelPadding * 2f,
                labelHeight
            );

            float alpha = EditorGUIUtility.isProSkin ? UnderlayAlphaDark : UnderlayAlphaLight;
            Color underlay = new Color(color.r, color.g, color.b, alpha);
            EditorGUI.DrawRect(labelRect, underlay);
        }
    }
}
