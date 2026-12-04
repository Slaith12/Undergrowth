using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FadeableSprite : MonoBehaviour
{
    public event Action OnFadeEnd;

    public Sprite sprite
    {
        get => renderer.sprite;
        set => renderer.sprite = value;
    }

    private bool fadeActive;
    private float fadeTimer;
    private float fadeMaxTimer;
    private float fadeStartAlpha;
    private float fadeEndAlpha;

    private new SpriteRenderer renderer;

    private void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (fadeActive)
        {
            fadeTimer -= Time.deltaTime;
            if (fadeTimer <= 0)
            {
                SetAlpha(fadeEndAlpha);
                fadeActive = false;
                OnFadeEnd?.Invoke();
            }
            else
            {
                SetAlpha(Mathf.Lerp(fadeEndAlpha, fadeStartAlpha, fadeTimer / fadeMaxTimer));
            }
        }
    }

    public void SetFade(float startAlpha, float endAlpha, float time)
    {
        SetAlpha(startAlpha);
        fadeActive = true;
        fadeTimer = time;
        fadeMaxTimer = time;
        fadeStartAlpha = startAlpha;
        fadeEndAlpha = endAlpha;
    }

    public void CancelFade(bool snapToEnd = false)
    {
        fadeActive = false;
        if (snapToEnd)
            SetAlpha(fadeEndAlpha);
    }

    public void SetAlpha(float alpha)
    {
        Color color = renderer.color;
        color.a = alpha;
        renderer.color = color;
    }
}