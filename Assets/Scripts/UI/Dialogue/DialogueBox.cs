using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour
{
    public event Action TextCrawlComplete;

    [SerializeField] TMP_Text text;

    /// <summary>
    /// Displays the dialogue on screen.
    /// </summary>
    public void DisplayDialogue(string dialogue)
    {
        Show();
        text.text = dialogue;
        TextCrawlComplete?.Invoke();
    }

    public void SkipTextCrawl()
    {
        //TODO: Implement text crawl (typewriter effect)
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
