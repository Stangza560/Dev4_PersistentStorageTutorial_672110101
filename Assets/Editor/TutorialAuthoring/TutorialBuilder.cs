using System;
using System.Collections.Generic;
using Unity.Tutorials.Editor;
using Unity.Tutorials.Editor.Paragraphs;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DG322.TutorialAuthoring
{
    public class CriterionSpec
    {
        public Type Type;
        public Action<Criterion> Configure;
    }

    public abstract class ParagraphSpec { }

    public class NarrativeSpec : ParagraphSpec { public string Text; }

    public class CodeSpec : ParagraphSpec { public string Code; }

    public class ImageSpec : ParagraphSpec { public string AssetPath; }

    public class TaskSpec : ParagraphSpec
    {
        public string Title;
        public string Text;
        public CriterionSpec[] Criteria;
    }

    public class PageSpec
    {
        public string Title;
        public ParagraphSpec[] Paragraphs;
    }

    public static class Spec
    {
        public static PageSpec Page(string title, params ParagraphSpec[] paragraphs) =>
            new PageSpec { Title = title, Paragraphs = paragraphs };

        public static ParagraphSpec Text(string text) => new NarrativeSpec { Text = text };

        public static ParagraphSpec Code(string code) => new CodeSpec { Code = code };

        public static ParagraphSpec Image(string assetPath) => new ImageSpec { AssetPath = assetPath };

        public static ParagraphSpec Task(string title, string text, params CriterionSpec[] criteria) =>
            new TaskSpec { Title = title, Text = text, Criteria = criteria };

        public static CriterionSpec Check<T>(Action<T> configure) where T : Criterion =>
            new CriterionSpec { Type = typeof(T), Configure = c => configure((T)c) };
    }

    public static class TutorialBuilder
    {
        public static Tutorial CreateTutorial(string assetPath, string title, params PageSpec[] pages)
        {
            AssetDatabase.DeleteAsset(assetPath);

            var tutorial = ScriptableObject.CreateInstance<Tutorial>();
            tutorial.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            tutorial.TutorialTitle = title;
            tutorial.SceneManagementBehavior = Tutorial.SceneManagementBehaviorType.UseActiveScene;
            tutorial.ReturnToPreviousScenes = false;
            AssetDatabase.CreateAsset(tutorial, assetPath);

            var pageAssets = new List<TutorialPage>();
            for (int i = 0; i < pages.Length; i++)
                pageAssets.Add(CreatePage(tutorial, pages[i], i));
            tutorial.PagesCollection.SetItems(pageAssets);

            EditorUtility.SetDirty(tutorial);
            AssetDatabase.SaveAssets();
            return tutorial;
        }

        static TutorialPage CreatePage(Tutorial tutorial, PageSpec spec, int index)
        {
            var page = ScriptableObject.CreateInstance<TutorialPage>();
            page.Title = spec.Title;
            page.name = $"Page {index + 1}";
            page.NextButton = "ถัดไป";
            page.DoneButton = "เสร็จสิ้น";
            AssetDatabase.AddObjectToAsset(page, tutorial);

            var so = new SerializedObject(page);
            so.FindProperty("<IndexInTutorial>k__BackingField").intValue = index;
            so.ApplyModifiedPropertiesWithoutUndo();

            foreach (ParagraphSpec p in spec.Paragraphs)
                page.Paragraphs.Add(CreateParagraph(tutorial, p));
            EditorUtility.SetDirty(page);
            return page;
        }

        static ParagraphBase CreateParagraph(Tutorial tutorial, ParagraphSpec spec)
        {
            switch (spec)
            {
                case NarrativeSpec n:
                {
                    var p = ScriptableObject.CreateInstance<NarrativeParagraph>();
                    p.Text = n.Text;
                    return Embed(tutorial, p);
                }
                case CodeSpec c:
                {
                    var p = ScriptableObject.CreateInstance<CodeSampleParagraph>();
                    p.CodeSample = c.Code;
                    return Embed(tutorial, p);
                }
                case ImageSpec i:
                {
                    var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(i.AssetPath);
                    if (texture == null)
                        throw new ArgumentException("Image not found: " + i.AssetPath);
                    var p = ScriptableObject.CreateInstance<MediaParagraph>();
                    p.Media = new MediaContent { ContentType = MediaContent.MediaContentType.Image, Image = texture };
                    return Embed(tutorial, p);
                }
                case TaskSpec t:
                {
                    var p = ScriptableObject.CreateInstance<InstructionsParagraph>();
                    p.Title = t.Title;
                    p.Text = t.Text;
                    Embed(tutorial, p);
                    AddCriteria(tutorial, p, t.Criteria);
                    return p;
                }
                default:
                    throw new ArgumentException("Unknown paragraph spec " + spec);
            }
        }

        static T Embed<T>(Tutorial tutorial, T asset) where T : ScriptableObject
        {
            asset.hideFlags |= HideFlags.HideInHierarchy;
            asset.name = asset.GetType().Name;
            AssetDatabase.AddObjectToAsset(asset, tutorial);
            return asset;
        }

        static void AddCriteria(Tutorial tutorial, InstructionsParagraph paragraph, CriterionSpec[] specs)
        {
            var so = new SerializedObject(paragraph);
            SerializedProperty items = so.FindProperty("m_Criteria.m_Items");
            items.arraySize = specs.Length;
            for (int i = 0; i < specs.Length; i++)
            {
                var criterion = (Criterion)ScriptableObject.CreateInstance(specs[i].Type);
                specs[i].Configure?.Invoke(criterion);
                Embed(tutorial, criterion);

                SerializedProperty item = items.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("Type.m_TypeName").stringValue = specs[i].Type.AssemblyQualifiedName;
                item.FindPropertyRelative("Criterion").objectReferenceValue = criterion;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static TutorialContainer CreateContainer(string assetPath, string title, string subtitle,
            params (string heading, string text, Tutorial tutorial)[] sections)
        {
            AssetDatabase.DeleteAsset(assetPath);
            var container = ScriptableObject.CreateInstance<TutorialContainer>();
            container.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            container.Title = title;
            container.Subtitle = subtitle;
            var list = new List<TutorialContainer.Section>();
            foreach (var s in sections)
                list.Add(new TutorialContainer.Section
                {
                    Heading = s.heading,
                    Text = s.text,
                    Type = TutorialContainer.SectionType.Tutorial,
                    Tutorial = s.tutorial,
                });
            container.Sections = list.ToArray();
            AssetDatabase.CreateAsset(container, assetPath);
            return container;
        }
    }
}
