using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ConversationButton : MonoBehaviour
{
    public string buttonText;
    public TextMeshProUGUI buttonTextUI;
    private Button conversationButtonButton;

    public static ConversationButton Create(ConversationButton prefab, Transform parentTransform, int index)
    {
        ConversationButton conversationButton = Instantiate(prefab, parentTransform);
        conversationButton.buttonText = "Conversation " + index;
        conversationButton.conversationButtonButton = conversationButton.GetComponent<Button>();
        conversationButton.buttonTextUI = conversationButton.GetComponentInChildren<TextMeshProUGUI>();
        conversationButton.buttonTextUI.text = conversationButton.buttonText;
        return conversationButton;
    }

    public void SetConversationButtonCallback(UnityAction callback)
    {
        conversationButtonButton.onClick.RemoveAllListeners();
        conversationButtonButton.onClick.AddListener(callback);
    }
}
