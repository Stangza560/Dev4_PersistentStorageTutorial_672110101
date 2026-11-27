using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class SceneOpenCriterion : LabCriterion
    {
        public string sceneName;

        protected override bool Check()
        {
            Scene s = SceneManager.GetActiveScene();
            return s.IsValid() && !string.IsNullOrEmpty(s.path) && s.name == sceneName;
        }
    }
}
