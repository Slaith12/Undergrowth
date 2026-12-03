using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class DialogueSFX
{
    public AudioClip sfxClip;

    [Tooltip("The default volume this clip is played at.")]
    public float volume = 0.8f;
    [Tooltip("The volume of the clip can randomly vary by this much from the default.")]
    public float volumeVariance = 0;

    [Tooltip("The default pitch/speed this clip is played at.")]
    public float pitch = 1;
    [Tooltip("The pitch of the clip can randomly vary by this much from the default.")]
    public float pitchVariance = 0.1f;

    [Tooltip("How far into the clip should the audio player start at?")]
    public float startOffset;
}

[CreateAssetMenu(menuName = "ScriptableObjects/Dialogue SFX Set")]
public class DialogueSFXSet : ScriptableObject
{
    public List<DialogueSFX> sfxList;
    public List<float> sfxWeights;

    public void PlayRandomClip(AudioSource audioPlayer)
    {
        float maxWeight = sfxWeights.Sum();
        float weight = Random.value * maxWeight;
        int index = 0;
        while(weight > sfxWeights[index])
        {
            weight -= sfxWeights[index];
            index++;
        }

        DialogueSFX sfx = sfxList[index];
        audioPlayer.volume = sfx.volume + (sfx.volumeVariance * (Random.value - 0.5f));
        audioPlayer.pitch = sfx.pitch + (sfx.pitchVariance * (Random.value - 0.5f));
        //audioPlayer.clip = sfx.sfxClip;
        //audioPlayer.time = sfx.startOffset;
        audioPlayer.PlayOneShot(sfx.sfxClip);
    }
}