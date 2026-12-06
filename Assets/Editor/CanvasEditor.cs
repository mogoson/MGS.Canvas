/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  CanvasEditor.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  12/06/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MGS.Canvas.Editor
{
    [CustomEditor(typeof(UnityEngine.Canvas), true)]
    public class CanvasEditor : UnityEditor.Editor
    {
        [MenuItem("Tools/Canvas/Settings")]
        public static void FocusSettings()
        {
            var settings = LoadSettings();
            Selection.activeObject = settings;
        }

        protected const string DEFAULT_EDITOR_NAME = "UnityEditor.CanvasEditor";
        protected UnityEditor.Editor defaultEditor;
        protected Color tempColor;

        protected const string SETTINS_PATH = "Assets/Canvas/Editor/CanvasOrderSettings.asset";
        protected CanvasOrderSettings settings;
        protected SerializedProperty orderProperty;
        protected GUIContent[] options;
        protected int[] values;

        protected virtual void OnEnable()
        {
            defaultEditor = CreateDefaultEditor();
            settings = LoadSettings();
            orderProperty = serializedObject.FindProperty("m_SortingOrder");
            options = settings.options.Select(opt => new GUIContent($"{opt.name} ({opt.value})")).ToArray();
            values = settings.options.Select(opt => opt.value).ToArray();
        }

        protected virtual void OnDisable()
        {
            if (defaultEditor == null)
            {
                return;
            }
            DestroyImmediate(defaultEditor);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            if (defaultEditor == null)
            {
                base.OnInspectorGUI();
            }
            else
            {
                defaultEditor.OnInspectorGUI();
            }
            OnSortingOrderGUI();
            serializedObject.ApplyModifiedProperties();
        }

        protected virtual void OnSortingOrderGUI()
        {
            using (new GUILayout.HorizontalScope())
            {
                tempColor = GUI.color;
                GUI.color = Color.cyan;
                EditorGUILayout.IntPopup(orderProperty, options, values);
                GUI.color = tempColor;
                if (GUILayout.Button("Settings", GUILayout.ExpandWidth(false)))
                {
                    FocusSettings();
                }
            }
        }

        protected static CanvasOrderSettings LoadSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<CanvasOrderSettings>(SETTINS_PATH);
            if (settings == null)
            {
                settings = CreateInstance<CanvasOrderSettings>();
                settings.options = new CanvasOrderOption[] { new() { name = "Normal" } };
                CreateDirectory(SETTINS_PATH);
                AssetDatabase.CreateAsset(settings, SETTINS_PATH);
            }
            return settings;
        }

        protected static bool CreateDirectory(string path)
        {
            var dir = Path.GetDirectoryName(path);
            if (Directory.Exists(dir))
            {
                return true;
            }
            try
            {
                Directory.CreateDirectory(dir);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                return false;
            }
        }

        protected UnityEditor.Editor CreateDefaultEditor()
        {
            var editorAssembly = typeof(UnityEditor.Editor).Assembly;
            var editorType = editorAssembly.GetType(DEFAULT_EDITOR_NAME);
            if (editorType == null)
            {
                return null;
            }
            return CreateEditor(targets, editorType);
        }
    }
}