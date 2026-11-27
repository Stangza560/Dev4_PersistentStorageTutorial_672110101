using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class ComponentAttachedCriterion : LabCriterion
    {
        public string objectName;
        public string componentTypeName;

        protected override bool Check() => LabQuery.FindComponent(objectName, componentTypeName) != null;
    }
}
