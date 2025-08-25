#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace YagizEraslan.Qwen.Unity
{
    public class QwenSettingsEditor : EditorWindow
    {
        private string apiKey = "";

        [MenuItem("Qwen/Settings")]
        public static void ShowWindow()
        {
            GetWindow<QwenSettingsEditor>("Qwen Settings");
        }

        private void OnEnable()
        {
            apiKey = EditorPrefs.GetString("QwenAPIKey", "");
        }

        private void OnGUI()
        {
            GUILayout.Label("Editor-only Dev API Key", EditorStyles.boldLabel);
            apiKey = EditorGUILayout.TextField("API Key", apiKey);

            if (GUILayout.Button("Save"))
            {
                EditorPrefs.SetString("QwenAPIKey", apiKey);
                Debug.Log("Qwen API key saved for editor testing.");
            }

            EditorGUILayout.HelpBox("API Key is stored securely in EditorPrefs and will not be included in builds.\nFor runtime builds, create a QwenSettings ScriptableObject asset instead.", MessageType.Info);
        }
    }
}
#endif