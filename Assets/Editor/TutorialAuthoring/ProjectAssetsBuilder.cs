using System.IO;
using Unity.Tutorials.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DG322.TutorialAuthoring
{
    public static class ProjectAssetsBuilder
    {
        const string TutorialsFolder = "Assets/Tutorials";
        const string StartScenePath = "Assets/Scenes/Start.unity";

        [MenuItem("Tools/DG322 Lab/Rebuild Tutorial Assets")]
        public static void Rebuild()
        {
            Directory.CreateDirectory(TutorialsFolder);
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Scripts");
            AssetDatabase.Refresh();

            EnsureStartScene();
            Tutorial lab1 = Lab1Content.Build();
            Tutorial lab2 = Lab2Content.Build();
            Tutorial questions = QuestionsContent.Build();

            TutorialBuilder.CreateContainer(
                $"{TutorialsFolder}/DG322_PersistentStorage.asset",
                "DG322 Persistent Storage",
                "การเขียนและอ่านข้อมูลลงหน่วยความจำถาวร (Write and Read Persistent Storages)",
                ("แล็บที่ 1: PlayerPrefs", "เก็บและอ่านค่าตั้งของผู้เล่นด้วย PlayerPrefs", lab1),
                ("แล็บที่ 2: XML, JSON และ Binary", "บันทึกเป็นไฟล์สามรูปแบบผ่าน interface เดียว", lab2),
                ("คำถามและรายการส่งงาน", "คำถามชวนคิด รายการตรวจ และเอกสารอ้างอิง", questions));

            CreateProjectSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[DG322] Tutorial assets rebuilt");
        }

        static void EnsureStartScene()
        {
            if (File.Exists(StartScenePath)) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, StartScenePath);
        }

        static void CreateProjectSettings()
        {
            string welcomePath = $"{TutorialsFolder}/WelcomePage.asset";
            AssetDatabase.DeleteAsset(welcomePath);
            var welcome = ScriptableObject.CreateInstance<TutorialWelcomePage>();
            welcome.WindowTitle = "DG322 Persistent Storage Lab";
            welcome.Title = "การเขียนและอ่านข้อมูลลงหน่วยความจำถาวร";
            welcome.Description =
                "ใบงานปฏิบัติการ 958322 Game Development 4 ภาคการศึกษาที่ 2/2569\n" +
                "สาขาดิจิทัลเกม วิทยาลัยศิลปะ สื่อ และเทคโนโลยี มหาวิทยาลัยเชียงใหม่\n\n" +
                "ทำตามบทเรียนในหน้าต่าง Tutorials ได้แก่ แล็บที่ 1 PlayerPrefs, แล็บที่ 2 XML JSON Binary " +
                "และคำถามท้ายแล็บ ถ้าปิดหน้าต่าง Tutorials ไปแล้ว เปิดใหม่ได้จากเมนู Tutorials > Show Tutorials";
            welcome.HeaderContent = new MediaContent();
            welcome.Buttons = new TutorialWelcomePage.ButtonData[0];
            AssetDatabase.CreateAsset(welcome, welcomePath);

            string settingsPath = $"{TutorialsFolder}/TutorialProjectSettings.asset";
            AssetDatabase.DeleteAsset(settingsPath);
            var settings = ScriptableObject.CreateInstance<TutorialProjectSettings>();
            settings.WelcomePage = welcome;
            settings.InitialScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(StartScenePath);
            AssetDatabase.CreateAsset(settings, settingsPath);
        }
    }
}
