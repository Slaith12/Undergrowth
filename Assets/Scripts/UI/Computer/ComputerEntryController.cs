using System;
using UnityEngine;
using System.Collections.Generic;

public class ComputerEntryController : MonoBehaviour
{
    [SerializeField] private ComputerEntry computerEntryPrefab;

    public event Action<CustomerProfileData> onEntryClick; 

    // Take in a list of customer profile data 
    // Populate all of it 

    public void CreateEntries(List<CustomerProfileData> customerProfiles)
    {
        // Loop through and create the entries 
        foreach (CustomerProfileData customer in customerProfiles)
        {
            // Create an entry 
            ComputerEntry entry = ComputerEntry.Create(computerEntryPrefab, gameObject.transform, customer);
            // Get the entries the delegate 
            entry.SetCallBack(delegate { onEntryClick?.Invoke(customer); });
        }
    }

    public void ShowCustomerEntries()
    {
        gameObject.SetActive(true);
    }

    public void HideEntries()
    {
        gameObject.SetActive(false);
    }

    private void Awake()
    {
        
    }
}
