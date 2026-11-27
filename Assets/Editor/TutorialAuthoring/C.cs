using System;
using System.IO;
using DG322.TutorialCriteria;
using UnityEngine;

namespace DG322.TutorialAuthoring
{
    // Short names for the criteria the tutorial pages use.
    public static class C
    {
        public static CriterionSpec Scene(string name) =>
            Spec.Check<SceneOpenCriterion>(c => c.sceneName = name);

        public static CriterionSpec Objects(params string[] names) =>
            Spec.Check<GameObjectsExistCriterion>(c => c.objectNames = names);

        public static CriterionSpec Absent(params string[] names) =>
            Spec.Check<GameObjectsAbsentCriterion>(c => c.objectNames = names);

        public static CriterionSpec Script(string typeName) =>
            Spec.Check<ScriptExistsCriterion>(c => c.typeName = typeName);

        public static CriterionSpec Attached(string objectName, string typeName) =>
            Spec.Check<ComponentAttachedCriterion>(c => { c.objectName = objectName; c.componentTypeName = typeName; });

        public static CriterionSpec Filled(string objectName, string typeName) =>
            Spec.Check<FieldsAssignedCriterion>(c => { c.objectName = objectName; c.componentTypeName = typeName; });

        public static CriterionSpec Prop(string objectName, string typeName, string path, string expected) =>
            Spec.Check<PropertyEqualsCriterion>(c =>
            {
                c.objectName = objectName;
                c.componentTypeName = typeName;
                c.propertyPath = path;
                c.expected = expected;
            });

        public static CriterionSpec Log(string contains) =>
            Spec.Check<LogContainsCriterion>(c => c.contains = contains);

        public static CriterionSpec Prefs(bool mustExist, params string[] keys) =>
            Spec.Check<PlayerPrefsKeysCriterion>(c => { c.keys = keys; c.mustExist = mustExist; });

        public static CriterionSpec Files(params string[] names) =>
            Spec.Check<SavedFilesExistCriterion>(c => c.fileNames = names);

        public static CriterionSpec Playing(bool playing) =>
            Spec.Check<PlayModeCriterion>(c => c.playing = playing);

        // Answers are kept outside the student repo. Code-sample pages read them from DG322_ANSWERS_DIR
        // or the sibling folder PersistentStorage_Tutorial_Answers.
        public static string Source(string fileName)
        {
            string root = Directory.GetParent(Application.dataPath).FullName;
            string answers = Environment.GetEnvironmentVariable("DG322_ANSWERS_DIR")
                ?? Path.GetFullPath(Path.Combine(root, "..", "..", "PersistentStorage_Tutorial_Answers"));
            return File.ReadAllText(Path.Combine(answers, "Solution", "Scripts", fileName)).TrimEnd();
        }
    }
}
