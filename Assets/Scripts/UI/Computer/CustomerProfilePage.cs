using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CustomerProfilePage : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI customerNameText;
    [SerializeField] public Image customerImage;
    [SerializeField] public ConversationLog conversationLog;

    private void Start()
    {
        conversationLog.CreateConversationLogButtons();
    }
    public void ShowCustomerPage(CustomerProfileData data)
    {
        gameObject.SetActive(true);
        customerNameText.text = $"Name: <font=\"AlegreyaSans-Medium SDF\">{data.customerName}";
        customerImage.sprite = data.customerSprite;
    }

    public void HideCustomerPage()
    {
        gameObject.SetActive(false);
    }
}
