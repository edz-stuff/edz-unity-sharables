using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace EdzUtils
{
    /// <summary>
    /// Puts a <see cref="ProjectNavBar"/> on every open Project window.
    ///
    /// Unity has no official way to add buttons to the Project window's toolbar. But every
    /// editor window has a UI Toolkit layer (rootVisualElement) drawn over its normal
    /// contents, and we can add our bar there, positioned over the empty part of the toolbar.
    ///
    /// Project windows come and go (opened, closed, docked, after a script reload), so twice
    /// a second we look for Project windows without a bar and give them one. That check is
    /// cheap: a type lookup and a name query per window.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectNavBarInjector
    {
        private const double CheckIntervalSeconds = 0.5;

        /// <summary>The Project window's class is internal to Unity, so we find it by name.</summary>
        private static readonly Type projectBrowserType = typeof(Editor).Assembly.GetType("UnityEditor.ProjectBrowser");

        private static double nextCheckTime;

        static ProjectNavBarInjector()
        {
            if (projectBrowserType == null)
            {
                NavLog.Warning("Could not find Unity's Project window type; the bookmark bar is off.");
                return;
            }

            EditorApplication.update -= Update;
            EditorApplication.update += Update;
        }

        private static void Update()
        {
            if (EditorApplication.timeSinceStartup < nextCheckTime)
                return;

            nextCheckTime = EditorApplication.timeSinceStartup + CheckIntervalSeconds;

            try
            {
                foreach (EditorWindow window in Resources.FindObjectsOfTypeAll(projectBrowserType))
                {
                    AddBarIfMissing(window);
                }
            }
            catch (Exception exception)
            {
                EditorApplication.update -= Update;
                NavLog.Error($"Bookmark bar switched off after an error. {exception.Message}");
            }
        }

        private static void AddBarIfMissing(EditorWindow window)
        {
            VisualElement root = window.rootVisualElement;
            if (root == null || root.Q(ProjectNavBar.ElementName) != null)
                return;

            root.Add(new ProjectNavBar(window));
            NavLog.Info($"Bookmark bar added to a Project window.");
        }
    }
}
