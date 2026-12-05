using UnityEditor;

namespace EdzUtils
{
    /// <summary>
    /// Adds "Bookmark" to the right-click menu of a folder in the Project window.
    /// Removing a bookmark is done by right-clicking its button on the bar (see ProjectNavBar).
    /// </summary>
    public static class FolderBookmarkMenu
    {
        /// <summary>Puts the item just below the Folder Color submenu (which uses 2000).</summary>
        private const int MenuPriority = 2010;

        [MenuItem("Assets/Bookmark", false, MenuPriority)]
        private static void Bookmark()
        {
            foreach (string guid in Selection.assetGUIDs)
            {
                bool isFolder = AssetDatabase.IsValidFolder(AssetDatabase.GUIDToAssetPath(guid));
                if (isFolder)
                    FolderBookmarkData.Add(guid);
            }
        }

        /// <summary>Greys the item out unless a folder that is not bookmarked yet is selected.</summary>
        [MenuItem("Assets/Bookmark", true)]
        private static bool ValidateBookmark()
        {
            foreach (string guid in Selection.assetGUIDs)
            {
                bool isFolder = AssetDatabase.IsValidFolder(AssetDatabase.GUIDToAssetPath(guid));
                if (isFolder && !FolderBookmarkData.IsBookmarked(guid))
                    return true;
            }

            return false;
        }
    }
}
