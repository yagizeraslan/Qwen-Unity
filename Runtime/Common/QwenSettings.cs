using UnityEngine;

namespace YagizEraslan.Qwen.Unity
{
    [CreateAssetMenu(fileName = "QwenSettings", menuName = "Qwen/Settings")]
    public class QwenSettings : ScriptableObject
    {
        [Header("API Configuration")]
        [Tooltip("Your Qwen API Key (used at runtime)")]
        public string apiKey = "";
        
        [Header("Default Parameters")]
        [Tooltip("Default model to use for API requests")]
        public QwenModel defaultModel = QwenModel.Qwen_Plus;
        
        [Tooltip("Default temperature for API requests")]
        [Range(0f, 1f)]
        public float defaultTemperature = 0.7f;
        
        [Tooltip("Default max tokens for API requests")]
        [Range(1, 4000)]
        public int defaultMaxTokens = 1000;
        
        [Tooltip("Whether to use streaming by default")]
        public bool useStreaming = true;
    }
}