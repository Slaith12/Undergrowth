using System;
using UnityEngine;

[Serializable]
public class CustomerProfileData 
{
    [SerializeField] public string customerName;
    [SerializeField] public Sprite customerSprite; 

    public CustomerProfileData(string customerName)
    {
        this.customerName = customerName;
        //this.customerSprite = customerSprite;
    }
}
