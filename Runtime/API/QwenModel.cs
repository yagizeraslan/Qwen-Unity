namespace YagizEraslan.Qwen.Unity
{
    public enum QwenModel
    {
        Qwen_Turbo,
        Qwen_Plus,
        Qwen_Max
    }

    public static class QwenModelExtensions
    {
        public static string ToModelString(this QwenModel model)
        {
            return model switch
            {
                QwenModel.Qwen_Turbo => "qwen-turbo",
                QwenModel.Qwen_Plus => "qwen-plus",
                QwenModel.Qwen_Max => "qwen-max",
                _ => "qwen-plus"
            };
        }
    }
}