using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WordMasterArena.Engine;
using WordMasterArena.Managers;
using WordMasterArena.Models;

namespace WordMasterArena.Forms
{
    // =====================================================
    // ІГРОВА ФОРМА — головний екран гри
    // =====================================================
    public class GameForm : Form
    {
        private SaveManager _saveManager;
        private Player _player;
        private GameEngine _engine;
        private AchievementManager _achManager;

        // Параметри гри
        private string _mode, _category, _difficulty;
        private int _timeSeconds;

        // Контролі
        private Panel _pnlHeader, _pnlStatus;
        private Label _lblPlayerScore, _lblComputerScore, _lblTimer, _lblRequired;
        private Label _lblStreak, _lblMessage, _lblCategory;
        private ListBox _lstWords;
        private TextBox _txtWord;
        private Button _btnSubmit, _btnGiveUp;
        private System.Windows.Forms.Timer _uiTimer;

        public GameForm(SaveManager saveManager, Player player,
            string mode, string category, string difficulty, int timeSeconds)
        {
            _saveManager  = saveManager;
            _player       = player;
            _mode         = mode;
            _category     = category;
            _difficulty   = difficulty;
            _timeSeconds  = timeSeconds;

            string dataPath = Application.StartupPath;
            var wordManager = new WordManager(dataPath);
            _engine = new GameEngine(wordManager);
            _achManager = new AchievementManager(_saveManager);

            InitializeComponents();
            SubscribeToEngine();
            StartNewGame();
        }

        private void InitializeComponents()
        {
            this.Text = $"WordMaster Arena — {_mode} · {_category} · {_difficulty}";
            this.Size = new Size(820, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            BuildHeader();
            BuildWordList();
            BuildInputArea();
            BuildStatusBar();

            // UI-таймер для оновлення (не плутати з ігровим)
            _uiTimer = new System.Windows.Forms.Timer { Interval = 500 };
            _uiTimer.Tick += (s, e) => UpdateUI();
            _uiTimer.Start();
        }

        // ---- ВЕРХНЯ ПАНЕЛЬ ----
        private void BuildHeader()
        {
            _pnlHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(820, 80),
                BackColor = AppTheme.Accent,
            };

            // Рахунок гравця
            AddHeaderLabel("👤 Гравець", 20, 10, Color.White, AppTheme.FontSmall);
            _lblPlayerScore = AddHeaderLabel("0", 20, 28, Color.White, new Font("Segoe UI", 26f, FontStyle.Bold));

            // Категорія
            _lblCategory = AddHeaderLabel($"📂 {_category}", 320, 14, Color.FromArgb(219, 234, 254), AppTheme.FontBody);
            AddHeaderLabel($"Рівень: {_difficulty}", 320, 36, Color.FromArgb(219, 234, 254), AppTheme.FontSmall);
            AddHeaderLabel($"Режим: {_mode}", 320, 54, Color.FromArgb(219, 234, 254), AppTheme.FontSmall);

            // Таймер
            _lblTimer = AddHeaderLabel("⏱ --:--", 660, 20, AppTheme.Gold, new Font("Segoe UI", 18f, FontStyle.Bold));
            _lblTimer.Visible = (_mode == "На час" || _mode == "Виживання");

            // Рахунок комп'ютера
            AddHeaderLabel("🤖 Комп'ютер", 700, 10, Color.White, AppTheme.FontSmall);
            _lblComputerScore = AddHeaderLabel("0", 700, 28, Color.White, new Font("Segoe UI", 26f, FontStyle.Bold));

            this.Controls.Add(_pnlHeader);
        }

        private Label AddHeaderLabel(string text, int x, int y, Color color, Font font)
        {
            var lbl = new Label
            {
                Text = text, Font = font, ForeColor = color,
                Location = new Point(x, y), AutoSize = true,
                BackColor = Color.Transparent,
            };
            _pnlHeader.Controls.Add(lbl);
            return lbl;
        }

        // ---- СПИСОК СЛІВ ----
        private void BuildWordList()
        {
            var lblHistory = UIFactory.MakeLabel("Слова у грі", 14, 92, AppTheme.FontBodyBold);
            this.Controls.Add(lblHistory);

            _lstWords = new ListBox
            {
                Location = new Point(14, 114),
                Size = new Size(200, 420),
                Font = AppTheme.FontMono,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                ItemHeight = 22,
            };
            _lstWords.DrawMode = DrawMode.OwnerDrawFixed;
            _lstWords.DrawItem += DrawWordListItem;
            this.Controls.Add(_lstWords);
        }

        // Малюємо кожен елемент списку (гравець = синій, комп = сірий)
        private void DrawWordListItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _engine.WordHistory.Count) return;
            var entry = _engine.WordHistory[_engine.WordHistory.Count - 1 - e.Index];

            e.DrawBackground();
            Color textColor = entry.IsPlayer ? AppTheme.Accent : AppTheme.TextSecondary;
            string prefix = entry.IsPlayer ? "► " : "◄ ";
            string display = $"{prefix}{entry.Word}  +{entry.Score}";

            using (var brush = new SolidBrush(textColor))
                e.Graphics.DrawString(display, AppTheme.FontSmall, brush, e.Bounds);
        }

        // ---- ПАНЕЛЬ ВВЕДЕННЯ ----
        private void BuildInputArea()
        {
            var pnl = UIFactory.MakeCard(226, 88, 578, 200, Color.White);
            pnl.Paint += (s, e) =>
            {
                using (var pen = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawRoundedRectangle(pen, new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 10);
            };

            // Обов'язкова літера
            _lblRequired = new Label
            {
                Text = "Починайте з будь-якої літери",
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(16, 12),
                Size = new Size(540, 24),
                BackColor = Color.Transparent,
            };

            // Серія
            _lblStreak = new Label
            {
                Text = "Серія: 0  ×1",
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.Gold,
                Location = new Point(16, 38),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            // Поле введення
            _txtWord = new TextBox
            {
                Location = new Point(16, 68),
                Size = new Size(430, 38),
                Font = new Font("Segoe UI", 14f),
                BorderStyle = BorderStyle.FixedSingle,
            };
            _txtWord.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) SubmitWord();
            };

            _btnSubmit = UIFactory.MakePrimaryButton("Підтвердити ↵", 458, 68, 100, 38);
            _btnSubmit.Click += (s, e) => SubmitWord();

            // Повідомлення
            _lblMessage = new Label
            {
                Text = "",
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.Success,
                Location = new Point(16, 118),
                Size = new Size(540, 26),
                BackColor = Color.Transparent,
            };

            // Кнопка здатись
            _btnGiveUp = UIFactory.MakeDangerButton("🏳 Здатись", 16, 152, 130, 36);
            _btnGiveUp.Click += (s, e) => GiveUp();

            var lblHint = new Label
            {
                Text = "Введіть слово з обраної категорії. Воно має починатись на останню літеру попереднього.",
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(158, 158),
                Size = new Size(400, 30),
                BackColor = Color.Transparent,
            };

            pnl.Controls.AddRange(new Control[] { _lblRequired, _lblStreak, _txtWord, _btnSubmit, _lblMessage, _btnGiveUp, lblHint });
            this.Controls.Add(pnl);

            // Нижній блок — список ходів
            var pnlMoves = UIFactory.MakeCard(226, 300, 578, 234, Color.White);
            pnlMoves.Paint += (s, e) =>
            {
                using (var pen = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawRoundedRectangle(pen, new Rectangle(0, 0, pnlMoves.Width - 1, pnlMoves.Height - 1), 10);
            };

            var lblMovesTitle = UIFactory.MakeLabel("Хід гри", 14, 12, AppTheme.FontBodyBold);
            var lstMoves = new ListBox
            {
                Location = new Point(14, 38),
                Size = new Size(548, 182),
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Name = "lstMoves",
            };
            pnlMoves.Controls.AddRange(new Control[] { lblMovesTitle, lstMoves });
            this.Controls.Add(pnlMoves);
        }

        // ---- СТАТУСНА СМУГА ----
        private void BuildStatusBar()
        {
            _pnlStatus = new Panel
            {
                Location = new Point(0, 544),
                Size = new Size(820, 36),
                BackColor = AppTheme.Surface,
            };
            var lblStatus = UIFactory.MakeLabel($"Гравець: {_player.Name}  |  Рівень: {_player.Level}  |  Рейтинг: {_player.Rating}", 14, 10, AppTheme.FontSmall, AppTheme.TextSecondary);
            _pnlStatus.Controls.Add(lblStatus);
            this.Controls.Add(_pnlStatus);
        }

        // ---- ПІДКЛЮЧЕННЯ ДО ПОДІЙ РУШІЯ ----
        private void SubscribeToEngine()
        {
            _engine.OnWordPlayed += (word, isPlayer) =>
            {
                if (this.InvokeRequired)
                    this.Invoke(new Action(() => OnWordPlayed(word, isPlayer)));
                else
                    OnWordPlayed(word, isPlayer);
            };

            _engine.OnGameMessage += msg =>
            {
                if (this.InvokeRequired)
                    this.Invoke(new Action(() => ShowMessage(msg)));
                else
                    ShowMessage(msg);
            };

            _engine.OnGameOver += result =>
            {
                if (this.InvokeRequired)
                    this.Invoke(new Action(() => HandleGameOver(result)));
                else
                    HandleGameOver(result);
            };

            _engine.OnTimerTick += secs =>
            {
                if (this.InvokeRequired)
                    this.Invoke(new Action(() => UpdateTimerLabel(secs)));
                else
                    UpdateTimerLabel(secs);
            };
        }

        // ---- ЗАПУСК ГРИ ----
        private void StartNewGame()
        {
            _engine.StartGame(_category, _difficulty, _mode, _timeSeconds);
            _txtWord.Focus();
        }

        // ---- ВВЕДЕННЯ СЛОВА ----
        private void SubmitWord()
        {
            string word = _txtWord.Text.Trim();
            if (string.IsNullOrEmpty(word)) return;

            _txtWord.Clear();
            bool ok = _engine.ProcessPlayerWord(word);

            if (ok)
            {
                _lblMessage.ForeColor = AppTheme.Success;
            }
            else
            {
                _lblMessage.ForeColor = AppTheme.Danger;
            }

            UpdateUI();
            _txtWord.Focus();
        }

        // ---- ЗДАТИСЬ ----
        private void GiveUp()
        {
            var res = MessageBox.Show("Ви дійсно хочете здатись?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
                _engine.EndGame();
        }

        // ---- ОНОВЛЕННЯ UI ----
        private void UpdateUI()
        {
            _lblPlayerScore.Text   = _engine.PlayerScore.ToString();
            _lblComputerScore.Text = _engine.ComputerScore.ToString();
            _lblStreak.Text        = $"Серія: {_engine.StreakCount}  ×{_engine.StreakMultiplier}";

            // Обов'язкова літера
            if (_engine.RequiredStartLetter != '\0')
                _lblRequired.Text = $"Слово має починатись на літеру: «{char.ToUpper(_engine.RequiredStartLetter)}»";
            else
                _lblRequired.Text = "Починайте з будь-якої літери";

            // Оновлення списку слів
            _lstWords.Items.Clear();
            for (int i = _engine.WordHistory.Count - 1; i >= 0; i--)
                _lstWords.Items.Add(_engine.WordHistory[i].Word);
        }

        private void OnWordPlayed(string word, bool isPlayer)
        {
            var lstMoves = this.Controls.Find("lstMoves", true);
            if (lstMoves.Length > 0 && lstMoves[0] is ListBox lb)
            {
                string prefix = isPlayer ? "👤 Ви:" : "🤖 ПК:";
                lb.Items.Insert(0, $"{prefix} {word}");
                if (lb.Items.Count > 30) lb.Items.RemoveAt(lb.Items.Count - 1);
            }
        }

        private void ShowMessage(string msg)
        {
            _lblMessage.Text = msg;
        }

        private void UpdateTimerLabel(int secs)
        {
            _lblTimer.Text = $"⏱ {secs / 60:00}:{secs % 60:00}";
            if (secs <= 10) _lblTimer.ForeColor = AppTheme.Danger;
        }

        // ---- КІНЕЦЬ ГРИ ----
        private void HandleGameOver(GameResult result)
        {
            _uiTimer.Stop();
            _txtWord.Enabled   = false;
            _btnSubmit.Enabled = false;

            // Оновлюємо статистику гравця
            _player.TotalGames++;
            _player.DailyGamesPlayed++;
            _player.TotalWordsUsed += result.WordsUsed;
            _player.DailyWordsUsed += result.WordsUsed;
            _player.TotalScore     += result.PlayerScore;
            _player.DailyScore     += result.PlayerScore;

            if (result.Outcome == "Win")
            {
                _player.Wins++;
                _player.Rating += 25;
            }
            else if (result.Outcome == "Loss")
            {
                _player.Losses++;
                _player.Rating = Math.Max(800, _player.Rating - 15);
            }
            else
            {
                _player.Draws++;
                _player.Rating += 5;
            }

            if (result.LongestWord?.Length > _player.LongestWord?.Length)
                _player.LongestWord = result.LongestWord;

            bool leveledUp = _player.AddXP(result.XPEarned);

            // Перевіряємо досягнення
            var newAch = _achManager.CheckAchievements(_player, result);

            // Зберігаємо
            _saveManager.SavePlayer(_player);
            _saveManager.SaveGameResult(_player, result);
            _saveManager.UpdateLeaderboard(_player);

            // Показуємо результат
            var resultForm = new GameResultForm(result, _player, newAch, leveledUp);
            resultForm.ShowDialog(this);
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _uiTimer?.Stop();
            if (_engine.IsGameRunning)
                _engine.EndGame();
            base.OnFormClosing(e);
        }
    }
}
