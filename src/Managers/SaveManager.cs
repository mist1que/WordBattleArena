using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using WordMasterArena.Models;

namespace WordMasterArena.Managers
{
    // =====================================================
    // МЕНЕДЖЕР ЗБЕРЕЖЕННЯ - читання/запис файлів даних
    // =====================================================
    public class SaveManager
    {
        private string _savePath;
        private string _profilesPath;
        private string _historyPath;
        private string _leaderboardPath;

        // Поточний гравець у пам'яті
        public Player CurrentPlayer { get; private set; }

        public SaveManager(string basePath)
        {
            _savePath      = Path.Combine(basePath, "saves");
            _profilesPath  = Path.Combine(_savePath, "profiles");
            _historyPath   = Path.Combine(_savePath, "history");
            _leaderboardPath = Path.Combine(_savePath, "leaderboard.json");

            // Створюємо папки якщо не існують
            Directory.CreateDirectory(_profilesPath);
            Directory.CreateDirectory(_historyPath);
        }

        // ---- ПРОФІЛЬ ГРАВЦЯ ----

        // Завантажити профіль по імені
        public Player LoadPlayer(string name)
        {
            string path = GetProfilePath(name);
            if (!File.Exists(path)) return null;

            try
            {
                string json = File.ReadAllText(path);
                CurrentPlayer = JsonConvert.DeserializeObject<Player>(json);
                return CurrentPlayer;
            }
            catch
            {
                return null;
            }
        }

        // Зберегти профіль гравця
        public void SavePlayer(Player player)
        {
            CurrentPlayer = player;
            string path = GetProfilePath(player.Name);
            string json = JsonConvert.SerializeObject(player, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        // Перевірити чи існує профіль
        public bool ProfileExists(string name)
        {
            return File.Exists(GetProfilePath(name));
        }

        // Отримати список всіх профілів
        public List<string> GetAllProfiles()
        {
            return Directory.GetFiles(_profilesPath, "*.json")
                .Select(f => Path.GetFileNameWithoutExtension(f))
                .ToList();
        }

        // Видалити профіль
        public void DeleteProfile(string name)
        {
            string path = GetProfilePath(name);
            if (File.Exists(path))
                File.Delete(path);
        }

        // Шлях до файлу профілю
        private string GetProfilePath(string name)
        {
            // Очищаємо ім'я від недозволених символів у назві файлу
            string safe = string.Concat(name.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));
            return Path.Combine(_profilesPath, safe + ".json");
        }

        // ---- ІСТОРІЯ МАТЧІВ ----

        // Зберегти результат гри
        public void SaveGameResult(Player player, GameResult result)
        {
            string path = GetHistoryPath(player.Name);
            List<GameResult> history = LoadGameHistory(player.Name);

            history.Insert(0, result); // Новий результат - на початок

            // Зберігаємо лише останні 50 матчів
            if (history.Count > 50)
                history = history.Take(50).ToList();

            string json = JsonConvert.SerializeObject(history, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        // Завантажити історію матчів гравця
        public List<GameResult> LoadGameHistory(string playerName)
        {
            string path = GetHistoryPath(playerName);
            if (!File.Exists(path)) return new List<GameResult>();

            try
            {
                string json = File.ReadAllText(path);
                return JsonConvert.DeserializeObject<List<GameResult>>(json) ?? new List<GameResult>();
            }
            catch
            {
                return new List<GameResult>();
            }
        }

        private string GetHistoryPath(string name)
        {
            string safe = string.Concat(name.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));
            return Path.Combine(_historyPath, safe + "_history.json");
        }

        // ---- ТАБЛИЦЯ РЕЙТИНГУ ----

        // Оновити таблицю лідерів
        public void UpdateLeaderboard(Player player)
        {
            var board = LoadLeaderboard();

            // Видаляємо старий запис цього гравця
            board.RemoveAll(e => e.PlayerName == player.Name);

            // Додаємо новий запис
            board.Add(new LeaderboardEntry
            {
                PlayerName = player.Name,
                Level = player.Level,
                Rating = player.Rating,
                Wins = player.Wins,
                TotalGames = player.TotalGames,
                Badge = player.Badge
            });

            // Сортуємо за рейтингом
            board = board.OrderByDescending(e => e.Rating).Take(10).ToList();

            string json = JsonConvert.SerializeObject(board, Formatting.Indented);
            File.WriteAllText(_leaderboardPath, json);
        }

        // Завантажити таблицю лідерів
        public List<LeaderboardEntry> LoadLeaderboard()
        {
            if (!File.Exists(_leaderboardPath)) return new List<LeaderboardEntry>();

            try
            {
                string json = File.ReadAllText(_leaderboardPath);
                return JsonConvert.DeserializeObject<List<LeaderboardEntry>>(json) ?? new List<LeaderboardEntry>();
            }
            catch
            {
                return new List<LeaderboardEntry>();
            }
        }
    }
}
