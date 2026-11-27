using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class LogContainsCriterion : LabCriterion
    {
        public string contains;
        [SerializeField] bool _seen;

        public override void StartTesting()
        {
            _seen = false;
            base.StartTesting();
        }

        public override void OnLogMessage(string message)
        {
            if (message.Contains(contains)) _seen = true;
        }

        protected override bool Check() => _seen;
    }
}
