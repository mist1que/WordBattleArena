using System;
using System.Collections.Generic;

namespace WordMasterArena.Models
{
    // =====================================================
    // КЛАС ГРАВЦЯ - зберігає всі дані про користувача
    // =====================================================
    [Serializable]
    public class Player
    {
        // --- Основна інформація ---
        public string Name { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string AvatarColor { get; set; } = "#3B82F6";

        // --- Статистика ---
        public int TotalGames { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
        public int TotalScore { get; set; }
        public int TotalWordsUsed { get; set; }
        public int TournamentsWon { get; set; }
        public string LongestWord { get; set; } = "";
        public string FavoriteCategory { get; set; } = "";
        public double AverageResponseTime { get; set; }

        // --- Система прогресії ---
        public int Level { get; set; } = 1;
        public int XP { get; set; } = 0;
        public int Rating { get; set; } = 1000; // стартовий рейтинг

        // --- Досягнення ---
        public List<string> UnlockedAchievements { get; set; } = new List<string>();

        // --- Щоденні завдання ---
        public DateTime LastDailyReset { get; set; } = DateTime.Today;
        public int DailyGamesPlayed { get; set; }
        public int DailyWordsUsed { get; set; }
        public int DailyScore { get; set; }
        public bool DailyTournamentWon { get; set; }

        // --- Зручні властивості (обчислювані) ---

        // Відсоток перемог
        public double WinRate => TotalGames > 0 ? (double)Wins / TotalGames * 100 : 0;

        // XP для наступного рівня
        public int XPForNextLevel => Level * 200;

        // Прогрес до наступного рівня (0.0 - 1.0)
        public double LevelProgress => (double)XP / XPForNextLevel;

        // Назва рівня (титул)
        public string Title
        {
            get
            {
                if (Level >= 30) return "Легенда словника";
                if (Level >= 20) return "Майстер слова";
                if (Level >= 10) return "Ерудит";
                if (Level >= 5)  return "Знавець";
                return "Новачок";
            }
        }

        // Нагорода (значок)
        public string Badge
        {
            get
            {
                if (Rating >= 2000) return "💎 Діамант";
                if (Rating >= 1600) return "🥇 Платина";
                if (Rating >= 1400) return "🥇 Золото";
                if (Rating >= 1200) return "🥈 Срібло";
                return "🥉 Бронза";
            }
        }

        // Конструктор - створення нового гравця
        public Player(string name)
        {
            Name = name;
            RegistrationDate = DateTime.Now;
            Level = 1;
            XP = 0;
            Rating = 1000;
        }

        // Порожній конструктор для серіалізації
        public Player() { }

        // Додати XP та перевірити підвищення рівня
        // Повертає true якщо рівень підвищився
        public bool AddXP(int amount)
        {
            XP += amount;
            bool leveledUp = false;

            // Перевіряємо чи набрано достатньо XP для підвищення рівня
            while (XP >= XPForNextLevel && Level < 30)
            {
                XP -= XPForNextLevel;
                Level++;
                leveledUp = true;
            }

            return leveledUp;
        }

        // Скинути щоденні завдання (якщо новий день)
        public void ResetDailyIfNeeded()
        {
            if (LastDailyReset.Date < DateTime.Today)
            {
                LastDailyReset = DateTime.Today;
                DailyGamesPlayed = 0;
                DailyWordsUsed = 0;
                DailyScore = 0;
                DailyTournamentWon = false;
            }
        }
    }
}
