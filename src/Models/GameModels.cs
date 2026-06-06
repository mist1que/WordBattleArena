using System;
using System.Collections.Generic;

namespace WordMasterArena.Models
{
    // =====================================================
    // РЕЗУЛЬТАТ ОДНІЄЇ ГРИ
    // =====================================================
    [Serializable]
    public class GameResult
    {
        public DateTime Date { get; set; }
        public string GameMode { get; set; }      // Класичний, Час, Виживання тощо
        public string Category { get; set; }
        public string Difficulty { get; set; }
        public int PlayerScore { get; set; }
        public int ComputerScore { get; set; }
        public string Outcome { get; set; }       // "Win", "Loss", "Draw"
        public int WordsUsed { get; set; }
        public int RoundsPlayed { get; set; }
        public string LongestWord { get; set; }
        public double AverageResponseTime { get; set; }
        public int XPEarned { get; set; }

        public GameResult() { Date = DateTime.Now; }
    }

    // =====================================================
    // ТУРНІР - серія з 5 раундів
    // =====================================================
    [Serializable]
    public class Tournament
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime StartDate { get; set; } = DateTime.Now;
        public string Category { get; set; }
        public string Difficulty { get; set; }

        // Рахунок по раундах (3 = перемога, 1 = нічия, 0 = поразка)
        public List<int> RoundScores { get; set; } = new List<int>();

        public int CurrentRound => RoundScores.Count + 1; // поточний раунд (1-5)
        public bool IsFinished => RoundScores.Count >= 5;
        public int TotalPoints => RoundScores.Count > 0
            ? RoundScores[0] + (RoundScores.Count > 1 ? RoundScores[1] : 0)
              + (RoundScores.Count > 2 ? RoundScores[2] : 0)
              + (RoundScores.Count > 3 ? RoundScores[3] : 0)
              + (RoundScores.Count > 4 ? RoundScores[4] : 0)
            : 0;

        // Визначення переможця турніру
        public string Winner
        {
            get
            {
                if (!IsFinished) return "В процесі";
                // Максимум балів: 5 перемог × 3 = 15
                // Перемога якщо > 7 балів
                if (TotalPoints > 7) return "Гравець";
                if (TotalPoints < 8) return "Комп'ютер";
                return "Нічия";
            }
        }

        // Результат раунду (перемога/нічия/поразка)
        public void AddRoundResult(bool playerWon, bool isDraw)
        {
            if (isDraw)
                RoundScores.Add(1);
            else if (playerWon)
                RoundScores.Add(3);
            else
                RoundScores.Add(0);
        }
    }

    // =====================================================
    // ЗАПИС У ТАБЛИЦІ РЕЙТИНГУ
    // =====================================================
    [Serializable]
    public class LeaderboardEntry
    {
        public string PlayerName { get; set; }
        public int Level { get; set; }
        public int Rating { get; set; }
        public int Wins { get; set; }
        public int TotalGames { get; set; }
        public string Badge { get; set; }

        public double WinRate => TotalGames > 0 ? (double)Wins / TotalGames * 100 : 0;
    }

    // =====================================================
    // ЩОДЕННЕ ЗАВДАННЯ
    // =====================================================
    public class DailyTask
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public int RequiredCount { get; set; }
        public int XPReward { get; set; }
        public Func<Player, int> GetProgress { get; set; } // лямбда для отримання прогресу

        public int GetCurrentProgress(Player player) => GetProgress?.Invoke(player) ?? 0;
        public bool IsCompleted(Player player) => GetCurrentProgress(player) >= RequiredCount;
    }

    // Список щоденних завдань (генерується щодня)
    public static class DailyTaskList
    {
        public static DailyTask[] GetTodayTasks(Player player)
        {
            // Прості завдання для прикладу - в реальній грі рандомізуються
            return new DailyTask[]
            {
                new DailyTask
                {
                    Id = "play3",
                    Description = "Зіграти 3 матчі",
                    Icon = "🎮",
                    RequiredCount = 3,
                    XPReward = 30,
                    GetProgress = p => p.DailyGamesPlayed
                },
                new DailyTask
                {
                    Id = "score1000",
                    Description = "Набрати 1000 очок",
                    Icon = "⭐",
                    RequiredCount = 1000,
                    XPReward = 50,
                    GetProgress = p => p.DailyScore
                },
                new DailyTask
                {
                    Id = "words20",
                    Description = "Використати 20 слів",
                    Icon = "📝",
                    RequiredCount = 20,
                    XPReward = 40,
                    GetProgress = p => p.DailyWordsUsed
                },
                new DailyTask
                {
                    Id = "tournament",
                    Description = "Виграти турнір",
                    Icon = "🏆",
                    RequiredCount = 1,
                    XPReward = 100,
                    GetProgress = p => p.DailyTournamentWon ? 1 : 0
                },
            };
        }
    }
}
