using UnityEngine;

public class ComputerEntry : MonoBehaviour
{
    private Sprite customerSprite;
    private CustomerProfileData customerProfileData;

    public static ComputerEntry Create(ComputerEntry prefab, Transform parentTransform, CustomerProfileData customerProfileData)
    {
        ComputerEntry computerEntry = Instantiate(prefab, parentTransform);
        computerEntry.customerProfileData = customerProfileData;
        computerEntry.customerSprite = customerProfileData.customerSprite;
        return computerEntry;
    }

    public void EntryPress()
    {
        
    }

}
