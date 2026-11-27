using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public static class LabQuery
    {
        public static GameObject FindInActiveScene(string objectName)
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()) return null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                GameObject hit = FindRecursive(root.transform, objectName);
                if (hit != null) return hit;
            }
            return null;
        }

        static GameObject FindRecursive(Transform t, string objectName)
        {
            if (t.name == objectName) return t.gameObject;
            foreach (Transform child in t)
            {
                GameObject hit = FindRecursive(child, objectName);
                if (hit != null) return hit;
            }
            return null;
        }

        public static Type FindUserType(string typeName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.GetName().Name != "Assembly-CSharp") continue;
                foreach (var type in assembly.GetTypes())
                    if (type.Name == typeName) return type;
            }
            return null;
        }

        public static Component FindComponent(string objectName, string typeName)
        {
            GameObject go = FindInActiveScene(objectName);
            if (go == null) return null;
            foreach (Component c in go.GetComponents<Component>())
                if (c != null && c.GetType().Name == typeName) return c;
            return null;
        }

        public static string SavesFolder => Path.Combine(Application.persistentDataPath, "Saves");
    }
}
