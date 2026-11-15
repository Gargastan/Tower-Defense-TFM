using System.Collections.Generic;
using UnityEngine;

public class AudioManager : StaticInstance<AudioManager>
{
    [SerializeField] private AudioSource _musicSource;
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

    public void PlayEffect(AudioClip clip, float volume = 1f, float minPitch = 1f, float maxPitch = 1f)
    {
        if (clip == null || _sfxPool.Count == 0) return;

        AudioSource src = _sfxPool[_nextSfx];
        _nextSfx = (_nextSfx + 1) % _sfxPool.Count;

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

    public void StopMusic() => _musicSource.Stop();

    public void StopAllSounds()
    {
        _musicSource.Stop();
        foreach (var src in _sfxPool) src.Stop();
    }

    public void ChangeMasterVolume(float value) => AudioListener.volume = value;

    public void ToggleMusic() => _musicSource.mute = !_musicSource.mute;

    public void ToggleSFX()
    {
        IsSfxOn = !IsSfxOn;
        foreach (var src in _sfxPool) src.mute = !IsSfxOn;
    }
}