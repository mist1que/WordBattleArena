using System;

namespace WordMasterArena.Models
{
    // =====================================================
    // КЛАС ДОСЯГНЕННЯ - опис одного досягнення в грі
    // =====================================================
    [Serializable]
    public class Achievement
    {
        public string Id { get; set; }           // Унікальний ідентифікатор
        public string Name { get; set; }         // Назва досягнення
        public string Description { get; set; } // Опис умови отримання
        public string Icon { get; set; }         // Іконка (emoji)
        public int XPReward { get; set; }        // Нагорода в XP
        public bool IsSecret { get; set; }       // Чи прихована умова до відкриття

        // Конструктор
        public Achievement(string id, string name, string description, string icon, int xpReward, bool isSecret = false)
        {
            Id = id;
            Name = name;
            Description = description;
            Icon = icon;
            XPReward = xpReward;
            IsSecret = isSecret;
        }

        public Achievement() { }
    }

    // =====================================================
    // СПИСОК УСІХ ДОСЯГНЕНЬ ГРИ (статичний довідник)
    // =====================================================
    public static class AchievementList
    {
        public static Achievement[] All = new Achievement[]
        {
            new Achievement("first_win",      "Перша перемога",   "Виграй свою першу гру",              "🏆", 50),
            new Achievement("collector",      "Колекціонер",      "Зіграй 50 ігор",                     "🎮", 100),
            new Achievement("erudite",        "Ерудит",           "Введи 500 правильних слів",          "📚", 150),
            new Achievement("quick_mind",     "Швидкий розум",    "Введи слово менш ніж за 3 секунди",  "⚡", 75),
            new Achievement("flawless",       "Без помилок",      "Виграй гру без жодної помилки",      "✨", 120),
            new Achievement("champion",       "Чемпіон",          "Виграй 10 турнірів",                 "🥇", 200),
            new Achievement("legend",         "Легенда",          "Досягни 30-го рівня",                "👑", 500),
            new Achievement("wordsmith",      "Майстер слова",    "Введи слово з 12+ літер",            "🔤", 80),
            new Achievement("streak5",        "Серія x5",         "Досягни серії з 5 правильних слів",  "🔥", 60),
            new Achievement("speed_demon",    "Швидкий демон",    "Виграй у режимі на час (60 сек)",    "💨", 90),
            new Achievement("survivor",       "Виживальник",      "Виживи 10 раундів у режимі виживання","🛡️", 110),
            new Achievement("daily_hero",     "Щоденний герой",   "Виконай щоденне завдання 7 днів поспіль","📅", 140),
            new Achievement("all_categories", "Поліглот",         "Зіграй у всіх 10 категоріях",        "🌍", 130),
            new Achievement("comeback",       "Камбек",           "Переможи після 5 поразок",           "💪", 85, isSecret: true),
            new Achievement("marathon",       "Марафонець",       "Введи 100 слів за одну гру",         "🏃", 160, isSecret: true),
        };
    }
}
