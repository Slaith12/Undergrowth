using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlantManager : MonoBehaviour
{
    public enum SellMode { None, RealPlant, FakePlant, AnyPlant }
    public SellMode sellMode = SellMode.None;
    public event Action<Plant> PlantSold;

    [SerializeField] private LayerMask plantLayer;
    [SerializeField] private Vector3 onMatPosition = new Vector3(0, 3.336f, -8.412f);
    private bool isDraggingPlant = false;
    private float initialZDistance;
    private Vector3 dragOffset;

    private Plant plantToSell;
    private Plant hoveredPlant;

    [SerializeField] private GameObject sellPlantButton;
    [SerializeField] private GameObject plantInformationPanel;
    [SerializeField] SellPlants sellCounter;

    [SerializeField] private TextMeshProUGUI plantTitleText;
    [SerializeField] private TextMeshProUGUI plantSubtitleText;
    [SerializeField] private TextMeshProUGUI plantInfoText;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        // Getting the position of the mouse
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

        if (isDraggingPlant)
            HandlePlantDrag(mouseScreenPosition);
        else
            HandlePlantHover(mouseScreenPosition);
    }

    private void HandlePlantHover(Vector2 mouseScreenPosition)
    {
        // Get the current plant 
        hoveredPlant = CheckOverPlant(mouseScreenPosition);

        // Exit early if no plant is being hovered or the player can't sell
        if (hoveredPlant == null || sellMode == SellMode.None)
        {
            HidePlantInformation();
            return;
        }

        //Hide the plant info panel if the plant's ready to be sold.
        if(plantToSell != hoveredPlant)
            ShowPlantInformation(hoveredPlant);

        // Drag a plant if it can be sold
        if (Mouse.current.leftButton.wasPressedThisFrame && CanSell(hoveredPlant))
        {
            StartDrag(mouseScreenPosition);
            // Hide the information screen 
            HidePlantInformation();
        }
    }

    private void HandlePlantDrag(Vector2 mouseScreenPosition)
    {
        ContinueDrag(mouseScreenPosition);
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            EndDrag();
        }
    }

    public bool CanSell(Plant plant)
    {
        return (plant.isFake && sellMode == SellMode.FakePlant)
            || (!plant.isFake && sellMode == SellMode.RealPlant)
            || sellMode == SellMode.AnyPlant;
    }

    public Plant CheckOverPlant(Vector2 screenPosition)
    {
        Ray ray = mainCamera.ScreenPointToRay(screenPosition);
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        // If the ray is over a plant 
        if (Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity, plantLayer))
        {
            return hitInfo.collider.gameObject.GetComponent<Plant>();   
        }
        else
        {
            return null;
        }
    }

    public void ShowPlantInformation(Plant plant)
    {
        if (plant.isFake)
            ShowFakePlantInformation(plant);
        plantTitleText.text = plant.plantName;
        plantSubtitleText.text = plant.plantScientificName;
        plantInfoText.text = $"Price: <font=\"AlegreyaSans-Medium SDF\">${plant.plantPrice}</font>\n\n" +
                             $"Size: <font=\"AlegreyaSans-Medium SDF\">{plant.plantSize}</font>\n\n" + 
                             $"Growth Speed: <font=\"AlegreyaSans-Medium SDF\">{plant.plantGrowthSpeed}</font>\n\n" +
                             $"Sunlight Needs: <font=\"AlegreyaSans-Medium SDF\">{plant.plantSunlightNeeds}</font>\n\n" +
                             $"Water Needs: <font=\"AlegreyaSans-Medium SDF\">{plant.plantWaterNeeds}</font>\n\n" +
                             $"Fertilizer Needs: <font=\"AlegreyaSans-Medium SDF\">{plant.plantFertilizerNeeds}</font>\n\n" +
                             $"Health Risks: <font=\"AlegreyaSans-Medium SDF\">{plant.plantHealthRisks}</font>\n\n" +
                             $"Soil Preference: <font=\"AlegreyaSans-Medium SDF\">{plant.plantSoilPreference}</font>\n\n" +
                             plant.plantFlavorText;

        // Activate the information panel 
        plantInformationPanel.gameObject.SetActive(true);
    }

    private void ShowFakePlantInformation(Plant plant)
    {
        plantTitleText.text = plant.plantName;
        plantSubtitleText.text = "(Fake Plant)";
        plantInfoText.text = $"Price: <font=\"AlegreyaSans-Medium SDF\">${plant.plantPrice}</font>\n\n" +
                             $"Size: <font=\"AlegreyaSans-Medium SDF\">{plant.plantSize}</font>\n\n" +
                             plant.plantFlavorText;
    }

    public void HidePlantInformation()
    {
        // Deactivate the information panel
        plantInformationPanel.gameObject.SetActive(false);
    }

    public void ShowSellButton()
    {
        sellPlantButton.SetActive(true);
    }

    public void HideSellButton()
    {
        sellPlantButton.SetActive(false);
    }

    public void SoldPlant()
    {
        //Reset 
        HideSellButton();
        sellMode = SellMode.None;
        PlantSold?.Invoke(plantToSell);
    }


    private void HandlePlantPlacedOnMat(Plant currentPlant)
    {
        //only allow 1 plant on the mat at a time
        if(plantToSell != null && plantToSell != currentPlant)
        {
            plantToSell.ResetPosition();
        }
        // Let go of the mat and place it on the mat
        currentPlant.transform.localPosition = onMatPosition;
        plantToSell = currentPlant;
        ShowSellButton();
        // Hide the information 
        HidePlantInformation();
    }


    private void StartDrag(Vector2 screenPosition)
    {
        isDraggingPlant = true;
        initialZDistance = mainCamera.WorldToScreenPoint(hoveredPlant.transform.position).z;
        if (hoveredPlant == plantToSell)
        {
            plantToSell = null;
            HideSellButton();
        }
    }

    private void ContinueDrag(Vector2 screenPosition)
    {
        // Transfor screen coordinates back into 3d point 
        Vector3 mouseWorldSpace = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, initialZDistance));

        // Update plant position 
        hoveredPlant.transform.position = mouseWorldSpace + dragOffset;
    }

    private void EndDrag()
    {
        isDraggingPlant = false;
        if(sellCounter.IsOnMat(hoveredPlant.gameObject))
        {
            HandlePlantPlacedOnMat(hoveredPlant);
        }
        else
        {
            hoveredPlant.ResetPosition();
        }
    }
}
