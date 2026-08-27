using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows;

namespace chess.Infrastructure.Services
{
    public static class SoundService
    {
        // Dictionary للحفاظ على الأصوات محملة في الرامات طوال فترة تشغيل البرنامج
        private static readonly Dictionary<string, SoundPlayer> soundCache = new Dictionary<string, SoundPlayer>();

        /// <summary>
        /// تحميل كاش الأصوات مسبقاً في الرامات عند بداية تشغيل اللعبة
        /// </summary>
        public static void Initialize()
        {
            // أسماء الملفات التي تريد تحميلها مسبقاً
            string[] soundFiles = { "move.wav", "capture.wav"};

            foreach (var fileName in soundFiles)
            {
                try
                {
                    string fullPath = Path.Combine(AppContext.BaseDirectory, "Sounds", fileName);

                    if (File.Exists(fullPath))
                    {
                        var player = new SoundPlayer(fullPath);
                        player.LoadAsync(); // تحميل الملف كاملاً في الـ Buffer الخاص بالرامات
                        soundCache[fileName] = player;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading sound {fileName}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// تشغيل الصوت فوراً من الرامات
        /// </summary>
        /// <param name="fileName">اسم الملف فقط شامل الامتداد، مثلاً: "move.wav"</param>
        public static void Play(string fileName)
        {
            if (soundCache.TryGetValue(fileName, out var player))
            {
                player.Play(); // تشغيل فوري وبدون أي Lag
            }
            else
            {
                // في حال عدم وجود الصوت في الكاش لأي سبب، يتم تحميله وتشغيله كملاذ أخير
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