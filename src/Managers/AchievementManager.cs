using System;
using System.Collections.Generic;
using System.Linq;
using WordMasterArena.Models;

namespace WordMasterArena.Managers
{
    // =====================================================
    // МЕНЕДЖЕР ДОСЯГНЕНЬ - перевірка та видача нагород
    // =====================================================
    public class AchievementManager
    {
        private SaveManager _saveManager;

        // Подія - нове досягнення розблоковано
        public event Action<Achievement> OnAchievementUnlocked;

        public AchievementManager(SaveManager saveManager)
        {
            _saveManager = saveManager;
        }

        // Перевірити всі досягнення після гри
        // Повертає список нових досягнень
        public List<Achievement> CheckAchievements(Player player, GameResult lastResult)
        {
            var newlyUnlocked = new List<Achievement>();

            foreach (var ach in AchievementList.All)
            {
                // Пропускаємо вже розблоковані
                if (player.UnlockedAchievements.Contains(ach.Id)) continue;

                // Перевіряємо умову
                if (IsConditionMet(ach.Id, player, lastResult))
                {
                    // Розблоковуємо досягнення
                    player.UnlockedAchievements.Add(ach.Id);
                    player.AddXP(ach.XPReward); // Нараховуємо XP
                    newlyUnlocked.Add(ach);

                    // Публікуємо подію
                    OnAchievementUnlocked?.Invoke(ach);
                }
            }

            return newlyUnlocked;
        }

        // Умови отримання кожного досягнення
        private bool IsConditionMet(string achId, Player player, GameResult lastResult)
        {
            switch (achId)
            {
                case "first_win":
                    return player.Wins >= 1;

                case "collector":
                    return player.TotalGames >= 50;

                case "erudite":
                    return player.TotalWordsUsed >= 500;

                case "quick_mind":
                    // Остання гра - відповідь менш ніж за 3 секунди
                    return lastResult != null && lastResult.AverageResponseTime < 3.0;

                case "flawless":
                    // Виграти без жодної помилки (ComputerScore == 0)
                    return lastResult != null
                        && lastResult.Outcome == "Win"
                        && lastResult.ComputerScore == 0;

                case "champion":
                    return player.TournamentsWon >= 10;

                case "legend":
                    return player.Level >= 30;

                case "wordsmith":
                    return player.LongestWord != null && player.LongestWord.Length >= 12;

                case "streak5":
                    // Серію перевіряє GameEngine і записує в GameResult
                    return lastResult != null && lastResult.RoundsPlayed >= 5;

                case "speed_demon":
                    return lastResult != null
                        && lastResult.GameMode == "На час"
                        && lastResult.Outcome == "Win";

                case "survivor":
                    return lastResult != null
                        && lastResult.GameMode == "Виживання"
                        && lastResult.RoundsPlayed >= 10;

                case "all_categories":
                    // Потребує статистики по категоріях - спрощено
                    return player.TotalGames >= 30;

                case "comeback":
                    return player.Losses >= 5 && player.Wins > player.Losses;

                case "marathon":
                    return lastResult != null && lastResult.WordsUsed >= 100;

                default:
                    return false;
            }
        }

        // Отримати всі досягнення з прапором "отримано"
        public List<(Achievement Achievement, bool IsUnlocked)> GetAllWithStatus(Player player)
        {
            return AchievementList.All
                .Select(a => (a, player.UnlockedAchievements.Contains(a.Id)))
                .ToList();
        }
    }
}
