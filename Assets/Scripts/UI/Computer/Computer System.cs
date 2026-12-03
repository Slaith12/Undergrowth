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
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Temporarily creating profile data for each customer 
        CustomerProfileData prepper = new CustomerProfileData("Prepper");
        CustomerProfileData veteran = new CustomerProfileData("Veteran");
        CustomerProfileData kid = new CustomerProfileData("Kid");
        CustomerProfileData biologist = new CustomerProfileData("Biologist");
        CustomerProfileData journalist = new CustomerProfileData("Journalist");

        // Add them to list 
        customerProfiles.Add(prepper);
        customerProfiles.Add(veteran);
        customerProfiles.Add(kid);
        customerProfiles.Add(biologist);
        customerProfiles.Add(journalist);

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
