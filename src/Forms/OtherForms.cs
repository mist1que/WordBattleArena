using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WordMasterArena.Managers;
using WordMasterArena.Models;

namespace WordMasterArena.Forms
{
    // =====================================================
    // ФОРМА РЕЗУЛЬТАТУ ГРИ
    // =====================================================
    public class GameResultForm : Form
    {
        public GameResultForm(GameResult result, Player player,
            List<Achievement> newAchievements, bool leveledUp)
        {
            this.Text = "Результат гри";
            this.Size = new Size(440, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 24;

            // Результат
            string emoji = result.Outcome == "Win" ? "🏆" : result.Outcome == "Draw" ? "🤝" : "😞";
            string title = result.Outcome == "Win" ? "Перемога!" : result.Outcome == "Draw" ? "Нічия!" : "Поразка";
            Color titleColor = result.Outcome == "Win" ? AppTheme.Success : result.Outcome == "Draw" ? AppTheme.Gold : AppTheme.Danger;

            var lblEmoji = new Label { Text = emoji, Font = new Font("Segoe UI Emoji", 42f), Location = new Point(180, y), Size = new Size(80, 80), BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter };
            var lblTitle = UIFactory.MakeLabel(title, 0, y + 76, new Font("Segoe UI", 20f, FontStyle.Bold), titleColor);
            lblTitle.Size = new Size(440, 40); lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.AddRange(new Control[] { lblEmoji, lblTitle });
            y += 130;

            // Рахунок
            var pnlScore = UIFactory.MakeCard(30, y, 372, 72, AppTheme.Surface);
            AddStat(pnlScore, "👤 Ваш рахунок", result.PlayerScore.ToString(), 20, 14, AppTheme.Accent);
            AddStat(pnlScore, "🤖 Комп'ютер",   result.ComputerScore.ToString(), 210, 14, AppTheme.TextSecondary);
            pnlScore.Paint += (s, e) => { using (var p = new Pen(AppTheme.Border)) e.Graphics.DrawRoundedRectangle(p, new Rectangle(0, 0, pnlScore.Width - 1, pnlScore.Height - 1), 8); };
            this.Controls.Add(pnlScore);
            y += 88;

            // Деталі
            AddStatRow("📝 Слів використано:", result.WordsUsed.ToString(), 30, y); y += 28;
            AddStatRow("⭐ XP зароблено:", "+" + result.XPEarned, 30, y, AppTheme.Gold); y += 28;
            AddStatRow("⏱ Серед. час відповіді:", $"{result.AverageResponseTime:F1} с", 30, y); y += 28;
            AddStatRow("🔤 Найдовше слово:", result.LongestWord ?? "—", 30, y); y += 28;
            AddStatRow("📈 Рейтинг:", $"{player.Rating} (" + (result.Outcome == "Win" ? "+25" : result.Outcome == "Loss" ? "-15" : "+5") + ")", 30, y, result.Outcome == "Win" ? AppTheme.Success : AppTheme.Danger); y += 34;

            if (leveledUp)
            {
                var lbl = UIFactory.MakeLabel($"🎉 РІВЕНЬ ПІДВИЩЕНО! Тепер рівень {player.Level} — {player.Title}", 30, y, AppTheme.FontBodyBold, AppTheme.Gold);
                this.Controls.Add(lbl);
                y += 28;
            }

            // Нові досягнення
            if (newAchievements?.Count > 0)
            {
                var lblAch = UIFactory.MakeLabel("🏅 Нові досягнення:", 30, y, AppTheme.FontBodyBold, AppTheme.Accent);
                this.Controls.Add(lblAch);
                y += 24;
                foreach (var ach in newAchievements)
                {
                    var lbl = UIFactory.MakeLabel($"  {ach.Icon} {ach.Name}", 30, y, AppTheme.FontBody, AppTheme.TextPrimary);
                    this.Controls.Add(lbl);
                    y += 22;
                }
            }

            // Кнопка закриття
            var btnClose = UIFactory.MakePrimaryButton("✓ Закрити", 140, Math.Max(y + 10, 440), 160, 42);
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
            this.ClientSize = new Size(440, Math.Max(y + 70, 500));
        }

        private void AddStat(Panel panel, string key, string val, int x, int y, Color valColor)
        {
            panel.Controls.Add(new Label { Text = key, Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary, Location = new Point(x, y), AutoSize = true, BackColor = Color.Transparent });
            panel.Controls.Add(new Label { Text = val, Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = valColor, Location = new Point(x, y + 18), AutoSize = true, BackColor = Color.Transparent });
        }

        private void AddStatRow(string key, string val, int x, int y, Color? valColor = null)
        {
            this.Controls.Add(UIFactory.MakeLabel(key, x, y, AppTheme.FontBody, AppTheme.TextSecondary));
            this.Controls.Add(UIFactory.MakeLabel(val, x + 220, y, AppTheme.FontBodyBold, valColor ?? AppTheme.TextPrimary));
        }
    }

    // =====================================================
    // ФОРМА ДОСЯГНЕНЬ
    // =====================================================
    public class AchievementForm : Form
    {
        public AchievementForm(Player player)
        {
            this.Text = "Досягнення";
            this.Size = new Size(720, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblTitle = UIFactory.MakeLabel("🎖 Досягнення", 24, 18, AppTheme.FontTitle, AppTheme.Accent);
            int unlocked = player.UnlockedAchievements.Count;
            var lblCount = UIFactory.MakeLabel($"Отримано: {unlocked} / {AchievementList.All.Length}", 24, 66, AppTheme.FontBody, AppTheme.TextSecondary);
            this.Controls.AddRange(new Control[] { lblTitle, lblCount });

            // Прогрес-бар загального прогресу
            var pnlBar = new Panel { Location = new Point(24, 90), Size = new Size(660, 12), BackColor = AppTheme.Surface };
            UIFactory.RoundCorners(pnlBar, 6);
            int filled = unlocked > 0 ? (int)(660.0 * unlocked / AchievementList.All.Length) : 0;
            var pnlFill = new Panel { Location = new Point(0, 0), Size = new Size(Math.Max(filled, 4), 12), BackColor = AppTheme.Accent };
            UIFactory.RoundCorners(pnlFill, 6);
            pnlBar.Controls.Add(pnlFill);
            this.Controls.Add(pnlBar);

            // Картки досягнень у сітці
            var panel = new FlowLayoutPanel
            {
                Location = new Point(16, 114),
                Size = new Size(676, 400),
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(8),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
            };

            foreach (var ach in AchievementList.All)
            {
                bool done = player.UnlockedAchievements.Contains(ach.Id);
                string desc = (!done && ach.IsSecret) ? "???" : ach.Description;
                var card = UIFactory.MakeAchievementCard(ach.Icon, ach.Name, desc, done, 0, 0);
                card.Margin = new Padding(6);
                panel.Controls.Add(card);
            }

            this.Controls.Add(panel);

            var btnClose = UIFactory.MakeSecondaryButton("Закрити", 280, 528, 160, 36);
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }
    }

    // =====================================================
    // ФОРМА СТАТИСТИКИ
    // =====================================================
    public class StatisticsForm : Form
    {
        public StatisticsForm(SaveManager saveManager, Player player)
        {
            this.Text = "Статистика";
            this.Size = new Size(540, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblTitle = UIFactory.MakeLabel("📊 Статистика гравця", 24, 18, AppTheme.FontTitle, AppTheme.Accent);
            var lblName = UIFactory.MakeLabel($"👤 {player.Name} · {player.Title}", 24, 66, AppTheme.FontH2);
            this.Controls.AddRange(new Control[] { lblTitle, lblName });

            int y = 104;
            var stats = new (string icon, string key, string val)[]
            {
                ("🎮", "Всього ігор:",          player.TotalGames.ToString()),
                ("🏆", "Перемог:",              player.Wins.ToString()),
                ("😞", "Поразок:",              player.Losses.ToString()),
                ("🤝", "Нічиїх:",               player.Draws.ToString()),
                ("📈", "% перемог:",            $"{player.WinRate:F1}%"),
                ("⭐", "Загальний рахунок:",    player.TotalScore.ToString()),
                ("📝", "Слів введено:",         player.TotalWordsUsed.ToString()),
                ("🔤", "Найдовше слово:",       string.IsNullOrEmpty(player.LongestWord) ? "—" : player.LongestWord),
                ("⏱", "Серед. час відповіді:", $"{player.AverageResponseTime:F1} с"),
                ("🏅", "Турнірів виграно:",     player.TournamentsWon.ToString()),
                ("⭐", "Рейтинг:",              player.Rating.ToString()),
                ("🎖", "Досягнень:",            player.UnlockedAchievements.Count.ToString()),
            };

            foreach (var (icon, key, val) in stats)
            {
                var row = UIFactory.MakeCard(24, y, 480, 34, AppTheme.Surface);
                row.Controls.Add(new Label { Text = icon + " " + key, Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary, Location = new Point(10, 8), AutoSize = true, BackColor = Color.Transparent });
                row.Controls.Add(new Label { Text = val, Font = AppTheme.FontBodyBold, ForeColor = AppTheme.TextPrimary, Location = new Point(330, 8), AutoSize = true, BackColor = Color.Transparent });
                this.Controls.Add(row);
                y += 38;
            }

            // Історія матчів
            var lblHist = UIFactory.MakeLabel("📋 Останні матчі", 24, y + 6, AppTheme.FontBodyBold);
            this.Controls.Add(lblHist);
            y += 30;

            var history = saveManager.LoadGameHistory(player.Name);
            var lstHist = new ListView
            {
                Location = new Point(24, y),
                Size = new Size(480, 100),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = AppTheme.FontSmall,
            };
            lstHist.Columns.Add("Дата", 90);
            lstHist.Columns.Add("Режим", 80);
            lstHist.Columns.Add("Результат", 70);
            lstHist.Columns.Add("Рахунок", 80);
            lstHist.Columns.Add("Слів", 50);

            foreach (var g in history)
            {
                var item = new ListViewItem(g.Date.ToString("dd.MM HH:mm"));
                item.SubItems.Add(g.GameMode);
                item.SubItems.Add(g.Outcome == "Win" ? "✅ Перемога" : g.Outcome == "Loss" ? "❌ Поразка" : "🤝 Нічия");
                item.SubItems.Add($"{g.PlayerScore}:{g.ComputerScore}");
                item.SubItems.Add(g.WordsUsed.ToString());
                if (g.Outcome == "Win") item.ForeColor = AppTheme.Success;
                else if (g.Outcome == "Loss") item.ForeColor = AppTheme.Danger;
                lstHist.Items.Add(item);
            }
            this.Controls.Add(lstHist);

            var btnClose = UIFactory.MakeSecondaryButton("Закрити", 180, y + 108, 180, 36);
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }
    }

    // =====================================================
    // ФОРМА РЕЙТИНГУ
    // =====================================================
    public class LeaderboardForm : Form
    {
        public LeaderboardForm(SaveManager saveManager)
        {
            this.Text = "Таблиця лідерів";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblTitle = UIFactory.MakeLabel("🏅 Топ-10 Гравців", 24, 18, AppTheme.FontTitle, AppTheme.Accent);
            this.Controls.Add(lblTitle);

            var lv = new ListView
            {
                Location = new Point(24, 70),
                Size = new Size(544, 360),
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                Font = AppTheme.FontBody,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
            };

            lv.Columns.Add("#",        36);
            lv.Columns.Add("Гравець", 140);
            lv.Columns.Add("Значок",   80);
            lv.Columns.Add("Рівень",   70);
            lv.Columns.Add("Рейтинг",  80);
            lv.Columns.Add("Перемог",  80);

            var board = saveManager.LoadLeaderboard();
            Color[] rowColors = { Color.FromArgb(255, 248, 220), Color.FromArgb(230, 230, 230), Color.FromArgb(255, 236, 210) };

            for (int i = 0; i < board.Count; i++)
            {
                var e = board[i];
                string medal = i == 0 ? "🥇" : i == 1 ? "🥈" : i == 2 ? "🥉" : $"{i + 1}.";
                var item = new ListViewItem(medal);
                item.SubItems.Add(e.PlayerName);
                item.SubItems.Add(e.Badge);
                item.SubItems.Add(e.Level.ToString());
                item.SubItems.Add(e.Rating.ToString());
                item.SubItems.Add(e.Wins.ToString());
                if (i < 3) item.BackColor = rowColors[i];
                lv.Items.Add(item);
            }
            this.Controls.Add(lv);

            var btnClose = UIFactory.MakeSecondaryButton("Закрити", 210, 440, 180, 36);
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }
    }

    // =====================================================
    // ФОРМА ТУРНІРУ
    // =====================================================
    public class TournamentForm : Form
    {
        private SaveManager _saveManager;
        private Player _player;
        private Tournament _tournament;
        private Label[] _roundLabels;
        private Label _lblPoints, _lblStatus;

        public TournamentForm(SaveManager saveManager, Player player)
        {
            _saveManager = saveManager;
            _player      = player;
            _tournament  = new Tournament { Category = "Тварини", Difficulty = "Середній" };

            this.Text = "Турнір";
            this.Size = new Size(520, 460);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Build();
        }

        private void Build()
        {
            var lblTitle = UIFactory.MakeLabel("🏆 Турнір — 5 раундів", 30, 20, AppTheme.FontTitle, AppTheme.Accent);
            var lblInfo  = UIFactory.MakeLabel("Перемога: 3 бали  |  Нічия: 1 бал  |  Поразка: 0 балів", 30, 68, AppTheme.FontBody, AppTheme.TextSecondary);
            this.Controls.AddRange(new Control[] { lblTitle, lblInfo });

            // Вибір категорії та складності
            var lblCat = UIFactory.MakeLabel("Категорія:", 30, 108, AppTheme.FontBodyBold);
            var cmbCat = new ComboBox { Location = new Point(140, 104), Size = new Size(160, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody };
            foreach (var c in WordManager.Categories.Keys) cmbCat.Items.Add(c);
            cmbCat.SelectedIndex = 0;
            cmbCat.SelectedIndexChanged += (s, e) => _tournament.Category = cmbCat.SelectedItem.ToString();

            var lblDiff = UIFactory.MakeLabel("Складність:", 310, 108, AppTheme.FontBodyBold);
            var cmbDiff = new ComboBox { Location = new Point(410, 104), Size = new Size(80, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody };
            cmbDiff.Items.AddRange(new[] { "Легкий", "Середній", "Складний" });
            cmbDiff.SelectedIndex = 1;
            cmbDiff.SelectedIndexChanged += (s, e) => _tournament.Difficulty = cmbDiff.SelectedItem.ToString();

            this.Controls.AddRange(new Control[] { lblCat, cmbCat, lblDiff, cmbDiff });

            // Індикатори раундів
            _roundLabels = new Label[5];
            for (int i = 0; i < 5; i++)
            {
                _roundLabels[i] = new Label
                {
                    Text = $"Раунд {i + 1}\n—",
                    Font = AppTheme.FontBodyBold,
                    ForeColor = AppTheme.TextSecondary,
                    Location = new Point(30 + i * 92, 148),
                    Size = new Size(84, 60),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = AppTheme.Surface,
                    BorderStyle = BorderStyle.FixedSingle,
                };
                this.Controls.Add(_roundLabels[i]);
            }

            _lblPoints = UIFactory.MakeLabel("Очки: 0 / 15", 30, 222, AppTheme.FontH2, AppTheme.Accent);
            _lblStatus = UIFactory.MakeLabel("Розпочніть перший раунд!", 30, 258, AppTheme.FontBody, AppTheme.TextSecondary);
            this.Controls.AddRange(new Control[] { _lblPoints, _lblStatus });

            var btnPlay   = UIFactory.MakePrimaryButton("▶ Грати раунд", 30, 300, 180, 44);
            var btnFinish = UIFactory.MakeDangerButton("🏳 Завершити", 224, 300, 160, 44);
            var btnClose  = UIFactory.MakeSecondaryButton("← Назад", 398, 300, 100, 44);

            btnPlay.Click += (s, e) => PlayRound();
            btnFinish.Click += (s, e) => FinishTournament();
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { btnPlay, btnFinish, btnClose });
        }

        private void PlayRound()
        {
            if (_tournament.IsFinished) { FinishTournament(); return; }

            // Запускаємо гру одного раунду
            var gameForm = new GameForm(_saveManager, _player, "Класичний", _tournament.Category, _tournament.Difficulty, 60);
            gameForm.ShowDialog(this);

            // Після гри — визначаємо результат раунду
            // (спрощення: читаємо останній результат з історії)
            var history = _saveManager.LoadGameHistory(_player.Name);
            if (history.Count > 0)
            {
                var last = history[0];
                bool won  = last.Outcome == "Win";
                bool draw = last.Outcome == "Draw";
                _tournament.AddRoundResult(won, draw);

                // Оновлюємо мітки раундів
                int idx = _tournament.RoundScores.Count - 1;
                if (idx >= 0 && idx < 5)
                {
                    int pts = _tournament.RoundScores[idx];
                    _roundLabels[idx].Text = $"Раунд {idx + 1}\n{(pts == 3 ? "✅" : pts == 1 ? "🤝" : "❌")}";
                    _roundLabels[idx].ForeColor = pts == 3 ? AppTheme.Success : pts == 1 ? AppTheme.Gold : AppTheme.Danger;
                    _roundLabels[idx].BackColor = pts == 3 ? Color.FromArgb(240, 253, 244) : pts == 1 ? Color.FromArgb(254, 249, 195) : Color.FromArgb(254, 242, 242);
                }

                _lblPoints.Text = $"Очки: {_tournament.TotalPoints} / 15";

                if (_tournament.IsFinished)
                    FinishTournament();
                else
                    _lblStatus.Text = $"Раунд {_tournament.CurrentRound} з 5. Продовжуйте!";
            }
        }

        private void FinishTournament()
        {
            if (!_tournament.IsFinished && _tournament.RoundScores.Count == 0) return;

            string winner = _tournament.Winner;
            if (winner == "Гравець")
            {
                _player.TournamentsWon++;
                _player.DailyTournamentWon = true;
                _player.AddXP(200);
                MessageBox.Show($"🏆 Ви виграли турнір!\nОчки: {_tournament.TotalPoints}/15\n+200 XP", "Чемпіон!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (winner == "Комп'ютер")
            {
                _player.AddXP(50);
                MessageBox.Show($"😞 Комп'ютер переміг у турнірі.\nОчки: {_tournament.TotalPoints}/15\n+50 XP", "Результат турніру", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _player.AddXP(80);
                MessageBox.Show($"🤝 Нічия в турнірі!\nОчки: {_tournament.TotalPoints}/15\n+80 XP", "Результат турніру", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            _saveManager.SavePlayer(_player);
            this.Close();
        }
    }

    // =====================================================
    // ФОРМА ПРОФІЛЮ
    // =====================================================
    public class ProfileForm : Form
    {
        public ProfileForm(SaveManager saveManager, Player player)
        {
            this.Text = "Профіль гравця";
            this.Size = new Size(460, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Аватар
            var pnlAvatar = new Panel { Location = new Point(180, 24), Size = new Size(100, 100), BackColor = AppTheme.Accent };
            UIFactory.RoundCorners(pnlAvatar, 50);
            pnlAvatar.Controls.Add(new Label { Text = player.Name.Substring(0, 1).ToUpper(), Font = new Font("Segoe UI", 36f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 0), Size = new Size(100, 100), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            this.Controls.Add(pnlAvatar);

            int y = 136;
            this.Controls.Add(new Label { Text = player.Name, Font = AppTheme.FontBig, ForeColor = AppTheme.TextPrimary, Location = new Point(0, y), Size = new Size(460, 36), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            y += 36;
            this.Controls.Add(new Label { Text = player.Title + "  " + player.Badge, Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary, Location = new Point(0, y), Size = new Size(460, 24), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            y += 34;

            // XP прогрес
            var pnlXP = new Panel { Location = new Point(40, y), Size = new Size(380, 12), BackColor = AppTheme.Surface };
            UIFactory.RoundCorners(pnlXP, 6);
            int filled = (int)(380 * player.LevelProgress);
            var pnlFill = new Panel { Location = new Point(0, 0), Size = new Size(Math.Max(filled, 4), 12), BackColor = AppTheme.Accent };
            UIFactory.RoundCorners(pnlFill, 6);
            pnlXP.Controls.Add(pnlFill);
            this.Controls.Add(pnlXP);
            y += 18;
            this.Controls.Add(UIFactory.MakeLabel($"XP: {player.XP} / {player.XPForNextLevel}  (Рівень {player.Level})", 40, y, AppTheme.FontSmall, AppTheme.TextSecondary));
            y += 28;

            var fields = new (string k, string v)[]
            {
                ("📅 Дата реєстрації:",   player.RegistrationDate.ToString("dd MMMM yyyy")),
                ("🎮 Всього ігор:",       player.TotalGames.ToString()),
                ("🏆 Перемог:",           player.Wins.ToString()),
                ("📊 % перемог:",         $"{player.WinRate:F1}%"),
                ("⭐ Рейтинговий бал:",   player.Rating.ToString()),
                ("🔤 Найдовше слово:",    string.IsNullOrEmpty(player.LongestWord) ? "—" : player.LongestWord),
                ("🎖 Досягнень:",         player.UnlockedAchievements.Count + " / " + AchievementList.All.Length),
            };

            foreach (var (k, v) in fields)
            {
                var row = UIFactory.MakeCard(40, y, 380, 30, AppTheme.Surface);
                row.Controls.Add(new Label { Text = k, Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary, Location = new Point(10, 8), AutoSize = true, BackColor = Color.Transparent });
                row.Controls.Add(new Label { Text = v, Font = AppTheme.FontBodyBold, ForeColor = AppTheme.TextPrimary, Location = new Point(250, 8), AutoSize = true, BackColor = Color.Transparent });
                this.Controls.Add(row);
                y += 34;
            }

            var btnClose = UIFactory.MakeSecondaryButton("Закрити", 150, y + 10, 160, 36);
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
            this.ClientSize = new Size(460, y + 60);
        }
    }

    // =====================================================
    // ФОРМА ПРАВИЛ
    // =====================================================
    public class RulesForm : Form
    {
        public RulesForm()
        {
            this.Text = "Правила гри";
            this.Size = new Size(520, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblTitle = UIFactory.MakeLabel("📖 Правила WordMaster Arena", 24, 18, AppTheme.FontH2, AppTheme.Accent);
            this.Controls.Add(lblTitle);

            var rtb = new RichTextBox
            {
                Location = new Point(24, 56),
                Size = new Size(460, 400),
                BorderStyle = BorderStyle.None,
                BackColor = AppTheme.Background,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextPrimary,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
            };
            rtb.Text =
                "🎯 МЕТА ГРИ\r\n" +
                "Набрати більше очок ніж комп'ютер.\r\n\r\n" +
                "📋 ОСНОВНІ ПРАВИЛА\r\n" +
                "• Кожне слово має починатися на останню літеру попереднього.\r\n" +
                "• Слова не можуть повторюватись.\r\n" +
                "• Всі слова перевіряються по словнику категорії.\r\n" +
                "• Помилка гравця дає 10 очок комп'ютеру.\r\n\r\n" +
                "💰 СИСТЕМА ОЧОК\r\n" +
                "• Звичайне слово: +10 очок\r\n" +
                "• Довге слово (8+ літер): +20 очок\r\n" +
                "• Рідкісне слово (10+ літер): +30 очок\r\n" +
                "• Швидка відповідь (<3 с): +5 бонус\r\n" +
                "• Серія 3+: множник ×2\r\n" +
                "• Серія 5+: множник ×3\r\n" +
                "• Серія 8+: множник ×4\r\n\r\n" +
                "🏆 РЕЖИМИ\r\n" +
                "• Класичний: 20 раундів, більше очок = перемога\r\n" +
                "• На час: введіть максимум слів за ліміт\r\n" +
                "• Виживання: час скорочується щоразу\r\n" +
                "• Турнір: 5 раундів, 3/1/0 балів\r\n" +
                "• Тренування: без штрафів і очок\r\n\r\n" +
                "⭐ ПРОГРЕСІЯ\r\n" +
                "• Отримуйте XP за кожну гру\r\n" +
                "• Підвищуйте рівень від Новачка до Легенди\r\n" +
                "• Виконуйте щоденні завдання для бонусного XP\r\n" +
                "• Відкривайте досягнення та підвищуйте рейтинг\r\n";

            this.Controls.Add(rtb);

            var btnClose = UIFactory.MakeSecondaryButton("Закрити", 180, 464, 160, 36);
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }
    }
}
