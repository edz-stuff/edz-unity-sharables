using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace EdzUtils
{
    /// <summary>
    /// The list of bookmarked folders, saved per project in
    /// ProjectSettings/FolderBookmarks.json (so it goes into git, like FolderColors.json).
    ///
    /// Each bookmark stores the folder's GUID, not its path. Unity keeps a folder's GUID
    /// when you rename or move it, so a bookmark keeps working and shows the new name.
    ///
    /// The bookmark bar listens to <see cref="Changed"/> and rebuilds its buttons. That is
    /// the only coupling: the data does not know the bar exists.
    /// </summary>
    public static class FolderBookmarkData
    {
        private static readonly string filePath = Path.Combine("ProjectSettings", "FolderBookmarks.json");

        /// <summary>The GUIDs in bookmark order (oldest first). Null until first used.</summary>
        private static List<string> guids;

        /// <summary>Raised after a bookmark is added or removed.</summary>
        public static event Action Changed;

        /// <summary>What goes into the JSON file. JsonUtility needs a class, not a bare list.</summary>
        [Serializable]
        private class DataStore
        {
            public List<string> folderGuids = new List<string>();
        }

        /// <summary>All bookmarked folder GUIDs, in the order they were added.</summary>
        public static IReadOnlyList<string> Guids
        {
            get
            {
                EnsureLoaded();
                return guids;
            }
        }

        public static bool IsBookmarked(string guid)
        {
            EnsureLoaded();
            return guids.Contains(guid);
        }

        /// <summary>Adds a folder at the end of the bar. Does nothing if it is already there.</summary>
        public static void Add(string guid)
        {
            EnsureLoaded();

            if (string.IsNullOrEmpty(guid) || guids.Contains(guid))
                return;

            guids.Add(guid);
            Save();
            NavLog.Info($"Bookmarked {AssetDatabase.GUIDToAssetPath(guid)}");
            Changed?.Invoke();
        }

        public static void Remove(string guid)
        {
            EnsureLoaded();

            if (!guids.Remove(guid))
                return;

            Save();
            NavLog.Info($"Removed bookmark {AssetDatabase.GUIDToAssetPath(guid)}");
            Changed?.Invoke();
        }

        private static void EnsureLoaded()
        {
            if (guids != null)
                return;

            Load();
        }

        private static void Load()
        {
            guids = new List<string>();

            if (!File.Exists(filePath))
                return;

            try
            {
                string json = File.ReadAllText(filePath);
                DataStore dataStore = JsonUtility.FromJson<DataStore>(json);

                if (dataStore == null || dataStore.folderGuids == null)
                    return;

                guids.AddRange(dataStore.folderGuids);
            }
            catch (Exception exception)
            {
                // A broken file must not break the editor: start with no bookmarks instead.
                NavLog.Error($"Could not read {filePath}, starting with no bookmarks. {exception.Message}");
            }
        }

        private static void Save()
        {
            try
            {
                DataStore dataStore = new DataStore();
                dataStore.folderGuids.AddRange(guids);

                string json = JsonUtility.ToJson(dataStore, true);
                File.WriteAllText(filePath, json);
            }
            catch (Exception exception)
            {
                NavLog.Error($"Could not write {filePath}. {exception.Message}");
            }
        }
    }
}
