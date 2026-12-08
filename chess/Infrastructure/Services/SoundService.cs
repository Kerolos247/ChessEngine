using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows;

namespace chess.Infrastructure.Services
{
    public static class SoundService
    {
        private static readonly Dictionary<string, SoundPlayer> soundCache = new Dictionary<string, SoundPlayer>();

        public static void Initialize()
        {
            string[] soundFiles = { "move.wav", "capture.wav"};

            foreach (var fileName in soundFiles)
            {
                try
                {
                    string fullPath = Path.Combine(AppContext.BaseDirectory, "Sounds", fileName);

                    if (File.Exists(fullPath))
                    {
                        var player = new SoundPlayer(fullPath);
                        player.LoadAsync();
                        soundCache[fileName] = player;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading sound {fileName}: {ex.Message}");
                }
            }
        }

        public static void Play(string fileName)
        {
            if (soundCache.TryGetValue(fileName, out var player))
            {
                player.Play();
            }
            else
            {
                try
                {
                    string fullPath = Path.Combine(AppContext.BaseDirectory, "Sounds", fileName);
                    if (File.Exists(fullPath))
                    {
                        using (var tempPlayer = new SoundPlayer(fullPath))
                        {
                            tempPlayer.Play();
                        }
                    }
                }
                catch { }
            }
        }
    }
}
