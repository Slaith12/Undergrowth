using UnityEngine;
using System.Collections.Generic;

public class ComputerSystem : MonoBehaviour
{
    [SerializeField] private Computer computerObject;
    [SerializeField] private TabController tabController;
    [SerializeField] private ComputerEntryController customerEntryController;
    [SerializeField] private CustomerProfilePage customerProfilePage;

    private bool computerOpen = false;
    [SerializeField] private List<CustomerProfileData> customerProfiles = new List<CustomerProfileData>();


    private void Awake()
    {
        if (computerObject != null)
        {
            computerObject.OnComputerClick += OpenComputerUI;
        }

        if (customerEntryController != null)
        {
            customerEntryController.onEntryClick += HandleEntryClicked;
        }

        if (tabController != null)
        {
            tabController.OnOpenCustomerTab += HandleEntryClicked;
            tabController.OnCloseCustomerTab += HandleTabClosed;
            tabController.OnGoToHomePage += HandleHomeTabPressed;
        }
        CloseComputerUI();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create the entries 
        customerEntryController.CreateEntries(customerProfiles);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OpenComputerUI()
    {
        Debug.Log("[Computer System] - OpenComputerUI()");

        // Load in the entries given the list of them 
        HandleHomeTabPressed();
        gameObject.SetActive(true);
        computerOpen = true;
    }

    public void CloseComputerUI()
    {
        Debug.Log("[Computer System] - CloseComputerUI()");
        gameObject.SetActive(false);
        computerOpen = false;
    }

    public void HandleTabClosed(CustomerProfileData nextData)
    {
        HandleEntryClicked(nextData);
    }

    public void HandleEntryClicked(CustomerProfileData data)
    {
        // Open a tab for this entry 
        tabController.OpenTab(data);
        // Open the page for this entry 
        customerProfilePage.ShowCustomerPage(data);
        // Hide the customer entries 
        customerEntryController.HideEntries();
    }

    public void HandleHomeTabPressed()
    {
        // Open entry tab
        customerEntryController.ShowCustomerEntries();
        // Hide customer profile page 
        customerProfilePage.HideCustomerPage();
    }
}
