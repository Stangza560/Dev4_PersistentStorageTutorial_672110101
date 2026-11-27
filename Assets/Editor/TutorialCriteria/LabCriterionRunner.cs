using UnityEditor;
using UnityEngine;

namespace DG322.TutorialCriteria
{
    // Domain reload (compiling a script, entering Play Mode) drops event subscriptions but keeps
    // serialized state, so one static runner re-finds every criterion that is still testing.
    [InitializeOnLoad]
    public static class LabCriterionRunner
    {
        const double PollInterval = 0.3;
        static double _nextPoll;

        static LabCriterionRunner()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            Application.logMessageReceived -= OnLog;
            Application.logMessageReceived += OnLog;
        }

        static void Tick()
        {
            if (EditorApplication.timeSinceStartup < _nextPoll) return;
            _nextPoll = EditorApplication.timeSinceStartup + PollInterval;
            foreach (LabCriterion c in Resources.FindObjectsOfTypeAll<LabCriterion>())
                if (c.IsBeingTested) c.UpdateCompletion();
        }

        static void OnLog(string condition, string stackTrace, LogType type)
        {
            foreach (LabCriterion c in Resources.FindObjectsOfTypeAll<LabCriterion>())
                if (c.IsBeingTested) c.OnLogMessage(condition);
        }
    }
}
