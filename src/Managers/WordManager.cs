using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WordMasterArena.Managers
{
    // =====================================================
    // МЕНЕДЖЕР СЛІВ - завантаження словників та перевірка
    // =====================================================
    public class WordManager
    {
        // Словник: категорія -> список слів
        private Dictionary<string, List<string>> _wordsByCategory = new Dictionary<string, List<string>>();

        // Всі слова з поточної гри (для уникнення повторів)
        private HashSet<string> _usedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Шлях до папки з файлами словників
        private string _dataPath;

        // Назви категорій та їх файли
        public static readonly Dictionary<string, string> Categories = new Dictionary<string, string>
        {
            { "Міста",      "cities.txt"      },
            { "Країни",     "countries.txt"   },
            { "Тварини",    "animals.txt"     },
            { "Птахи",      "birds.txt"       },
            { "Рослини",    "plants.txt"      },
            { "Квіти",      "flowers.txt"     },
            { "Їжа",        "food.txt"        },
            { "Напої",      "drinks.txt"      },
            { "Автомобілі", "cars.txt"        },
            { "Професії",   "professions.txt" },
        };

        // Конструктор
        public WordManager(string dataPath)
        {
            _dataPath = dataPath;
            LoadAllCategories();
        }

        // Завантаження всіх категорій із файлів
        private void LoadAllCategories()
        {
            foreach (var kvp in Categories)
            {
                string filePath = Path.Combine(_dataPath, "words", kvp.Value);
                if (File.Exists(filePath))
                {
                    // Читаємо рядки, прибираємо пробіли, пропускаємо порожні
                    var words = File.ReadAllLines(filePath)
                        .Select(w => w.Trim())
                        .Where(w => !string.IsNullOrEmpty(w))
                        .Select(w => w.ToLower())
                        .Distinct()
                        .ToList();

                    _wordsByCategory[kvp.Key] = words;
                }
                else
                {
                    // Якщо файл не знайдено - використовуємо вбудований мінімальний словник
                    _wordsByCategory[kvp.Key] = GetFallbackWords(kvp.Key);
                }
            }
        }

        // Вбудований мінімальний словник (якщо файли не знайдено)
        private List<string> GetFallbackWords(string category)
        {
            switch (category)
            {
                case "Міста":
                    return new List<string> { "київ", "харків", "одеса", "львів", "дніпро",
                        "запоріжжя", "кривий ріг", "миколаїв", "маріуполь", "луганськ",
                        "вінниця", "херсон", "полтава", "чернігів", "черкаси", "суми",
                        "житомир", "рівне", "івано-франківськ", "тернопіль" };
                case "Тварини":
                    return new List<string> { "лев", "вовк", "ведмідь", "лисиця", "заєць",
                        "їжак", "кабан", "олень", "рись", "зубр", "бобер", "видра",
                        "ласка", "тхір", "кунця", "борсук" };
                case "Птахи":
                    return new List<string> { "орел", "лелека", "соловей", "ластівка", "горобець",
                        "ворона", "сорока", "синиця", "зозуля", "дятел", "шпак", "сова",
                        "яструб", "журавель" };
                case "Країни":
                    return new List<string> { "україна", "польща", "франція", "іспанія", "туреччина",
                        "яке", "австрія", "угорщина", "румунія", "болгарія" };
                case "Їжа":
                    return new List<string> { "борщ", "вареники", "хліб", "каша", "суп",
                        "пиріг", "торт", "млинець", "котлета", "картопля", "яблуко",
                        "апельсин", "абрикос", "аґрус" };
                default:
                    return new List<string> { "слово", "текст", "мова", "буква", "речення" };
            }
        }

        // Отримати список слів для категорії та рівня складності
        public List<string> GetWordsForGame(string category, string difficulty)
        {
            if (!_wordsByCategory.ContainsKey(category))
                return new List<string>();

            var allWords = _wordsByCategory[category];

            // Фільтруємо за складністю (за довжиною слова як приклад)
            switch (difficulty)
            {
                case "Легкий":
                    // Легкі: короткі слова (до 6 літер)
                    return allWords.Where(w => w.Length <= 6).ToList();
                case "Середній":
                    // Середні: слова 4-9 літер
                    return allWords.Where(w => w.Length >= 4 && w.Length <= 9).ToList();
                case "Складний":
                    // Складний: всі слова
                    return allWords.ToList();
                case "Експерт":
                    // Експерт: всі слова + перевагу довгим
                    return allWords.OrderByDescending(w => w.Length).ToList();
                default:
                    return allWords.ToList();
            }
        }

        // Перевірка слова (є у словнику і не використовувалось)
        public WordValidationResult ValidateWord(string word, string category, char requiredStartLetter)
        {
            word = word.Trim().ToLower();

            // Перевірка на порожнє
            if (string.IsNullOrEmpty(word))
                return new WordValidationResult(false, "Введіть слово!");

            // Перевірка першої літери
            if (word[0] != char.ToLower(requiredStartLetter))
                return new WordValidationResult(false, $"Слово повинно починатися на літеру «{char.ToUpper(requiredStartLetter)}»!");

            // Перевірка на повтор
            if (_usedWords.Contains(word))
                return new WordValidationResult(false, "Це слово вже використовувалось!");

            // Перевірка в словнику
            if (!_wordsByCategory.ContainsKey(category) || !_wordsByCategory[category].Contains(word))
                return new WordValidationResult(false, "Цього слова немає у словнику обраної категорії!");

            return new WordValidationResult(true, "OK");
        }

        // Отримати відповідь комп'ютера (слово на задану літеру)
        public string GetComputerResponse(string category, char startLetter, string difficulty, int thinkTimeMs)
        {
            if (!_wordsByCategory.ContainsKey(category))
                return null;

            var available = _wordsByCategory[category]
                .Where(w => char.ToLower(w[0]) == char.ToLower(startLetter) && !_usedWords.Contains(w))
                .ToList();

            if (available.Count == 0) return null;

            // Вибір слова залежно від складності
            string chosen;
            var rng = new Random();
            switch (difficulty)
            {
                case "Легкий":
                    // Комп'ютер вибирає короткі слова
                    var easy = available.Where(w => w.Length <= 5).ToList();
                    chosen = easy.Count > 0
                        ? easy[rng.Next(easy.Count)]
                        : available[rng.Next(available.Count)];
                    break;
                case "Середній":
                    chosen = available[rng.Next(available.Count)];
                    break;
                case "Складний":
                    // Комп'ютер вибирає більш рідкісні (довгі) слова
                    var hard = available.OrderByDescending(w => w.Length).Take(5).ToList();
                    chosen = hard[rng.Next(hard.Count)];
                    break;
                case "Експерт":
                    // Завжди найдовше слово
                    chosen = available.OrderByDescending(w => w.Length).First();
                    break;
                default:
                    chosen = available[rng.Next(available.Count)];
                    break;
            }

            return chosen;
        }

        // Додати слово до використаних
        public void MarkWordAsUsed(string word)
        {
            _usedWords.Add(word.ToLower().Trim());
        }

        // Скинути список використаних слів (початок нової гри)
        public void ResetUsedWords()
        {
            _usedWords.Clear();
        }

        // Підрахунок очок за слово
        public int CalculateScore(string word, double responseTimeSeconds)
        {
            int score = 0;

            // Базові очки залежно від довжини
            if (word.Length >= 8)
                score += 20; // Довге слово
            else
                score += 10; // Звичайне слово

            // Бонус за швидку відповідь (менше 3 секунд)
            if (responseTimeSeconds < 3.0)
                score += 5;

            return score;
        }

        // Перевірити чи слово "рідкісне" (довше 10 літер)
        public bool IsRareWord(string word) => word.Length >= 10;

        // Кількість слів у категорії
        public int GetWordCount(string category)
        {
            return _wordsByCategory.ContainsKey(category)
                ? _wordsByCategory[category].Count
                : 0;
        }
    }

    // =====================================================
    // РЕЗУЛЬТАТ ПЕРЕВІРКИ СЛОВА
    // =====================================================
    public class WordValidationResult
    {
        public bool IsValid { get; }
        public string Message { get; }

        public WordValidationResult(bool isValid, string message)
        {
            IsValid = isValid;
            Message = message;
        }
    }
}
