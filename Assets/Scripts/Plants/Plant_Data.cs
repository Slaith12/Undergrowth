using UnityEngine;

[CreateAssetMenu(fileName = "Plant_Data", menuName = "Scriptable Objects/Plant_Data")]
public class Plant_Data : ScriptableObject
{
    public float price = 15;
    public Vector2 collisionSize = new Vector2(3.75f, 4.65f); //defaulting to airplant's size
    public Vector2 visualOffset = Vector2.zero;
    public new string name;
    public bool isFake;
    public string scientificName = "Florilis Unnamedis";
    public string seedName = "Unknown Seed";
    public int growthTime = 4;
    public Sprite plantSprite;
    public string size = "N/A";
    public string growthSpeed = "N/A";
    public string sunlightNeeds = "N/A";
    public string waterNeeds = "N/A";
    public string fertilizerNeeds = "N/A";
    public string healthRisks = "N/A";
    public string soilPreference = "N/A";
    [Multiline] public string plantFlavorText = "Placeholder Plant Description";
    [Multiline] public string plantSeedDescription = "Placeholder Seed Description";
}
