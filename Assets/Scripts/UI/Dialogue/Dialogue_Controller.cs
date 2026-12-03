using Ink.UnityIntegration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Dialogue_Controller : MonoBehaviour
{
    private Dialogue_Model _model;

    public event Action<Dialogue_Model> InitializeDialogue;
    public event Action<string, Dictionary<string, string>> OnDialogue;
    public event Action<List<string>, Dictionary<string, string>> OnChoiceSet;
    public event Action<Dictionary<string, string>> OnEvent;
    public event Action DialogueEnded;

    public void StartDialogue(string scriptJson)
    {
        _model = new Dialogue_Model(scriptJson);
        //Bind Common.ink functions
        _model.story.BindExternalFunction<object>("DebugLog", Debug.Log);
        _model.story.BindExternalFunction<float>("evnt_Wait", time => { StartCoroutine(WaitThenAdvance(time)); });
        _model.story.BindExternalFunction<string>("PlaySFX", PlaySFX);

        //Let the scene initialize the model further (mostly with new functions)
        InitializeDialogue?.Invoke(_model);
        AdvanceDialogue();
    }

    private void PlaySFX(string sfxID)
    {
        switch(sfxID)
        {
            //TODO: Have GameManager have a dedicated function for playing sfx
            //  OR: Have shop-related sfx be handled by the shop scene, not the GameManager
            case "SFX_walkUp":
                GameManager.Instance.AudioSource.PlayOneShot(GameManager.Instance.walkUp, 1.0f);
                break;
            case "SFX_walkAway":
                GameManager.Instance.AudioSource.PlayOneShot(GameManager.Instance.walkAway, 1.0f);
                break;
            default:
                Debug.LogError($"Attempted to play invalid sfx ID: \"{sfxID}\"");
                break;
        }
    }

    /// <summary>
    /// <para>Advances the dialogue.</para>
    /// 
    /// <para>If an event would advance the dialogue immediately when called, do not use this function as it will cause a recursive loop. 
    /// Use QueueAdvanceDialogue() instead.</para>
    /// </summary>
    public void AdvanceDialogue()
    {
        StoryState state = _model.AdvanceStory();
        switch (state)
        {
            case StoryState.Dialogue:
                OnDialogue?.Invoke(_model.CurrentText, _model.GetTags());
                break;
            case StoryState.Choice:
                List<string> choiceTexts = _model.CurrentChoices.Select(choice => choice.text).ToList();
                OnChoiceSet?.Invoke(choiceTexts, _model.GetTags());
                break;
            case StoryState.Event:
                //The presenter does nothing during an event.
                //An event indicates that an external function was called, and that external function handles the event.
                OnEvent?.Invoke(_model.GetTags());
                break;
            case StoryState.End:
                EndDialogueInteraction();
                break;
            default:
                throw new Exception($"Unhandled story state detected: {state}");
        }
    }

    /// <summary>
    /// <para>Advances the dialogue at the end of the current frame.</para>
    /// 
    /// <para>This function is meant for events that would immediately advance the dialogue when called; doing so without a delay
    /// would cause an infinite recursive loop.</para>
    /// <para>If an event would advance the dialogue immediately when called, consider whether it actually needs to be an event.</para>
    /// </summary>
    public void QueueAdvanceDialogue()
    {
        StartCoroutine(WaitForFrameThenAdvance());
    }

    /// <summary>
    /// Selects a choice at the current dialogue position, then advances the dialogue.
    /// </summary>
    public void SelectChoiceAndAdvance(int index)
    {
        _model.ChooseIndex(index);
        AdvanceDialogue();
    }

    private IEnumerator WaitThenAdvance(float time)
    {
        yield return new WaitForSeconds(time);
        AdvanceDialogue();
    }

    private IEnumerator WaitForFrameThenAdvance()
    {
        yield return new WaitForEndOfFrame();
        AdvanceDialogue();
    }
   
    private void EndDialogueInteraction()
    {
        DialogueEnded.Invoke();
    }
}
