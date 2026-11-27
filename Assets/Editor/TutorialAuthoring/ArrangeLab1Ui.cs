using UnityEditor;
using UnityEngine;

namespace DG322.TutorialAuthoring
{
    public static class ArrangeLab1Ui
    {
        struct Slot
        {
            public string Name;
            public Vector2 Position;
            public Vector2 Size;
            public string Label;
        }

        static readonly Slot[] Slots =
        {
            new Slot { Name = "TextPlayerName", Position = new Vector2(-180, 150), Size = new Vector2(200, 40), Label = "Player Name" },
            new Slot { Name = "InputFieldPlayerName", Position = new Vector2(100, 150), Size = new Vector2(300, 40) },
            new Slot { Name = "TextScoreLabel", Position = new Vector2(-180, 90), Size = new Vector2(200, 40), Label = "Score" },
            new Slot { Name = "InputFieldScore", Position = new Vector2(100, 90), Size = new Vector2(300, 40) },
            new Slot { Name = "TextMusicVolume", Position = new Vector2(-180, 30), Size = new Vector2(200, 40), Label = "Music Volume" },
            new Slot { Name = "SliderMusicVol", Position = new Vector2(100, 30), Size = new Vector2(300, 20) },
            new Slot { Name = "TextSFXVolume", Position = new Vector2(-180, -30), Size = new Vector2(200, 40), Label = "SFX Volume" },
            new Slot { Name = "SliderSFXVol", Position = new Vector2(100, -30), Size = new Vector2(300, 20) },
            new Slot { Name = "ButtonSave", Position = new Vector2(-120, -120), Size = new Vector2(160, 40), Label = "Save" },
            new Slot { Name = "ButtonLoad", Position = new Vector2(120, -120), Size = new Vector2(160, 40), Label = "Load" },
            new Slot { Name = "ButtonClear", Position = new Vector2(0, -180), Size = new Vector2(160, 40), Label = "Clear" },
        };

        [MenuItem("Tools/DG322 Lab/Arrange Lab 1 UI %#l")]
        public static void Arrange()
        {
            int moved = 0;
            foreach (Slot slot in Slots)
            {
                GameObject go = GameObject.Find(slot.Name);
                if (go == null || !(go.transform is RectTransform rect))
                {
                    Debug.LogWarning("Arrange Lab 1 UI: missing " + slot.Name);
                    continue;
                }

                Undo.RecordObject(rect, "Arrange Lab 1 UI");
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = slot.Position;
                rect.sizeDelta = slot.Size;
                var label = go.GetComponentInChildren<TMPro.TMP_Text>();
                if (label != null && slot.Label != null)
                {
                    Undo.RecordObject(label, "Arrange Lab 1 UI");
                    label.text = slot.Label;
                    if (go.name.StartsWith("Text"))
                    {
                        label.alignment = TMPro.TextAlignmentOptions.MidlineRight;
                        label.fontSize = 24;
                    }
                }
                moved++;
            }

            UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
            Debug.Log("Arrange Lab 1 UI: arranged " + moved + " of " + Slots.Length + " objects");
        }
    }
}
