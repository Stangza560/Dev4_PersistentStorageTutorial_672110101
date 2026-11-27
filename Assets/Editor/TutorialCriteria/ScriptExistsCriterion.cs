using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class ScriptExistsCriterion : LabCriterion
    {
        public string typeName;

        protected override bool Check() => LabQuery.FindUserType(typeName) != null;
    }
}
