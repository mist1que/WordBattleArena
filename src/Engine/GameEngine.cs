using System;
using System.Collections.Generic;
using System.Timers;
using WordMasterArena.Models;
using WordMasterArena.Managers;

namespace WordMasterArena.Engine
{
    // =====================================================
    // ІГРОВИЙ РУШІЙ - основна логіка гри
    // =====================================================
    public class GameEngine
    {
        // Залежності
        private WordManager _wordManager;

        // --- Стан поточної гри ---
        public GameState State { get; private set; }
        public string CurrentCategory { get; private set; }
        public string CurrentDifficulty { get; private set; }
        public string GameMode { get; private set; }

        // Список слів у поточній грі (для відображення)
        public List<WordEntry> WordHistory { get; private set; } = new List<WordEntry>();

        // Рахунок
        public int PlayerScore { get; private set; }
        public int ComputerScore { get; private set; }
        public int StreakCount { get; private set; }      // Серія правильних
        public int StreakMultiplier { get; private set; } = 1; // Множник x1-x4

        // Таймер для режиму "На час" та "Виживання"
        private System.Timers.Timer _gameTimer;
        public int TimeRemaining { get; private set; }   // Секунди, що залишились

        // Для вимірювання часу відповіді гравця
        private DateTime _turnStartTime;
        public double LastResponseTime { get; private set; }

        // Поточна обов'язкова перша літера
        public char RequiredStartLetter { get; private set; } = '\0';

        // Раунди (для турніру та виживання)
        public int RoundNumber { get; private set; } = 1;
        public int RoundsToPlay { get; private set; } = 10; // за замовчуванням

        // Чий хід: true = гравець, false = комп'ютер
        public bool IsPlayerTurn { get; private set; } = true;

        // Чи гра активна
        public bool IsGameRunning => State == GameState.Running;

        // --- Події ---
        public event Action<string, bool> OnWordPlayed;       // слово, чи гравець
        public event Action<string> OnGameMessage;            // повідомлення
        public event Action<GameResult> OnGameOver;           // результат гри
        public event Action<int> OnTimerTick;                 // залишок часу

        // Конструктор
        public GameEngine(WordManager wordManager)
        {
            _wordManager = wordManager;
            State = GameState.NotStarted;
        }

        // =====================================================
        // ЗАПУСК ГРИ
        // =====================================================
        public void StartGame(string category, string difficulty, string gameMode, int timeSeconds = 60)
        {
            CurrentCategory   = category;
            CurrentDifficulty = difficulty;
            GameMode          = gameMode;

            // Скидаємо стан
            PlayerScore    = 0;
            ComputerScore  = 0;
            StreakCount    = 0;
            StreakMultiplier = 1;
            RoundNumber    = 1;
            WordHistory.Clear();
            _wordManager.ResetUsedWords();
            RequiredStartLetter = '\0';
            IsPlayerTurn = true;
            State = GameState.Running;

            // Налаштовуємо таймер для відповідних режимів
            if (gameMode == "На час" || gameMode == "Виживання")
            {
                TimeRemaining = timeSeconds;
                StartTimer();
            }

            _turnStartTime = DateTime.Now;
            OnGameMessage?.Invoke("Гра розпочата! Введіть перше слово.");
        }

        // =====================================================
        // ХIД ГРАВЦЯ - обробка введеного слова
        // =====================================================
        public bool ProcessPlayerWord(string word)
        {
            if (!IsGameRunning || !IsPlayerTurn) return false;

            word = word.Trim().ToLower();
            LastResponseTime = (DateTime.Now - _turnStartTime).TotalSeconds;

            // Визначаємо обов'язкову літеру
            char required = RequiredStartLetter == '\0' ? word[0] : RequiredStartLetter;

            // Перевіряємо слово
            var validation = _wordManager.ValidateWord(word, CurrentCategory, required);

            if (!validation.IsValid)
            {
                // Помилка гравця
                if (GameMode != "Тренування")
                {
                    ComputerScore += 10; // Комп'ютер отримує очки за помилку гравця
                    StreakCount = 0;
                    StreakMultiplier = 1;
                    OnGameMessage?.Invoke("❌ " + validation.Message);

                    // У виживанні помилка = кінець гри
                    if (GameMode == "Виживання")
                    {
                        EndGame();
                        return false;
                    }
                }
                else
                {
                    OnGameMessage?.Invoke("❌ " + validation.Message + " (тренування - ніякого штрафу)");
                }
                return false;
            }

            // Слово прийнято!
            _wordManager.MarkWordAsUsed(word);
            int wordScore = _wordManager.CalculateScore(word, LastResponseTime) * StreakMultiplier;

            // Бонус за рідкісне слово
            if (_wordManager.IsRareWord(word))
                wordScore += 30;

            PlayerScore += wordScore;

            // Оновлюємо серію
            StreakCount++;
            UpdateStreakMultiplier();

            // Записуємо в історію
            WordHistory.Add(new WordEntry
            {
                Word = word,
                Score = wordScore,
                IsPlayer = true,
                ResponseTime = LastResponseTime
            });

            // Остання літера стає обов'язковим початком наступного
            RequiredStartLetter = word[word.Length - 1];

            OnWordPlayed?.Invoke(word, true);
            OnGameMessage?.Invoke($"✅ «{word}» — +{wordScore} очок!");

            // Тепер хід комп'ютера
            IsPlayerTurn = false;
            ProcessComputerTurn();

            return true;
        }

        // =====================================================
        // ХІД КОМП'ЮТЕРА
        // =====================================================
        private void ProcessComputerTurn()
        {
            if (!IsGameRunning) return;

            // Затримка для реалістичності
            System.Threading.Thread.Sleep(GetComputerThinkTime());

            string computerWord = _wordManager.GetComputerResponse(
                CurrentCategory, RequiredStartLetter, CurrentDifficulty, 0);

            if (computerWord == null)
            {
                // Комп'ютер не знайшов слова - гравець перемагає раунд!
                OnGameMessage?.Invoke("🏆 Комп'ютер не знайшов відповіді! Ваш раунд!");
                PlayerScore += 20;
                IsPlayerTurn = true;
                _turnStartTime = DateTime.Now;

                // Перевіряємо умову закінчення
                RoundNumber++;
                if (ShouldEndGame()) EndGame();
                return;
            }

            // Комп'ютер відповів
            _wordManager.MarkWordAsUsed(computerWord);
            int compScore = _wordManager.CalculateScore(computerWord, 1.0);
            ComputerScore += compScore;

            WordHistory.Add(new WordEntry
            {
                Word = computerWord,
                Score = compScore,
                IsPlayer = false
            });

            RequiredStartLetter = computerWord[computerWord.Length - 1];
            OnWordPlayed?.Invoke(computerWord, false);
            OnGameMessage?.Invoke($"🤖 Комп'ютер: «{computerWord}» — +{compScore} очок");

            IsPlayerTurn = true;
            _turnStartTime = DateTime.Now;

            // Перевіряємо завершення
            RoundNumber++;
            if (ShouldEndGame()) EndGame();
        }

        // Час "роздумів" комп'ютера залежно від складності
        private int GetComputerThinkTime()
        {
            switch (CurrentDifficulty)
            {
                case "Легкий":   return new Random().Next(2000, 4000);
                case "Середній": return new Random().Next(1000, 3000);
                case "Складний": return new Random().Next(500, 1500);
                case "Експерт":  return new Random().Next(200, 700);
                default:         return 1500;
            }
        }

        // Перевірка чи закінчити гру
        private bool ShouldEndGame()
        {
            if (GameMode == "Класичний" && RoundNumber > 20) return true;
            if (GameMode == "Тренування") return false; // Тренування не закінчується
            return false;
        }

        // =====================================================
        // ТАЙМЕР (для режимів "На час" і "Виживання")
        // =====================================================
        private void StartTimer()
        {
            _gameTimer = new System.Timers.Timer(1000); // Кожну секунду
            _gameTimer.Elapsed += OnTimerElapsed;
            _gameTimer.Start();
        }

        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            TimeRemaining--;
            OnTimerTick?.Invoke(TimeRemaining);

            if (TimeRemaining <= 0)
            {
                _gameTimer?.Stop();
                EndGame();
            }

            // Виживання: кожні 5 раундів зменшуємо час
            if (GameMode == "Виживання" && RoundNumber % 5 == 0)
            {
                TimeRemaining = Math.Max(TimeRemaining - 5, 5);
            }
        }

        // =====================================================
        // ЗАВЕРШЕННЯ ГРИ
        // =====================================================
        public void EndGame()
        {
            if (State != GameState.Running) return;

            _gameTimer?.Stop();
            State = GameState.Finished;

            // Визначаємо результат
            string outcome;
            if (PlayerScore > ComputerScore) outcome = "Win";
            else if (PlayerScore < ComputerScore) outcome = "Loss";
            else outcome = "Draw";

            // Формуємо результат
            var result = new GameResult
            {
                GameMode    = GameMode,
                Category    = CurrentCategory,
                Difficulty  = CurrentDifficulty,
                PlayerScore = PlayerScore,
                ComputerScore = ComputerScore,
                Outcome     = outcome,
                WordsUsed   = WordHistory.Count,
                RoundsPlayed = RoundNumber,
                LongestWord = GetLongestPlayerWord(),
                AverageResponseTime = GetAverageResponseTime(),
                XPEarned    = CalculateXPReward(outcome)
            };

            OnGameOver?.Invoke(result);
        }

        // Допоміжні методи
        private void UpdateStreakMultiplier()
        {
            if (StreakCount >= 8) StreakMultiplier = 4;
            else if (StreakCount >= 5) StreakMultiplier = 3;
            else if (StreakCount >= 3) StreakMultiplier = 2;
            else StreakMultiplier = 1;
        }

        private string GetLongestPlayerWord()
        {
            string longest = "";
            foreach (var entry in WordHistory)
                if (entry.IsPlayer && entry.Word.Length > longest.Length)
                    longest = entry.Word;
            return longest;
        }

        private double GetAverageResponseTime()
        {
            double total = 0; int count = 0;
            foreach (var entry in WordHistory)
                if (entry.IsPlayer) { total += entry.ResponseTime; count++; }
            return count > 0 ? total / count : 0;
        }

        private int CalculateXPReward(string outcome)
        {
            int xp = 0;
            if (outcome == "Win") xp = 50;
            else if (outcome == "Draw") xp = 20;
            else xp = 10;

            // Бонус за складність
            if (CurrentDifficulty == "Складний") xp += 20;
            if (CurrentDifficulty == "Експерт") xp += 40;

            return xp;
        }
    }

    // =====================================================
    // СТАН ГРИ
    // =====================================================
    public enum GameState
    {
        NotStarted,
        Running,
        Paused,
        Finished
    }

    // =====================================================
    // ЗАПИС СЛОВА В ГРІ
    // =====================================================
    public class WordEntry
    {
        public string Word { get; set; }
        public int Score { get; set; }
        public bool IsPlayer { get; set; }
        public double ResponseTime { get; set; }
    }
}
