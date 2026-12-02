using UnityEngine;

public class TabController : MonoBehaviour
{
    // The prefab for the tabs 
    [SerializeField] private ComputerTab tabPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create a Home tab
        ComputerTab homeTab = ComputerTab.Create(tabPrefab, gameObject.transform, "Home");
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
