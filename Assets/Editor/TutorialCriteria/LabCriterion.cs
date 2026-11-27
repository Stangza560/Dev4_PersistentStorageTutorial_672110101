using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public abstract class LabCriterion : Criterion
    {
        public bool IsBeingTested => isTesting;

        public override void StartTesting()
        {
            base.StartTesting();
            UpdateCompletion();
        }

        protected override bool EvaluateCompletion() => Check();

        public override bool AutoComplete() => false;

        protected abstract bool Check();

        public virtual void OnLogMessage(string message) { }
    }
}
