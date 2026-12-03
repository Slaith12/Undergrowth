using System;
using System.Data.Common;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class ComputerTab : MonoBehaviour
{
    private TextMeshProUGUI tabNameText;
    [SerializeField] public string tabName;
    public Button tabButton;
    public Button closeTabButton;
    public CustomerProfileData customerData;
    
    public event Action<string> OnTabPressed;
    public static ComputerTab Create(ComputerTab prefab, Transform parentTransform, CustomerProfileData data)
    {
        ComputerTab tab = Instantiate(prefab, parentTransform);
        tab.customerData = data; 
        tab.tabName = tab.customerData.customerName;
        tab.tabNameText = tab.GetComponentInChildren<TextMeshProUGUI>();
        tab.tabNameText.text = tab.tabName;
        tab.tabButton = tab.GetComponentInChildren<Button>();
        tab.closeTabButton = tab.tabButton.GetComponentsInChildren<Button>()[1];
        return tab;
    }
    
    public void SetTabPressCallback(UnityAction callback)
    {
        tabButton.onClick.RemoveAllListeners(); 
        tabButton.onClick.AddListener( callback );
    }

    public void SetTabCloseCallback(UnityAction callback)
    {
        closeTabButton.onClick.RemoveAllListeners();
        closeTabButton.onClick.AddListener(callback);
    }
}
