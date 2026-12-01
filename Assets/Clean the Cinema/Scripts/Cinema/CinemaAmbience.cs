using System.Collections.Generic;
using UnityEngine;

public class CinemaAmbience : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip[] roundMusicClips;

    private float defaultPitch = 1f;

    private void Awake()
    {
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();
        if (musicSource != null)
            defaultPitch = musicSource.pitch;
    }

    private void Start()
    {
        RestoreDefaultMusic();
    }

    public bool TryPlayRandomTrack()
    {
        if (musicSource == null || roundMusicClips == null)
            return false;

        var choices = new List<AudioClip>();
        foreach (AudioClip clip in roundMusicClips)
        {
            if (clip != null && clip != musicSource.clip && !choices.Contains(clip))
                choices.Add(clip);
        }
        if (choices.Count == 0)
            return false;

        musicSource.clip = choices[Random.Range(0, choices.Count)];
        musicSource.pitch = Random.Range(0.9f, 1.1f);
        musicSource.loop = true;
        musicSource.Play();
        return true;
    }

    public void RestoreDefaultMusic()
    {
        if (musicSource == null || musicClip == null)
            return;

        bool changedClip = musicSource.clip != musicClip;
        musicSource.clip = musicClip;
        musicSource.pitch = defaultPitch;
        musicSource.loop = true;
        if (changedClip || !musicSource.isPlaying)
            musicSource.Play();
    }
}
