using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DialogueSFXPlayer : MonoBehaviour
{
    public DialogueSFXSet sfxSet;
    public float minSfxDelay = 0.1f;

    private AudioSource audioSource;

    private float lastSfxTime;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
        lastSfxTime = Time.time - minSfxDelay;
    }

    public void PlaySound()
    {
        if (Time.time < lastSfxTime + minSfxDelay)
            return;
        sfxSet.PlayRandomClip(audioSource);
        lastSfxTime = Time.time;
    }
}