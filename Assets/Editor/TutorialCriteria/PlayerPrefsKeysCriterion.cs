using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class PlayerPrefsKeysCriterion : LabCriterion
    {
        public string[] keys;
        public bool mustExist = true;

        // Latched: the Save and Clear tasks need opposite key states, so a live check would flip one back.
        [SerializeField] bool _satisfied;

        public override void StartTesting()
        {
            _satisfied = false;
            base.StartTesting();
        }

        protected override bool Check()
        {
            if (_satisfied) return true;
            foreach (string k in keys)
                if (PlayerPrefs.HasKey(k) != mustExist) return false;
            _satisfied = true;
            return true;
        }
    }
}
