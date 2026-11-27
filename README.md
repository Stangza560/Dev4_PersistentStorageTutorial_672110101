# DG322 Persistent Storage Tutorial

Interactive lab (Thai) built on the Unity Tutorial Framework (`com.unity.learn.iet-framework` 6.0.8). Unity version: 6000.6.9f1.

## Use
1. Open this folder in Unity Hub with 6000.6.9f1.
2. If prompted, import TMP Essentials (Window > TextMeshPro > Import TMP Essential Resources).
3. The Tutorials window opens automatically. Reopen via Tutorials > Show Tutorials.
4. Pick "DG322 Persistent Storage": Lab 1 (PlayerPrefs), Lab 2 (XML/JSON/Binary), Questions and Submission.

Pages mark steps complete automatically (scene, objects, scripts, components, saved files, PlayerPrefs keys, Console output).

## Layout
- `Assets/Tutorials` generated tutorial assets.
- `Assets/Editor/TutorialAuthoring` content source (Lab1Content.cs, Lab2Content.cs, QuestionsContent.cs). Edit, then run Tools > DG322 Lab > Rebuild Tutorial Assets.
- `Assets/Editor/TutorialCriteria` custom auto-check criteria.
- `Assets/Scripts` empty; students write the scripts.
- The answers (reference C# solution, finished scenes, lab PDFs) are not in this repo. The maintainer keeps them in the sibling folder `PersistentStorage_Tutorial_Answers` (or the folder named by the `DG322_ANSWERS_DIR` environment variable). The code samples shown in the pages are generated from `Solution/Scripts` there, so a rebuild needs that folder.

Batch rebuild: `Unity.exe -batchmode -quit -projectPath <path> -executeMethod DG322.TutorialAuthoring.ProjectAssetsBuilder.Rebuild`

## Verified
The reference scripts round-trip XML, JSON and Binary in Unity 6000.6.9f1, and the PlayerPrefs Editor registry path is `HKCU\Software\Unity\UnityEditor\<company>\<product>`. The tutorial flow itself has not been clicked through in the Editor window.
