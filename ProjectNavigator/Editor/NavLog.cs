using UnityEngine;

namespace EdzUtils
{
    /// <summary>
    /// Logging for the Project Navigator mod (folder bookmarks + back/forward arrows).
    ///
    /// Every message starts with the channel tag [ProjectNav], so you can filter the Console
    /// on it. Info messages only show when <see cref="Verbose"/> is on, because the history
    /// changes on every click and would flood the Console otherwise.
    /// </summary>
    public static class NavLog
    {
        private const string Channel = "[ProjectNav]";

        /// <summary>When true, Info messages are logged too. Off by default.</summary>
        public static bool Verbose = false;

        /// <summary>Logs only when <see cref="Verbose"/> is on.</summary>
        public static void Info(string message)
        {
            if (!Verbose)
                return;

            Debug.Log($"{Channel} {message}");
        }

        /// <summary>Something odd happened, but the mod carries on.</summary>
        public static void Warning(string message)
        {
            Debug.LogWarning($"{Channel} {message}");
        }

        /// <summary>Something failed. The mod skips that one action and carries on.</summary>
        public static void Error(string message)
        {
            Debug.LogError($"{Channel} {message}");
        }
    }
}
