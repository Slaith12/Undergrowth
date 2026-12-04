using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ConversationLog : MonoBehaviour
{
    [SerializeField] List<string> conversations = new List<string>();
    [SerializeField] ConversationButton conversationButtonPrefab;
    [SerializeField] private GameObject conversationButtonGroup;
    [SerializeField] private TextMeshProUGUI conversationText;
    private List<ConversationButton> buttons;

    public void CreateConversationLogButtons()
    {
        // Also initialize buttons if it hasn't been initialized yet to avoid a NullReferenceException
        if (buttons == null)
        {
            buttons = new List<ConversationButton>();
        }

        for (int i = 0; i < conversations.Count; i++)
        {
            int index = i; // Capture a local copy for this specific iteration
            ConversationButton conversationButton = ConversationButton.Create(conversationButtonPrefab, conversationButtonGroup.transform, index + 1);
            conversationButton.SetConversationButtonCallback(delegate { UpdateConversation(index); });
            buttons.Add(conversationButton);
        }
    }

    public void UpdateConversation(int index)
    {
        conversationText.text = conversations[index];
    }
}
