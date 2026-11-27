using System;
using System.Globalization;
using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DG322.TutorialCriteria
{
    public class SavedFilesExistCriterion : LabCriterion
    {
        public string[] fileNames;
        [SerializeField] bool _satisfied;
        [SerializeField] long _startTicks;

        public override void StartTesting()
        {
            _satisfied = false;
            _startTicks = DateTime.UtcNow.Ticks;
            base.StartTesting();
        }

        protected override bool Check()
        {
            if (_satisfied) return true;
            if (!Directory.Exists(LabQuery.SavesFolder)) return false;
            var since = new DateTime(_startTicks, DateTimeKind.Utc);
            // Students may change the file name field, so accept any base name that has every required extension, written after the task started.
            foreach (string path in Directory.GetFiles(LabQuery.SavesFolder))
            {
                string baseName = Path.GetFileNameWithoutExtension(path);
                bool all = true;
                foreach (string f in fileNames)
                {
                    string p = Path.Combine(LabQuery.SavesFolder, baseName + Path.GetExtension(f));
                    if (!File.Exists(p) || File.GetLastWriteTimeUtc(p) < since) { all = false; break; }
                }
                if (all) return _satisfied = true;
            }
            return false;
        }
    }
}
