using System;
using System.Collections.Generic;
using UnityEngine;

public class TabController : MonoBehaviour
{
    // The prefab for the tabs 
    [SerializeField] private ComputerTab tabPrefab;
    [SerializeField] private List<ComputerTab> tabs;
    [SerializeField] private GameObject customerProfilePage;

    public event Action<CustomerProfileData> OnOpenCustomerTab;
    public event Action<CustomerProfileData> OnCloseCustomerTab;
    public event Action OnGoToHomePage; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tabs = new List<ComputerTab>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenTab(CustomerProfileData data)
    {
        bool tabExists = false; 

        foreach (ComputerTab tab in tabs)
        {
            if (tab.tabName == data.customerName)
            {
                tabExists = true;
            }
        }

        if (!tabExists)
        {
            ComputerTab tab = ComputerTab.Create(tabPrefab, gameObject.transform, data);
            tab.SetTabPressCallback(delegate { PressTab(data); });
            tab.SetTabCloseCallback(delegate { CloseTab(tab); });
            tabs.Add(tab);
        }
    }

    public void CloseTab(ComputerTab tab)
    {
        int index = tabs.IndexOf(tab);

        if (index > 0)
        {
            CustomerProfileData nextData = tabs[index - 1].customerData;
            tabs.Remove(tab);
            Destroy(tab.gameObject);
            OnCloseCustomerTab?.Invoke(nextData);
        }
        else
        {
            tabs.Remove(tab);
            Destroy(tab.gameObject);
            OnGoToHomePage?.Invoke();
        }
    }

    public void PressTab(CustomerProfileData data)
    {
        OnOpenCustomerTab?.Invoke(data);
    }
}
