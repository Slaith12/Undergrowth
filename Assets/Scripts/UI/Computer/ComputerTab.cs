using TMPro;
using UnityEngine;

public class ComputerTab : MonoBehaviour
{
    private TextMeshProUGUI tabNameText;
    [SerializeField] private string tabName;

    public static ComputerTab Create(ComputerTab prefab, Transform parentTransform, string _tabName)
    {
        ComputerTab tab = Instantiate(prefab, parentTransform);
        tab.tabName = _tabName;
        tab.tabNameText = tab.GetComponentInChildren<TextMeshProUGUI>();
        tab.tabNameText.text = tab.tabName;
        return tab;
    }

    public void TabPress()
    {
        Debug.Log($"The {tabName} tab was pressed");
    }
    
    public void CloseTab()
    {
        Debug.Log($"The {tabName} tab was closed");
    }

}
