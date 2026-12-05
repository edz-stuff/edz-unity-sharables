using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

namespace EdzUtils
{
    public static class FolderColorData
    {
        private static readonly string filePath = Path.Combine("ProjectSettings", "FolderColors.json");
        private static Dictionary<string, int> colorMap;

        [System.Serializable]
        private class DataStore
        {
            public List<Entry> entries = new List<Entry>();
        }

        [System.Serializable]
        private class Entry
        {
            public string guid;
            public int colorIndex;
        }

        public static void SetColor(string guid, int colorIndex)
        {
            EnsureLoaded();
            colorMap[guid] = colorIndex;
            Save();
            EditorApplication.RepaintProjectWindow();
        }

        public static void RemoveColor(string guid)
        {
            EnsureLoaded();

            if (colorMap.Remove(guid))
            {
                Save();
                EditorApplication.RepaintProjectWindow();
            }
        }

        public static bool TryGetColor(string guid, out int colorIndex)
        {
            EnsureLoaded();
            return colorMap.TryGetValue(guid, out colorIndex);
        }

        public static void SetColorBatch(string[] guids, int colorIndex)
        {
            EnsureLoaded();

            foreach (string guid in guids)
            {
                colorMap[guid] = colorIndex;
            }

            Save();
            EditorApplication.RepaintProjectWindow();
        }

        public static void RemoveColorBatch(string[] guids)
        {
            EnsureLoaded();
            bool changed = false;

            foreach (string guid in guids)
            {
                if (colorMap.Remove(guid))
                    changed = true;
            }

            if (changed)
            {
                Save();
                EditorApplication.RepaintProjectWindow();
            }
        }

        private static void EnsureLoaded()
        {
            if (colorMap != null)
                return;

            Load();
        }

        private static void Load()
        {
            colorMap = new Dictionary<string, int>();

            if (!File.Exists(filePath))
                return;

            string json = File.ReadAllText(filePath);
            DataStore dataStore = JsonUtility.FromJson<DataStore>(json);

            if (dataStore == null || dataStore.entries == null)
                return;

            foreach (Entry entry in dataStore.entries)
            {
                colorMap[entry.guid] = entry.colorIndex;
            }
        }

        private static void Save()
        {
            DataStore dataStore = new DataStore();

            foreach (KeyValuePair<string, int> pair in colorMap)
            {
                Entry entry = new Entry
                {
                    guid = pair.Key,
                    colorIndex = pair.Value
                };
                dataStore.entries.Add(entry);
            }

            string json = JsonUtility.ToJson(dataStore, true);
            File.WriteAllText(filePath, json);
        }
    }
}
