using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EdzUtils
{
    /// <summary>
    /// Back/forward history of the project assets you select, like a web browser's history.
    ///
    /// Each time the selection changes to a project asset (a ScriptableObject, a prefab, a
    /// folder...), that asset becomes a new step. Back and Forward select an earlier or later
    /// step again, so the Inspector shows it. Selecting something new after going back drops
    /// the forward steps, exactly like a browser. Scene objects (the Hierarchy) are ignored.
    ///
    /// Why SessionState: Unity reloads all scripts after every compile, which wipes static
    /// fields. SessionState survives those reloads but is cleared when the editor closes,
    /// which is exactly "lasts for this editor session".
    ///
    /// Each step is stored as a GlobalObjectId string: a stable ID that also works for
    /// sub-assets and survives reloads, unlike an instance ID.
    /// </summary>
    [InitializeOnLoad]
    public static class SelectionHistory
    {
        /// <summary>How many steps are kept. The oldest one drops off past this.</summary>
        private const int MaxSteps = 50;

        private const string StepsKey = "EdzUtils.SelectionHistory.Steps";
        private const string IndexKey = "EdzUtils.SelectionHistory.Index";

        /// <summary>The steps, oldest first. Each is a GlobalObjectId string.</summary>
        private static readonly List<string> steps = new List<string>();

        /// <summary>Which step is the current one. -1 when the history is empty.</summary>
        private static int index = -1;

        /// <summary>Raised when the history or the current step changes (the arrows redraw).</summary>
        public static event Action Changed;

        public static bool CanGoBack => FindStep(index - 1, -1) >= 0;
        public static bool CanGoForward => FindStep(index + 1, +1) >= 0;

        static SelectionHistory()
        {
            Restore();
            Selection.selectionChanged -= OnSelectionChanged;
            Selection.selectionChanged += OnSelectionChanged;
        }

        /// <summary>Selects the previous asset in the history.</summary>
        public static void GoBack()
        {
            GoTo(FindStep(index - 1, -1));
        }

        /// <summary>Selects the next asset in the history (after going back).</summary>
        public static void GoForward()
        {
            GoTo(FindStep(index + 1, +1));
        }

        /// <summary>The asset Back would select, for the arrow's tooltip. Null if none.</summary>
        public static Object PeekBack() => Resolve(FindStep(index - 1, -1));

        /// <summary>The asset Forward would select, for the arrow's tooltip. Null if none.</summary>
        public static Object PeekForward() => Resolve(FindStep(index + 1, +1));

        /// <summary>
        /// Records a new step when the selection moves to a project asset.
        ///
        /// When Back/Forward select an asset, Unity also raises this event. We don't use a
        /// "we are navigating" flag to skip it, because Unity raises the event a moment later,
        /// not straight away. Instead: if the new selection already is the current step,
        /// there is nothing to record. That is true right after Back/Forward.
        /// </summary>
        private static void OnSelectionChanged()
        {
            try
            {
                Object selected = Selection.activeObject;

                bool isProjectAsset = selected != null && AssetDatabase.Contains(selected);
                if (!isProjectAsset)
                    return;

                string id = GlobalObjectId.GetGlobalObjectIdSlow(selected).ToString();

                bool isCurrentStep = index >= 0 && steps[index] == id;
                if (isCurrentStep)
                    return;

                // A new selection after going back drops the forward steps, like a browser.
                int forwardCount = steps.Count - (index + 1);
                if (forwardCount > 0)
                    steps.RemoveRange(index + 1, forwardCount);

                steps.Add(id);

                if (steps.Count > MaxSteps)
                    steps.RemoveAt(0);

                index = steps.Count - 1;
                Store();
                NavLog.Info($"History step {index}: {selected.name}");
                Changed?.Invoke();
            }
            catch (Exception exception)
            {
                NavLog.Error($"Could not record the selection in the history. {exception.Message}");
            }
        }

        private static void GoTo(int stepIndex)
        {
            Object target = Resolve(stepIndex);
            if (target == null)
                return;

            index = stepIndex;
            Store();
            Selection.activeObject = target;
            EditorGUIUtility.PingObject(target);
            Changed?.Invoke();
        }

        /// <summary>
        /// Walks from <paramref name="start"/> in <paramref name="direction"/> (-1 or +1) to the
        /// first step whose asset still exists, and returns its index, or -1 if there is none.
        /// Steps for deleted assets are skipped (not removed, so indices stay simple).
        /// </summary>
        private static int FindStep(int start, int direction)
        {
            for (int i = start; i >= 0 && i < steps.Count; i += direction)
            {
                if (Resolve(i) != null)
                    return i;
            }

            return -1;
        }

        /// <summary>Turns a step back into its asset. Null if out of range or the asset is gone.</summary>
        private static Object Resolve(int stepIndex)
        {
            if (stepIndex < 0 || stepIndex >= steps.Count)
                return null;

            GlobalObjectId id;
            if (!GlobalObjectId.TryParse(steps[stepIndex], out id))
                return null;

            return GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id);
        }

        private static void Store()
        {
            SessionState.SetString(StepsKey, string.Join("\n", steps));
            SessionState.SetInt(IndexKey, index);
        }

        private static void Restore()
        {
            steps.Clear();

            string joined = SessionState.GetString(StepsKey, string.Empty);
            if (!string.IsNullOrEmpty(joined))
                steps.AddRange(joined.Split('\n'));

            index = Mathf.Clamp(SessionState.GetInt(IndexKey, steps.Count - 1), -1, steps.Count - 1);
        }
    }
}
