using System;
using System.Drawing;
using System.Windows.Forms;
using WordMasterArena.Managers;
using WordMasterArena.Models;

namespace WordMasterArena.Forms
{
    // =====================================================
    // ГОЛОВНЕ МЕНЮ
    // =====================================================
    public class MainMenuForm : Form
    {
        private SaveManager _saveManager;
        private Player _player;

        // Верхня панель профілю
        private Panel _pnlHeader;
        private Label _lblPlayerName, _lblLevel, _lblRating, _lblBadge;
        private Panel _pnlXPBar;

        public MainMenuForm(SaveManager saveManager, Player player)
        {
            _saveManager = saveManager;
            _player = player;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "WordMaster Arena — Головне меню";
            this.Size = new Size(720, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            BuildHeader();
            BuildMenuGrid();
            BuildDailyTasks();
        }

        // Верхня панель з інформацією про гравця
        private void BuildHeader()
        {
            _pnlHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(720, 110),
                BackColor = AppTheme.Accent,
            };

            // Аватар (коло з першою літерою)
            var pnlAvatar = new Panel
            {
                Location = new Point(20, 18),
                Size = new Size(70, 70),
                BackColor = Color.White,
            };
            UIFactory.RoundCorners(pnlAvatar, 35);
            var lblAvatar = new Label
            {
                Text = _player.Name.Substring(0, 1).ToUpper(),
                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = AppTheme.Accent,
                Location = new Point(0, 0),
                Size = new Size(70, 70),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
            };
            pnlAvatar.Controls.Add(lblAvatar);

            _lblPlayerName = new Label
            {
                Text = _player.Name,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(104, 14),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            _lblLevel = new Label
            {
                Text = $"Рівень {_player.Level} · {_player.Title}",
                Font = AppTheme.FontBody,
                ForeColor = Color.FromArgb(219, 234, 254),
                Location = new Point(104, 42),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            // XP прогрес-бар
            var xpLabel = new Label
            {
                Text = $"XP: {_player.XP} / {_player.XPForNextLevel}",
                Font = AppTheme.FontSmall,
                ForeColor = Color.FromArgb(219, 234, 254),
                Location = new Point(104, 62),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            _pnlXPBar = new Panel
            {
                Location = new Point(104, 78),
                Size = new Size(280, 10),
                BackColor = Color.FromArgb(37, 99, 235),
            };
            UIFactory.RoundCorners(_pnlXPBar, 5);

            int filled = (int)(280 * _player.LevelProgress);
            var pnlXPFill = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(Math.Max(filled, 4), 10),
                BackColor = Color.White,
            };
            UIFactory.RoundCorners(pnlXPFill, 5);
            _pnlXPBar.Controls.Add(pnlXPFill);

            // Рейтинг та значок
            _lblRating = new Label
            {
                Text = $"⭐ {_player.Rating}",
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.Gold,
                Location = new Point(560, 20),
                AutoSize = true,
                BackColor = Color.Transparent,
            };
            _lblBadge = new Label
            {
                Text = _player.Badge,
                Font = AppTheme.FontBody,
                ForeColor = Color.White,
                Location = new Point(540, 45),
                AutoSize = true,
                BackColor = Color.Transparent,
            };
            var lblWins = new Label
            {
                Text = $"🏆 {_player.Wins} перемог",
                Font = AppTheme.FontSmall,
                ForeColor = Color.FromArgb(219, 234, 254),
                Location = new Point(555, 70),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            _pnlHeader.Controls.AddRange(new Control[]
            {
                pnlAvatar, _lblPlayerName, _lblLevel, xpLabel, _pnlXPBar,
                _lblRating, _lblBadge, lblWins
            });
            this.Controls.Add(_pnlHeader);
        }

        // Сітка кнопок меню
        private void BuildMenuGrid()
        {
            var menuTitle = UIFactory.MakeLabel("Головне меню", 30, 128, AppTheme.FontH2);
            this.Controls.Add(menuTitle);

            // Масив кнопок: іконка, назва, дія
            var items = new (string icon, string label, Action action)[]
            {
                ("🎮", "Грати",        () => OpenGameSetup()),
                ("🏆", "Турніри",      () => OpenForm(new TournamentForm(_saveManager, _player))),
                ("👤", "Профіль",      () => OpenForm(new ProfileForm(_saveManager, _player))),
                ("🎖", "Досягнення",   () => OpenForm(new AchievementForm(_player))),
                ("📊", "Статистика",   () => OpenForm(new StatisticsForm(_saveManager, _player))),
                ("🏅", "Рейтинг",      () => OpenForm(new LeaderboardForm(_saveManager))),
                ("⚙️", "Налаштування", () => MessageBox.Show("Незабаром!", "Налаштування")),
                ("📖", "Правила",      () => OpenForm(new RulesForm())),
                ("🚪", "Вихід",        () => { _saveManager.SavePlayer(_player); Application.Exit(); }),
            };

            int col = 0, row = 0;
            int startX = 25, startY = 158;
            int btnW = 130, btnH = 90, gap = 10;

            foreach (var item in items)
            {
                var btn = UIFactory.MakeMenuButton(item.icon, item.label,
                    startX + col * (btnW + gap),
                    startY + row * (btnH + gap));
                var action = item.action; // захоплення для лямбди
                btn.Click += (s, e) => action();
                this.Controls.Add(btn);

                col++;
                if (col >= 5) { col = 0; row++; }
            }
        }

        // Блок щоденних завдань
        private void BuildDailyTasks()
        {
            int panelY = 380;
            var lblDaily = UIFactory.MakeLabel("📅 Щоденні завдання", 30, panelY, AppTheme.FontH2);
            this.Controls.Add(lblDaily);

            _player.ResetDailyIfNeeded();
            var tasks = DailyTaskList.GetTodayTasks(_player);

            int x = 30;
            for (int i = 0; i < Math.Min(tasks.Length, 4); i++)
            {
                var task = tasks[i];
                bool done = task.IsCompleted(_player);
                int progress = task.GetCurrentProgress(_player);

                var card = new Panel
                {
                    Location = new Point(x + i * 168, panelY + 34),
                    Size = new Size(158, 72),
                    BackColor = done ? Color.FromArgb(240, 253, 244) : AppTheme.Surface,
                };
                UIFactory.RoundCorners(card, 8);

                var lIcon = new Label
                {
                    Text = task.Icon,
                    Font = new Font("Segoe UI Emoji", 16f),
                    Location = new Point(6, 6),
                    Size = new Size(32, 32),
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                var lDesc = new Label
                {
                    Text = task.Description,
                    Font = AppTheme.FontSmall,
                    Location = new Point(40, 6),
                    Size = new Size(114, 28),
                    ForeColor = AppTheme.TextPrimary,
                    BackColor = Color.Transparent,
                };
                var lProg = new Label
                {
                    Text = done ? "✅ Виконано!" : $"{progress}/{task.RequiredCount}",
                    Font = AppTheme.FontSmall,
                    Location = new Point(40, 36),
                    Size = new Size(114, 16),
                    ForeColor = done ? AppTheme.Success : AppTheme.TextSecondary,
                    BackColor = Color.Transparent,
                };
                var lXP = new Label
                {
                    Text = $"+{task.XPReward} XP",
                    Font = AppTheme.FontSmall,
                    Location = new Point(40, 52),
                    Size = new Size(114, 16),
                    ForeColor = AppTheme.Gold,
                    BackColor = Color.Transparent,
                };

                card.Controls.AddRange(new Control[] { lIcon, lDesc, lProg, lXP });
                card.Paint += (s, e) =>
                {
                    using (var pen = new Pen(done ? AppTheme.Success : AppTheme.Border, 1f))
                        e.Graphics.DrawRoundedRectangle(pen, new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8);
                };
                this.Controls.Add(card);
            }
        }

        // Відкрити форму налаштувань гри
        private void OpenGameSetup()
        {
            var setup = new GameSetupForm(_saveManager, _player);
            setup.ShowDialog(this);
        }

        // Відкрити будь-яку дочірню форму
        private void OpenForm(Form form)
        {
            form.ShowDialog(this);
        }

        // При закритті — зберегти профіль
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _saveManager.SavePlayer(_player);
            base.OnFormClosing(e);
        }
    }
}
