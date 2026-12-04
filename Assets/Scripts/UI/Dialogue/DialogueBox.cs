using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour
{
    /// <summary>
    /// Called whenever a new character is displayed as part of the text crawl.
    /// Will only be called once per frame, even if multiple characters are displayed in a frame
    /// </summary>
    public event Action TextCrawlAdvance;
    /// <summary>
    /// Called once the entire text has been displayed.
    /// </summary>
    public event Action TextCrawlComplete;

    [SerializeField] TMP_Text text;
    public float textCrawlDelay = 0.05f;

    public bool textCrawlInProgress => !string.IsNullOrEmpty(textToDisplay) && displayedTextIndex < textToDisplay.Length && displayedTextIndex > 0;

    private float textCrawlTimer;
    private string textToDisplay;
    private int displayedTextIndex;

    /// <summary>
    /// Displays the dialogue on screen.
    /// </summary>
    public void DisplayDialogue(string dialogue)
    {
        text.text = "";
        textToDisplay = dialogue;
        textCrawlTimer = 0;
        displayedTextIndex = 0;
        Show();
    }

    public void SkipTextCrawl()
    {
        if (string.IsNullOrEmpty(textToDisplay) || displayedTextIndex >= textToDisplay.Length)
            return;
        text.text = textToDisplay;
        displayedTextIndex = textToDisplay.Length;
        TextCrawlComplete?.Invoke();
    }

    private void Update()
    {
        if (string.IsNullOrEmpty(textToDisplay) || displayedTextIndex >= textToDisplay.Length)
            return;
        textCrawlTimer += Time.deltaTime;
        bool newChar = textCrawlTimer >= textCrawlDelay;
        while(textCrawlTimer >= textCrawlDelay && displayedTextIndex < textToDisplay.Length)
        {
            textCrawlTimer -= textCrawlDelay;
            displayedTextIndex++;
            text.text = textToDisplay.Substring(0, displayedTextIndex);
        }
        if (newChar)
            TextCrawlAdvance?.Invoke();
        if (displayedTextIndex >= textToDisplay.Length)
            TextCrawlComplete?.Invoke();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
}
