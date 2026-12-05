using UnityEditor;

namespace EdzUtils
{
    public static class FolderColorMenu
    {
        private const int MenuPriority = 2000;

        [MenuItem("Assets/Folder Color/Set Color...", false, MenuPriority)]
        private static void SetColor()
        {
            string[] guids = GetSelectedFolderGuids();
            FolderColorPickerWindow.Open(guids);
        }

        [MenuItem("Assets/Folder Color/Set Color...", true)]
        private static bool ValidateSetColor() => IsFolderSelected();

        [MenuItem("Assets/Folder Color/Clear Color", false, MenuPriority + 100)]
        private static void ClearColor()
        {
            string[] guids = GetSelectedFolderGuids();
            FolderColorData.RemoveColorBatch(guids);
        }

        [MenuItem("Assets/Folder Color/Clear Color", true)]
        private static bool ValidateClearColor() => IsFolderSelected();

        [MenuItem("Assets/Folder Color/Apply to Children", false, MenuPriority + 200)]
        private static void ApplyToChildren()
        {
            string[] guids = Selection.assetGUIDs;
            if (guids == null || guids.Length == 0)
                return;

            string path = AssetDatabase.GUIDToAssetPath(guids[0]);

            int colorIndex;
            if (!FolderColorData.TryGetColor(guids[0], out colorIndex))
                return;

            string[] childGuids = AssetDatabase.FindAssets("t:Folder", new string[] { path });
            FolderColorData.SetColorBatch(childGuids, colorIndex);
        }

        [MenuItem("Assets/Folder Color/Apply to Children", true)]
        private static bool ValidateApplyToChildren()
        {
            string[] guids = Selection.assetGUIDs;
            if (guids == null || guids.Length == 0)
                return false;

            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            if (!AssetDatabase.IsValidFolder(path))
                return false;

            int colorIndex;
            return FolderColorData.TryGetColor(guids[0], out colorIndex);
        }

        [MenuItem("Assets/Folder Color/Clear from Children", false, MenuPriority + 201)]
        private static void ClearFromChildren()
        {
            string[] guids = Selection.assetGUIDs;
            if (guids == null || guids.Length == 0)
                return;

            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            string[] childGuids = AssetDatabase.FindAssets("t:Folder", new string[] { path });
            FolderColorData.RemoveColorBatch(childGuids);
        }

        [MenuItem("Assets/Folder Color/Clear from Children", true)]
        private static bool ValidateClearFromChildren() => IsFolderSelected();

        private static bool IsFolderSelected()
        {
            string[] guids = Selection.assetGUIDs;
            if (guids == null || guids.Length == 0)
                return false;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.IsValidFolder(path))
                    return true;
            }

            return false;
        }

        private static string[] GetSelectedFolderGuids()
        {
            string[] guids = Selection.assetGUIDs;
            System.Collections.Generic.List<string> folderGuids = new System.Collections.Generic.List<string>();

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.IsValidFolder(path))
                    folderGuids.Add(guid);
            }

            return folderGuids.ToArray();
        }
    }
}
