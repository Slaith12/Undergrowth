using Ink.UnityIntegration;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

[Serializable]
public class CutsceneClip
{
    public string id;
    public VideoClip clip;
    public Sprite endFrame;
}

[RequireComponent(typeof(Dialogue_Controller), typeof(VideoPlayer))]
public class CutsceneManager : MonoBehaviour
{
    [Tooltip("The ink script that determines the cutscene.\n" +
        "Later on, this field should be the removed or made testing-only as the GameManager would decide the cutscene.")]
    [SerializeField] InkFile cutsceneFile;
    [Tooltip("The video clips available to the ink script.\n" +
        "The id of the clip needs to match the id given in the TransitionToClip function call.")]
    [SerializeField] List<CutsceneClip> clips;
    [Space]
    [SerializeField] Image stillFrame;
    [SerializeField] DialogueBox dialogueBox;
    [SerializeField] Button continueButton;

    private Dialogue_Controller dialogueController;
    private VideoPlayer videoPlayer;

    private float textDelayTime;
    private bool textIsAwaitingDelay = false;
    private Sprite nextStillFrame;

    private void Awake()
    {
        dialogueController = GetComponent<Dialogue_Controller>();
        videoPlayer = GetComponent<VideoPlayer>();
        dialogueController.InitializeDialogue += InitializeInkModel;
        dialogueController.OnDialogue += DisplayText;
        dialogueController.OnEvent += _ => HideText();
        dialogueController.DialogueEnded += OnCutsceneEnd;

        continueButton.onClick.AddListener(dialogueController.AdvanceDialogue);
        videoPlayer.started += _ => HideStillFrame();
    }

    private void Start()
    {
        //TODO: Move this function call to the GameManager, and have that decide what cutscene plays
        PlayCutscene(cutsceneFile);
    }

    public void PlayCutscene(InkFile cutscene)
    {
        dialogueController.StartDialogue(cutscene.storyJson);
    }

    private void InitializeInkModel(Dialogue_Model model)
    {
        model.story.BindExternalFunction<string, float>("evnt_TransitionToClip", TransitionToClip);
    }

    private void Update()
    {
        if (textIsAwaitingDelay)
        {
            Debug.Log($"Waiting for delay (Delay: {textDelayTime}, Time: {videoPlayer.time})");
            if (videoPlayer.isPlaying && videoPlayer.time >= textDelayTime)
            {
                textIsAwaitingDelay = false;
                dialogueController.AdvanceDialogue();
            }
            else if (Mouse.current.leftButton.wasPressedThisFrame && videoPlayer.isPlaying)
            {
                textIsAwaitingDelay = false;
                dialogueController.AdvanceDialogue();
                dialogueBox.SkipTextCrawl();
                videoPlayer.Pause();
                ShowStillFrame();
                ShowContinue();
            }
        }
        else if (dialogueBox.textCrawlInProgress || videoPlayer.isPlaying)
        {
            HideContinue();
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                dialogueBox.SkipTextCrawl();
                videoPlayer.Pause();
                ShowStillFrame();
                ShowContinue();
            }
        }
        else
        {
            //TODO: Have this only execute once per text line.
            ShowStillFrame();
            ShowContinue();
        }
    }

    private void TransitionToClip(string clipName, float delay)
    {
        CutsceneClip cutsceneClip = clips.Find(clip => clip.id == clipName);
        if(cutsceneClip == null)
        {
            Debug.LogError($"Unable to find clip {clipName}.");
            dialogueController.QueueAdvanceDialogue();
            return;
        }
        videoPlayer.clip = cutsceneClip.clip;
        videoPlayer.Play();
        textDelayTime = delay;
        textIsAwaitingDelay = true;
        nextStillFrame = cutsceneClip.endFrame;
    }

    private void DisplayText(string text, Dictionary<string, string> _tags)
    {
        dialogueBox.DisplayDialogue(text);
        HideContinue();
    }

    private void HideText()
    {
        dialogueBox.Hide();
        HideContinue();
    }

    private void ShowContinue()
    {
        continueButton.gameObject.SetActive(true);
    }

    private void HideContinue()
    {
        continueButton.gameObject.SetActive(false);
    }

    private void ShowStillFrame()
    {
        stillFrame.sprite = nextStillFrame;
        stillFrame.gameObject.SetActive(true);
    }

    private void HideStillFrame()
    {
        stillFrame.gameObject.SetActive(false);
    }

    private void OnCutsceneEnd()
    {
        GameManager.Instance.HandleGoToShop();
    }
}
