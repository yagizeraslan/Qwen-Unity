using System;

namespace YagizEraslan.Qwen.Unity
{
    [Serializable]
    public class ChatCompletionRequest
    {
        public string model;
        public ChatMessage[] messages;
        public float temperature = 0.7f;
        public int max_tokens = 1000;
        public bool stream = false;
        public string stop = null;
        
        public ChatCompletionRequest() { }
    }
}