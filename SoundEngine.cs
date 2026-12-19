namespace SnakeGame.SoundEngine;

using System;
using System.Collections.Generic;
using System.IO;
using Raylib_cs;

class SoundManager
{
    private static readonly Dictionary<string, Sound> _sounds = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Music> _musics = new(StringComparer.OrdinalIgnoreCase);

    private static string? _currentMusicKey = null;
    private static bool _isMusicPaused = false;

    public static void _init(string soundsDir = "resources/audio/sounds", string musicDir = "resources/audio/music")
    {
        Raylib.InitAudioDevice();
        LoadSounds(soundsDir);
        LoadMusic(musicDir);
    }

    private static void LoadSounds(string dir)
    {
        if (!Directory.Exists(dir)) return;

        foreach (string path in Directory.EnumerateFiles(dir, "*.*", SearchOption.AllDirectories))
        {
            if (!IsAudioExtension(path)) continue;

            string key = GetAudioKey(dir, path);
            if (_sounds.ContainsKey(key)) continue;

            _sounds[key] = Raylib.LoadSound(path);
        }
    }

    private static void LoadMusic(string dir)
    {
        if (!Directory.Exists(dir)) return;

        foreach (string path in Directory.EnumerateFiles(dir, "*.*", SearchOption.AllDirectories))
        {
            if (!IsAudioExtension(path)) continue;

            string key = GetAudioKey(dir, path);
            if (_musics.ContainsKey(key)) continue;

            Music music = Raylib.LoadMusicStream(path);
            music.Looping = true;
            _musics[key] = music;
        }
    }

    private static string GetAudioKey(string baseDir, string filePath)
    {
        string relative = Path.GetRelativePath(baseDir, filePath);
        string withoutExt = Path.ChangeExtension(relative, null) ?? Path.GetFileNameWithoutExtension(filePath);
        return withoutExt.Replace('\\', '/');
    }

    private static bool IsAudioExtension(string path)
    {
        string ext = Path.GetExtension(path);
        return ext.Equals(".ogg", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".wav", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".mp3", StringComparison.OrdinalIgnoreCase);
    }

    public static void PlaySound(string name, float? volume = null)
    {
        if (!_sounds.TryGetValue(name, out Sound sound))
            return;

        if (volume.HasValue)
        {
            Raylib.SetSoundVolume(sound, Math.Clamp(volume.Value, 0.0f, 1.0f));
        }

        Raylib.PlaySound(sound);
    }

    public static void PlayMusic(string name, float volume = 0.2f)
    {
        if (!_musics.TryGetValue(name, out Music nextMusic))
            return;

        // Si ya es la canción activa, solo ajusta volumen y reanuda si estaba pausada
        if (_currentMusicKey != null &&
            _currentMusicKey.Equals(name, StringComparison.OrdinalIgnoreCase))
        {
            Raylib.SetMusicVolume(nextMusic, volume);
            if (_isMusicPaused)
            {
                Raylib.ResumeMusicStream(nextMusic);
                _isMusicPaused = false;
            }
            return;
        }

        // Detener la pista previa antes de arrancar la nueva
        if (_currentMusicKey != null && _musics.TryGetValue(_currentMusicKey, out Music prevMusic))
        {
            Raylib.StopMusicStream(prevMusic);
        }

        Raylib.SetMusicVolume(nextMusic, volume);
        Raylib.PlayMusicStream(nextMusic);
        _currentMusicKey = name;
        _isMusicPaused = false;
    }

    public static void PauseMusic()
    {
        if (_currentMusicKey != null && !_isMusicPaused &&
            _musics.TryGetValue(_currentMusicKey, out Music current))
        {
            Raylib.PauseMusicStream(current);
            _isMusicPaused = true;
        }
    }

    public static void ResumeMusic()
    {
        if (_currentMusicKey != null && _isMusicPaused &&
            _musics.TryGetValue(_currentMusicKey, out Music current))
        {
            Raylib.ResumeMusicStream(current);
            _isMusicPaused = false;
        }
    }

    public static void StopMusic()
    {
        if (_currentMusicKey != null && _musics.TryGetValue(_currentMusicKey, out Music current))
        {
            Raylib.StopMusicStream(current);
        }
        _currentMusicKey = null;
        _isMusicPaused = false;
    }

    public static void RestartMusic()
    {
        if (_currentMusicKey != null && _musics.TryGetValue(_currentMusicKey, out Music current))
        {
            Raylib.StopMusicStream(current);
            Raylib.PlayMusicStream(current);
            _isMusicPaused = false;
        }
    }

    public static void Update()
    {
        if (_currentMusicKey != null && !_isMusicPaused &&
            _musics.TryGetValue(_currentMusicKey, out Music current))
        {
            Raylib.UpdateMusicStream(current);
        }
    }

    public static void _deInit()
    {
        StopMusic();

        foreach (Sound sound in _sounds.Values)
            Raylib.UnloadSound(sound);
        _sounds.Clear();

        foreach (Music music in _musics.Values)
            Raylib.UnloadMusicStream(music);
        _musics.Clear();

        Raylib.CloseAudioDevice();
    }
}