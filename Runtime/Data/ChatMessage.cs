using System;

namespace YagizEraslan.Qwen.Unity
{
    [Serializable]
    public class ChatMessage
    {
        public string role;
        public string content;
        
        public ChatMessage() { }
        
        public ChatMessage(string role, string content)
        {
            this.role = role;
            this.content = content;
        }
    }
}