using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class FieldsAssignedCriterion : LabCriterion
    {
        public string objectName;
        public string componentTypeName;

        protected override bool Check()
        {
            Component c = LabQuery.FindComponent(objectName, componentTypeName);
            if (c == null) return false;
            var so = new SerializedObject(c);
            SerializedProperty it = so.GetIterator();
            int refCount = 0;
            for (bool enter = true; it.NextVisible(enter); enter = false)
            {
                if (it.propertyType != SerializedPropertyType.ObjectReference || it.name == "m_Script") continue;
                refCount++;
                if (it.objectReferenceValue == null) return false;
            }
            return refCount > 0;
        }
    }
}
