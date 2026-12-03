using System;
using System.Collections.Generic;
using UnityEngine;

public class ChoicePanel : MonoBehaviour
{
    public event Action<int> OnChoiceSelected;

    [SerializeField] RectTransform buttonParent;
    [SerializeField] ChoiceButton choiceButtonPrefab;

    private List<ChoiceButton> buttons;

    private void Awake()
    {
        buttons = new();
    }

    /// <summary>
    /// Displays choices on screen.
    /// </summary>
    /// <param name="choiceTexts">The strings to be used for each choice.</param>
    public void ShowChoices(List<string> choiceTexts)
    {
        gameObject.SetActive(true);

        // If button cache doesn't have enough buttons, create more of them 
        for (int i = buttons.Count; i < choiceTexts.Count; i++)
        {
            // Add new buttons
            ChoiceButton newButton = Instantiate(choiceButtonPrefab, buttonParent);
            int buttonIndex = i; //temp variable needed for delegate, using i directly won't work

            newButton.SetCallback(delegate { OnChoiceSelected?.Invoke(buttonIndex); });
            buttons.Add(newButton);
        }

        // Initialize all used buttons 
        for (int i = 0; i < choiceTexts.Count; i++)
        {
            //We don't have to worry about the buttons' positions, the VerticalLayoutGroup component will handle it
            buttons[i].gameObject.SetActive(true);
            buttons[i].SetText(choiceTexts[i]);
        }

        // Hide all of the unused buttons 
        for (int i = choiceTexts.Count; i < buttons.Count; i++)
        {
            buttons[i].gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Hides choice buttons
    /// </summary>
    public void HideChoices()
    {
        gameObject.SetActive(false);
    }
}
