using System.Collections.Generic;
using UnityEngine;

public class AudioManager : PersistentSingleton<AudioManager>
{
    [SerializeField] private AudioSource _musicSource, _UISource;
    [SerializeField] private int _sfxPoolSize = 10;

    private readonly List<AudioSource> _sfxPool = new();
    private int _nextSfx;

    public bool IsMusicOn => !_musicSource.mute;
    public bool IsSfxOn { get; private set; } = true;

    private void Start()
    {
        for (int i = 0; i < _sfxPoolSize; i++)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            _sfxPool.Add(src);
        }
    }

    public void PlayEffect(AudioClip clip, float volume = 1f, float minPitch = 1f, float maxPitch = 1f, bool UI = false)
    {
        if (clip == null || _sfxPool.Count == 0) return;

        AudioSource src = null;

        if (UI)
        {
            src = _UISource;
        }
        else
        {
            src = _sfxPool[_nextSfx];
            _nextSfx = (_nextSfx + 1) % _sfxPool.Count;
        }
        
        src.clip = clip;
        src.volume = volume;
        src.pitch = Random.Range(minPitch, maxPitch);
        src.mute = !IsSfxOn;
        src.Play();
    }

    public void PlayMusic(AudioClip clip, float volume = 1f, bool loop = true)
    {
        if (clip == null) return;
        if (_musicSource.clip == clip && _musicSource.isPlaying) return; 

        _musicSource.clip = clip;
        _musicSource.volume = volume;
        _musicSource.loop = loop;
        _musicSource.Play();
    }

    /// <summary>
    /// Pause or unpause the specified audio source.
    /// </summary>
    /// <param name="source">The audio source to pause or unpause ("Music", "SFX", or "All").</param>
    /// <param name="pause">True to pause the audio source, false to unpause it.</param>
    public void ToggleSoundPause(string source, bool pause)
    {
        switch (source)
        {
            case "Music":
                if (pause) _musicSource.Pause();
                else _musicSource.UnPause();
                break;
            case "SFX":
                if(!pause)
                {
                    foreach (var src in _sfxPool) src.UnPause();
                }
                else
                {
                    foreach (var src in _sfxPool) src.Pause();
                }
                break;
            case "All":
                ToggleSoundPause("Music", pause);
                ToggleSoundPause("SFX", pause);
                break;
            default:
                Debug.LogWarning($"Unknown source: {source}");
                break;
        }
    }
   
    /// <summary>
    /// Stops the Music AudiSource from playing.
    /// </summary>
    public void StopMusic() => _musicSource.Stop();

    /// <summary>
    /// Stops the SFX AudioSources from playing.
    /// </summary>
    public void StopAllSounds()
    {
        _musicSource.Stop();
        foreach (var src in _sfxPool) src.Stop();
        _UISource.Stop();
    }

    /// <summary>
    /// Used to change the master volume of the game. This method takes a float value between 0 and 1, where 0 is muted and 1 is full volume.
    /// </summary>
    /// <param name="value"></param>
    public void ChangeMasterVolume(float value) => AudioListener.volume = value;

    /// <summary>
    /// Used to mute or unmute the music.
    /// </summary>
    public void ToggleMusic() => _musicSource.mute = !_musicSource.mute;

    /// <summary>
    /// Used to mute or unmute the sound effects, UI and gameplay.
    /// </summary>
    public void ToggleSFX()
    {
        IsSfxOn = !IsSfxOn;
        foreach (var src in _sfxPool) src.mute = !IsSfxOn;
        _UISource.mute = !IsSfxOn;
    }
}