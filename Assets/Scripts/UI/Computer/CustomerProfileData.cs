using UnityEngine;

public class CustomerProfileData 
{
    [SerializeField] public string customerName;
    [SerializeField] public Sprite customerSprite; 

    public CustomerProfileData(string customerName, Sprite customerSprite)
    {
        this.customerName = customerName;
        this.customerSprite = customerSprite;
    }
}
