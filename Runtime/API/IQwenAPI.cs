using System.Threading.Tasks;

namespace YagizEraslan.Qwen.Unity
{
    public interface IQwenAPI
    {
        string ApiKey { get; }
        Task<ChatCompletionResponse> CreateChatCompletion(ChatCompletionRequest request);
    }
}