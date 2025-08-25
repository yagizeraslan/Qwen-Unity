using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace YagizEraslan.Qwen.Unity.Samples
{
    public class QwenChat : MonoBehaviour
    {
        [Header("UI References")]
        public TMP_InputField inputField;
        public Button sendButton;
        public RectTransform chatContainer;
        public ScrollRect scrollRect;
        public GameObject userMessagePrefab;
        public GameObject aiMessagePrefab;
        public TMP_Text statusText;

        [Header("Configuration")]
        public QwenSettings settings;

        private QwenChatController chatController;
        private bool isStreaming = false;
        private TMP_Text streamingText;

        private void Start()
        {
            // Validate references
            if (settings == null)
            {
                Debug.LogError("QwenSettings not assigned! Please assign it in the inspector.");
                statusText.text = "❌ Error: QwenSettings not assigned!";
                return;
            }

            if (inputField == null || sendButton == null || chatContainer == null)
            {
                Debug.LogError("UI references not properly assigned!");
                statusText.text = "❌ Error: UI references not assigned!";
                return;
            }

            if (userMessagePrefab == null || aiMessagePrefab == null)
            {
                Debug.LogError("Message prefabs not assigned!");
                statusText.text = "❌ Error: Message prefabs not assigned!";
                return;
            }

            // Initialize the chat controller
            var api = new QwenAPI(settings);
            chatController = new QwenChatController(
                api,
                settings.defaultModel.ToModelString(),
                OnMessageReceived,
                OnStreamingUpdate,
                settings.useStreaming
            );

            // Setup UI events
            sendButton.onClick.AddListener(OnSendButtonClicked);
            inputField.onSubmit.AddListener(_ => OnSendButtonClicked());

            statusText.text = "Ready! Type a message and press Send.";
        }

        private void OnSendButtonClicked()
        {
            if (string.IsNullOrWhiteSpace(inputField.text))
            {
                statusText.text = "Please enter a message.";
                return;
            }

            if (isStreaming)
            {
                statusText.text = "Please wait for the current response to complete.";
                return;
            }

            string userMessage = inputField.text;
            inputField.text = "";
            inputField.ActivateInputField();

            statusText.text = "Sending message...";
            chatController.SendUserMessage(userMessage);
        }

        private void OnMessageReceived(ChatMessage message, bool isUser)
        {
            // Run on main thread
            if (UnityEngine.Application.isPlaying)
            {
                AddMessageToUI(message, isUser);
                statusText.text = isUser ? "Message sent. Waiting for response..." : "Response received.";
            }
        }

        private void OnStreamingUpdate(string content)
        {
            // Run on main thread
            if (UnityEngine.Application.isPlaying)
            {
                if (streamingText != null)
                {
                    streamingText.text = content;
                    statusText.text = "Streaming response...";
                    ScrollToBottom();
                }
            }
        }

        private void AddMessageToUI(ChatMessage message, bool isUser)
        {
            GameObject messagePrefab = isUser ? userMessagePrefab : aiMessagePrefab;
            GameObject messageObj = Instantiate(messagePrefab, chatContainer);

            // Get the text component
            TMP_Text messageText = messageObj.GetComponentInChildren<TMP_Text>();
            if (messageText != null)
            {
                messageText.text = message.content;

                // If this is an AI message and we're streaming, keep a reference to update it
                if (!isUser && settings.useStreaming)
                {
                    streamingText = messageText;
                    isStreaming = true;
                }
            }

            // Set the message object name for easier debugging
            messageObj.name = isUser ? "UserMessage" : "AIMessage";

            ScrollToBottom();
        }

        private void ScrollToBottom()
        {
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 0f;
            Canvas.ForceUpdateCanvases();
        }

        private void OnDestroy()
        {
            chatController?.Dispose();
        }

        // Public method to clear chat history
        public void ClearChat()
        {
            foreach (Transform child in chatContainer)
            {
                Destroy(child.gameObject);
            }
            chatController?.ClearHistory();
            statusText.text = "Chat cleared.";
            streamingText = null;
            isStreaming = false;
        }

        // Public method to toggle streaming
        public void ToggleStreaming(bool useStreaming)
        {
            if (chatController != null)
            {
                // Note: In a real implementation, you would recreate the controller
                // For this sample, we're just updating the UI message
                statusText.text = $"Streaming {(useStreaming ? "enabled" : "disabled")}";
            }
        }
    }
}