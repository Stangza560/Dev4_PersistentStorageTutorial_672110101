using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class GameObjectsAbsentCriterion : LabCriterion
    {
        public string[] objectNames;

        protected override bool Check()
        {
            foreach (string n in objectNames)
                if (LabQuery.FindInActiveScene(n) != null) return false;
            return true;
        }
    }
}
