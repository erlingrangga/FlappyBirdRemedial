using System;
using System.IO;
using System.Text.Json;

namespace FlappyBirdRemedial.Managers
{
    public class HighScoreManager
    {
        private readonly string filePath;

        public HighScoreManager()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData
                ),
                "FlappyBirdRemedial"
            );

            Directory.CreateDirectory(folder);

            filePath = Path.Combine(folder, "highscore.json");
        }

        public int AmbilHighScore()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return 0;
                }

                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<int>(json);
            }
            catch
            {
                return 0;
            }
        }

        public void SimpanHighScore(int skor)
        {
            try
            {
                string json = JsonSerializer.Serialize(skor);

                File.WriteAllText(filePath, json);
            }
            catch (IOException)
            {
                // Penyimpanan dapat dicoba kembali
                // ketika skor tertinggi berubah lagi.
            }
        }
    }
}
