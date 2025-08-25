using System;
using System.Threading.Tasks;
using UnityEngine.Networking;

namespace YagizEraslan.Qwen.Unity
{
    public static class UnityWebRequestAwaiter
    {
        public static TaskAwaiter GetAwaiter(this UnityWebRequestAsyncOperation asyncOp)
        {
            var tcs = new TaskCompletionSource<object>();
            asyncOp.completed += obj => { tcs.SetResult(null); };
            return ((Task)tcs.Task).GetAwaiter();
        }
    }
}