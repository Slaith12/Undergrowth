using Ink.UnityIntegration;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Dialogue_Controller))]
public class ShopDialogueManager : MonoBehaviour
{
    // Events exposed to the ShopManager
    public event Action OnStartSellPlant;
    public event Action OnRefuseService;
    public event Action DialogueEnded;

    [Header("UI Components")]
    [SerializeField] private DialogueBox dialogueBox;
    [SerializeField] private Button nextDialogueButton;
    [SerializeField] private ChoicePanel choicePanel;
    [SerializeField] private TextMeshProUGUI characterName;
    [SerializeField] private FadeableSprite portraitRenderer;
    [SerializeField] DialogueSFXPlayer dialogueSFX;

    private Character_Database characterDatabase;
    private Dialogue_Controller dialogueController;

    private void Awake()
    {
        characterDatabase = GameManager.Instance.Character_Database;
        dialogueController = GetComponent<Dialogue_Controller>();
        // Hook up UI events
        dialogueBox.TextCrawlComplete += ShowContinueButton;
        dialogueBox.TextCrawlAdvance += dialogueSFX.PlaySound;
        nextDialogueButton.onClick.AddListener(dialogueController.AdvanceDialogue);
        choicePanel.OnChoiceSelected += dialogueController.SelectChoiceAndAdvance;
        portraitRenderer.OnFadeEnd += dialogueController.AdvanceDialogue;

        //Hook up to dialogue controller events
        dialogueController.InitializeDialogue += InitDialogueModel;
        dialogueController.OnDialogue += DisplayDialogue;
        dialogueController.OnChoiceSet += DisplayChoices;
        dialogueController.OnEvent += tags => { HideUI(); HandleDialogueTags(tags); };
        dialogueController.DialogueEnded += () => DialogueEnded?.Invoke();

        HideDialogue();
        HideChoices();
        HideContinueButton();
    }

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && dialogueBox.textCrawlInProgress)
            dialogueBox.SkipTextCrawl();
    }

    public void StartDialogue(Character_Data character, int day)
    {
        Debug.Log("[Shop Dialogue Manager] - Character: " + character.name + "Number of files: " + character.InkFiles.Count);
        dialogueSFX.sfxSet = character.dialogueSFXSet;
        // Set the file to the first file 
        InkFile inkFile = character.InkFiles[0];

        // If it's the second day or further, set the file to the second file 
        if (day > 1)
        {
            inkFile = character.InkFiles[1];
        }

        dialogueController.StartDialogue(inkFile.storyJson);
    }

    private void InitDialogueModel(Dialogue_Model model)
    {
        model.story.BindExternalFunction<float, float, float>("evnt_FadeCharacter", portraitRenderer.SetFade);
        model.story.BindExternalFunction<float>("SetCharacterAlpha", portraitRenderer.SetAlpha);
        model.story.BindExternalFunction("evnt_sell_plant", () => OnStartSellPlant?.Invoke());
        model.story.BindExternalFunction("refuse_service", () => OnRefuseService?.Invoke());
        portraitRenderer.SetAlpha(0);
        portraitRenderer.CancelFade();
    }

    //used for events in the ShopManager script
    public void AdvanceDialogue()
    {
        //simply pass the function call through to the dialogue controller
        dialogueController.AdvanceDialogue();
    }

    // Logic for displaying the text 
    public void DisplayDialogue(string _dialogueText, Dictionary<string, string> tags)
    {
        if(string.IsNullOrWhiteSpace(_dialogueText))
        {
            Debug.LogWarning("Empty string detected in dialogue! Make sure you're not leaving any spaces after [choices like this] #even with tags");
            dialogueController.QueueAdvanceDialogue();
            return;
        }
        HandleDialogueTags(tags);
        dialogueBox.DisplayDialogue(_dialogueText);
        HideChoices();
        HideContinueButton();
    }

    public void HideDialogue()
    {
        dialogueBox.Hide();
    }

    public void DisplayChoices(List<string> choiceTexts, Dictionary<string, string> _tags)
    {
        //ignore tags - they'd already be handled by the dialogue before
        choicePanel.ShowChoices(choiceTexts);
        HideContinueButton();
    }
    
    public void HideChoices()
    {
        choicePanel.HideChoices();
    }

    public void HideContinueButton()
    {
        nextDialogueButton.gameObject.SetActive(false);
    }

    public void ShowContinueButton()
    {
        nextDialogueButton.gameObject.SetActive(true);
    }

    public void HideUI()
    {
        HideDialogue();
        HideChoices();
        HideContinueButton();
    }

    public void HandleDialogueTags(Dictionary<string, string> tags)
    {
        string speakerId = tags.GetValueOrDefault("speaker");
        if (!string.IsNullOrEmpty(speakerId))
            SetSpeaker(speakerId);

        string portraitKey = tags.GetValueOrDefault("portrait");
        if (!string.IsNullOrEmpty(portraitKey))
            SetPortrait(portraitKey, speakerId);
    }

    private void SetSpeaker(string speakerId)
    {
        Character_Data character = characterDatabase.GetCharacter(speakerId);
        string displayName;
        if (speakerId == "Player")
        {
            displayName = "You";
        }
        else
        {
            if (character == null)
            {
                Debug.LogError($"Unable to set speaker to missing character \"{speakerId}\"");
                return;
            }
            else
            {
                displayName = character.DisplayName;
            }
        }

        characterName.text = displayName;
    }

    private void SetPortrait(string portraitKey, string speakerId)
    {
        string[] keyIds = portraitKey.Split('.');
        string characterId;
        //if portrait tag only includes a key, use the current speaker as the character
        //if portrait tag is listed as [name].[key], ignore speakerId and use the name provided instead
        if (keyIds.Length == 1)
        {
            characterId = speakerId;
        }
        else
        {
            characterId = keyIds[0];
            portraitKey = keyIds[1];
        }

        if (string.IsNullOrEmpty(characterId))
        {
            Debug.LogError("Character id required in order to set portrait.\n" +
                        "Either include a #speaker tag with the #portrait tag, or write the #portrait tag as \"[character].[portrait]\"");
            return;
        }

        Character_Data character = characterDatabase.GetCharacter(characterId);
        if (character == null)
        {
            Debug.LogError($"Unable to get portrait of missing character \"{characterId}\".");
            return;
        }

        Sprite sprite = character.GetSprite(portraitKey);
        if (sprite == null)
        {
            Debug.LogError($"Unable to get missing portrait \"{portraitKey}\" from character \"{characterId}\".");
        }

        portraitRenderer.sprite = sprite;
    }
}
