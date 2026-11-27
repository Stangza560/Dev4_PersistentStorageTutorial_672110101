using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class PlayModeCriterion : LabCriterion
    {
        public bool playing = true;

        // "Enter Play Mode" must stay done after the student exits; "Exit" stays live.
        [SerializeField] bool _entered;

        public override void StartTesting()
        {
            _entered = false;
            base.StartTesting();
        }

        protected override bool Check()
        {
            if (!playing) return !EditorApplication.isPlaying;
            if (EditorApplication.isPlaying) _entered = true;
            return _entered;
        }
    }
}
