using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    // An instance of this manager 
    private static ShopManager _instance;
    public static ShopManager Instance => _instance;

    // The amount of characters that can show up each day
    [SerializeField] private int customersPerDay = 3;
    // The list of characters that will be attending the shop 
    private List<Character_Data> todaysQueue = new List<Character_Data>();
    // The current character
    private Character_Data currentCustomer;
    [SerializeField] private PlantManager plantManager;
    [SerializeField] private GrateMover grateMover;
    [SerializeField] private LeverClick leverClick;
    [SerializeField] private ShopDialogueManager dialogueManager;
    [SerializeField] private TutorialPanel tutorialPanel;
    [SerializeField] private GameObject gameCanvas;
    [SerializeField] private GameObject dayTracker;
    [SerializeField] private TextMeshProUGUI dayTrackerText;
    public int currentDay;

    // Events that get sent to the GameManager 
    public static event Action OnBackToMainMenu;
    public static event Action OnShopDayOver;

    public bool loadingShop;

    private void Awake()
    {
        // Set up the singleton 
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        _instance = this;
    }

    private void Start()
    {
        loadingShop = true;
        currentDay = GameManager.Instance.currentDay;
        dayTrackerText.text = "Day " + currentDay;
        gameCanvas.SetActive(false);

        // Subscribe to events
        tutorialPanel.Closed += HandleCloseTutorial;
        plantManager.PlantSold += HandlePlantSold;
        dialogueManager.OnRefuseService += HandleRefuseService;
        dialogueManager.OnStartSellPlant += HandleSellPlant;
        dialogueManager.DialogueEnded += OnDialogueComplete;
        leverClick.LeverClicked += HandleLeverClick;
    }

    /// <summary>
    /// Load and create the queue of customers that will be attending the shop 
    /// on this day
    /// </summary>
    public void CreateCustomerQueue()
    {
        // Clear the queue 
        todaysQueue.Clear();

        // Get the list of valid characters 
        List<Character_Data> data = GameManager.Instance.Character_Database.GetAllCharacters();
        
        // TODO: Make this based on the weights of the characters 

        // Loop through the list and pick random characters to spawn 
        for (int i = 0; i < customersPerDay; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, data.Count);
            todaysQueue.Add(data[randomIndex]);
            // Remove dupplicates 
            data.RemoveAt(randomIndex);
        }
    }

    /// <summary>
    /// Spawn the next Customer in the queue
    /// </summary>
    private void SpawnNextCustomer()
    {
        // If there are customers left to interact with 
        if (todaysQueue.Count > 0)
        {
            // Set the customer
            currentCustomer = todaysQueue[0]; 
            todaysQueue.RemoveAt(0);

            // Start the dialogue of this customer
            dialogueManager.StartDialogue(currentCustomer,currentDay);
        }
        // If there are no more customers left to interact with
        else
        {
            EndShopDay();
        }
    }

    /// <summary>
    /// Start the day at the shop
    /// </summary>
    public void StartShopDay()
    {
        Debug.Log("[ShopManager] - StartShopDay() - Day Number: " + currentDay);
        //currentDay = dayNumber;

        // Create the customer queue 
        CreateCustomerQueue();
        // Spawn the first customer 
        SpawnNextCustomer();
    }

    /// <summary>
    /// End the day at the shop
    /// </summary>
    private void EndShopDay()
    {
        Debug.Log("[ShopManager] - EndShopDay() Called");

        leverClick.canClickLever = true;
    }

    /// <summary>
    /// When a given section of dialogue is complete, spawn the next character
    /// </summary>
    private void OnDialogueComplete()
    {
        SpawnNextCustomer();
    }

    /// <summary>
    /// Handle what needs to happen when the player wants to refuse service 
    /// </summary>
    private void HandleRefuseService()
    {
        //TODO: Record the fact that the player refused service and adjust the character accordingly
    }

    /// <summary>
    /// Handle what needs to happen when the player is ready to sell a plant
    /// </summary>
    private void HandleSellPlant()
    {
        plantManager.sellMode = PlantManager.SellMode.RealPlant;
    }

    private void HandlePlantSold(Plant plantToSell)
    {
        Debug.Log("[ShopManager] - HandlePlantSold() Called");

        // Increase the player's money 
        PlayerMoneyManager.Instance.GainMoney(plantToSell.plantPrice);
        //TODO: Record the fact that the player sold a plant and adjust the character accordingly

        GameObject plant = plantToSell.gameObject;
        plant.SetActive(false);
        plantManager.sellMode = PlantManager.SellMode.None;
        GameManager.Instance.AudioSource.PlayOneShot(GameManager.Instance.sale, 1.0f);

        // Event is complete 
        dialogueManager.AdvanceDialogue();
    }

    /// <summary>
    /// Handle what happens when the player clicks on the lever
    /// </summary>
    private void HandleLeverClick()
    {
        Debug.Log("[ShopManager] - HandleLeverClick() Called");
        leverClick.canClickLever = false;
        // Close the grate 
        grateMover.CloseGrate();

        OnShopDayOver?.Invoke();
    }

    /// <summary>
    /// Handles what needs to happen when the player clicks the main menu button
    /// </summary>
    public void BackToMainMenu()
    {
        Debug.Log("[ShopManager] - BackToMainMenu() Called");
        // Fire event to the GameManager 
        OnBackToMainMenu?.Invoke();
    }

    private void HandleCloseTutorial()
    {
        gameCanvas.SetActive(true);
        StartShopDay();
    }
}
