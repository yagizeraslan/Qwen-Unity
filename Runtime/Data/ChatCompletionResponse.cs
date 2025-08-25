using System;

namespace YagizEraslan.Qwen.Unity
{
    [Serializable]
    public class ChatCompletionResponse
    {
        public Choice[] choices;
        public string id;
        public string model;
        public long created;
        public Usage usage;

        [Serializable]
        public class Choice
        {
            public int index;
            public ChatMessage message;
            public Delta delta;
            public string finish_reason;
        }

        [Serializable]
        public class Delta
        {
            public string content;
        }

        [Serializable]
        public class Usage
        {
            public int prompt_tokens;
            public int completion_tokens;
            public int total_tokens;
        }
    }
}