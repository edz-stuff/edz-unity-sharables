using UnityEngine;
using UnityEditor;

namespace EdzUtils
{
    public class FolderColorPickerWindow : EditorWindow
    {
        private const float SwatchSize = 28f;
        private const float Spacing = 4f;
        private const float Padding = 8f;
        private const float ClearButtonHeight = 22f;
        private const float BorderSize = 2f;

        private string[] targetGuids;

        public static void Open(string[] guids)
        {
            FolderColorPickerWindow window = CreateInstance<FolderColorPickerWindow>();
            window.targetGuids = guids;

            int columns = FolderColorPalette.Columns;
            int rows = Mathf.CeilToInt((float)FolderColorPalette.Colors.Length / columns);
            float width = Padding * 2f + columns * SwatchSize + (columns - 1) * Spacing;
            float height = Padding * 2f + rows * SwatchSize + (rows - 1) * Spacing + Spacing + ClearButtonHeight;

            window.titleContent = new GUIContent("Folder Color");
            window.minSize = new Vector2(width, height);
            window.maxSize = new Vector2(width, height);
            window.ShowUtility();
        }

        private void OnGUI()
        {
            int columns = FolderColorPalette.Columns;
            int colorCount = FolderColorPalette.Colors.Length;
            Vector2 mousePos = Event.current.mousePosition;

            for (int i = 0; i < colorCount; i++)
            {
                int row = i / columns;
                int col = i % columns;

                Rect swatchRect = new Rect(
                    Padding + col * (SwatchSize + Spacing),
                    Padding + row * (SwatchSize + Spacing),
                    SwatchSize,
                    SwatchSize
                );

                Color color = FolderColorPalette.GetColor(i);
                bool isHovered = swatchRect.Contains(mousePos);

                if (isHovered)
                {
                    Rect borderRect = new Rect(
                        swatchRect.x - BorderSize,
                        swatchRect.y - BorderSize,
                        swatchRect.width + BorderSize * 2f,
                        swatchRect.height + BorderSize * 2f
                    );
                    EditorGUI.DrawRect(borderRect, Color.white);
                    Repaint();
                }

                EditorGUI.DrawRect(swatchRect, color);
                EditorGUIUtility.AddCursorRect(swatchRect, MouseCursor.Link);

                if (GUI.Button(swatchRect, new GUIContent("", FolderColorPalette.GetName(i)), GUIStyle.none))
                {
                    ApplyColor(i);
                    Close();
                    GUIUtility.ExitGUI();
                }
            }

            int totalRows = Mathf.CeilToInt((float)colorCount / columns);
            float clearY = Padding + totalRows * (SwatchSize + Spacing);
            Rect clearRect = new Rect(Padding, clearY, position.width - Padding * 2f, ClearButtonHeight);

            if (GUI.Button(clearRect, "Clear"))
            {
                ClearColors();
                Close();
                GUIUtility.ExitGUI();
            }
        }

        private void ApplyColor(int colorIndex)
        {
            if (targetGuids == null)
                return;

            FolderColorData.SetColorBatch(targetGuids, colorIndex);
        }

        private void ClearColors()
        {
            if (targetGuids == null)
                return;

            FolderColorData.RemoveColorBatch(targetGuids);
        }
    }
}
