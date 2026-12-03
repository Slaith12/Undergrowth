using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ComputerEntry : MonoBehaviour
{
    private Sprite customerSprite;
    private CustomerProfileData customerProfileData;
    private Button entryButton; 
    

    public static ComputerEntry Create(ComputerEntry prefab, Transform parentTransform, CustomerProfileData customerProfileData)
    {
        ComputerEntry computerEntry = Instantiate(prefab, parentTransform);
        computerEntry.customerProfileData = customerProfileData;
        computerEntry.customerSprite = customerProfileData.customerSprite;
        computerEntry.entryButton = computerEntry.GetComponent<Button>();   
        Image image = computerEntry.GetComponent<Image>();
        image.sprite = computerEntry.customerSprite;
        return computerEntry;
    }

    public void SetCallBack(UnityAction callback)
    {
        entryButton.onClick.RemoveAllListeners();
        entryButton.onClick.AddListener(callback);
    }
}
