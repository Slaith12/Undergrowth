using TMPro;
using UnityEngine;

public class CustomerProfilePage : MonoBehaviour
{
    [SerializeField] public Sprite customerSprite;
    [SerializeField] public TextMeshProUGUI customerNameText;

    public void ShowCustomerPage(CustomerProfileData data)
    {
        gameObject.SetActive(true);
        customerNameText.text = data.customerName;
    }

    public void HideCustomerPage()
    {
        gameObject.SetActive(false);
    }
}
