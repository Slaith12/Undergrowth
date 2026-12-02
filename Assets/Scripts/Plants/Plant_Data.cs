using UnityEngine;

[CreateAssetMenu(fileName = "Plant_Data", menuName = "Scriptable Objects/Plant_Data")]
public class Plant_Data : ScriptableObject
{
    public float price = 15;
    public Vector2 collisionSize = new Vector2(3.75f, 4.65f); //defaulting to airplant's size
    public Vector2 visualOffset = Vector2.zero;
    public new string name;
    public bool isFake;
    public string scientificName; 
    public string seedName;
    public int growthTime = 4;
    public Sprite plantSprite;
    public string size;
    public string growthSpeed;
    public string sunlightNeeds;
    public string waterNeeds;
    public string fertilizerNeeds;
    public string healthRisks;
    public string soilPreference;
    [Multiline] public string plantFlavorText;
    [Multiline] public string plantSeedDescription;
}
