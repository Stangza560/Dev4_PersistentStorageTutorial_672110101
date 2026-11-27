using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class PropertyEqualsCriterion : LabCriterion
    {
        public string objectName;
        public string componentTypeName;
        public string propertyPath;
        public string expected;

        protected override bool Check()
        {
            Component c = LabQuery.FindComponent(objectName, componentTypeName);
            if (c == null) return false;
            SerializedProperty p = new SerializedObject(c).FindProperty(propertyPath);
            if (p == null) return false;
            switch (p.propertyType)
            {
                case SerializedPropertyType.Float:
                    return Math.Abs(p.floatValue - float.Parse(expected, CultureInfo.InvariantCulture)) < 0.001f;
                case SerializedPropertyType.ArraySize:
                case SerializedPropertyType.Integer:
                    return p.intValue == int.Parse(expected, CultureInfo.InvariantCulture);
                case SerializedPropertyType.Enum:
                    return p.enumValueIndex == int.Parse(expected, CultureInfo.InvariantCulture);
                case SerializedPropertyType.String:
                    return p.stringValue == expected;
                default:
                    return false;
            }
        }
    }
}
