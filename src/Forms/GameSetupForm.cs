using System;
using System.Drawing;
using System.Windows.Forms;
using WordMasterArena.Managers;
using WordMasterArena.Models;

namespace WordMasterArena.Forms
{
    // =====================================================
    // ФОРМА НАЛАШТУВАННЯ ГРИ
    // =====================================================
    public class GameSetupForm : Form
    {
        private SaveManager _saveManager;
        private Player _player;

        private ComboBox _cmbMode, _cmbCategory, _cmbDifficulty, _cmbTime;
        private Label _lblModeDesc;
        private Button _btnStart, _btnBack;

        public GameSetupForm(SaveManager saveManager, Player player)
        {
            _saveManager = saveManager;
            _player = player;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Налаштування гри";
            this.Size = new Size(460, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int lx = 30, cx = 180, w = 220;
            int y = 30;

            // Заголовок
            var lblTitle = UIFactory.MakeLabel("⚙️ Налаштування гри", lx, y, AppTheme.FontTitle, AppTheme.Accent);
            this.Controls.Add(lblTitle);
            y += 60;

            // Режим
            this.Controls.Add(UIFactory.MakeLabel("Режим гри:", lx, y + 6, AppTheme.FontBodyBold));
            _cmbMode = new ComboBox { Location = new Point(cx, y), Size = new Size(w, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody };
            _cmbMode.Items.AddRange(new[] { "Класичний", "На час", "Виживання", "Турнір", "Тренування" });
            _cmbMode.SelectedIndex = 0;
            _cmbMode.SelectedIndexChanged += _cmbMode_Changed;
            this.Controls.Add(_cmbMode);
            y += 42;

            // Опис режиму
            _lblModeDesc = UIFactory.MakeLabel(GetModeDescription("Класичний"), lx, y, AppTheme.FontSmall, AppTheme.TextSecondary);
            _lblModeDesc.Size = new Size(390, 36);
            _lblModeDesc.AutoSize = false;
            this.Controls.Add(_lblModeDesc);
            y += 46;

            // Категорія
            this.Controls.Add(UIFactory.MakeLabel("Категорія:", lx, y + 6, AppTheme.FontBodyBold));
            _cmbCategory = new ComboBox { Location = new Point(cx, y), Size = new Size(w, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody };
            foreach (var cat in WordManager.Categories.Keys)
                _cmbCategory.Items.Add(cat);
            _cmbCategory.SelectedIndex = 0;
            this.Controls.Add(_cmbCategory);
            y += 42;

            // Складність
            this.Controls.Add(UIFactory.MakeLabel("Складність:", lx, y + 6, AppTheme.FontBodyBold));
            _cmbDifficulty = new ComboBox { Location = new Point(cx, y), Size = new Size(w, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody };
            _cmbDifficulty.Items.AddRange(new[] { "Легкий", "Середній", "Складний", "Експерт" });
            _cmbDifficulty.SelectedIndex = 1;
            this.Controls.Add(_cmbDifficulty);
            y += 42;

            // Час (тільки для режиму «На час»)
            var lblTime = UIFactory.MakeLabel("Час (сек):", lx, y + 6, AppTheme.FontBodyBold);
            this.Controls.Add(lblTime);
            _cmbTime = new ComboBox { Location = new Point(cx, y), Size = new Size(w, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody };
            _cmbTime.Items.AddRange(new[] { "60 секунд", "120 секунд", "180 секунд" });
            _cmbTime.SelectedIndex = 0;
            _cmbTime.Enabled = false;
            this.Controls.Add(_cmbTime);
            y += 42;

            // Роздільник
            this.Controls.Add(UIFactory.MakeDivider(lx, y, 390));
            y += 18;

            // Статистика гравця
            var statPanel = UIFactory.MakeCard(lx, y, 390, 76, AppTheme.Surface);
            statPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawRoundedRectangle(pen, new Rectangle(0, 0, statPanel.Width - 1, statPanel.Height - 1), 8);
            };

            AddStatLabel(statPanel, "🎮 Ігор:", _player.TotalGames.ToString(), 14, 12, 100);
            AddStatLabel(statPanel, "🏆 Перемог:", _player.Wins.ToString(), 120, 12, 100);
            AddStatLabel(statPanel, "📈 Рейтинг:", _player.Rating.ToString(), 230, 12, 140);
            AddStatLabel(statPanel, "⭐ Рівень:", _player.Level.ToString() + " — " + _player.Title, 14, 46, 360);
            this.Controls.Add(statPanel);
            y += 94;

            // Кнопки
            _btnStart = UIFactory.MakePrimaryButton("▶ Розпочати гру", lx, y, 200, 44);
            _btnBack  = UIFactory.MakeSecondaryButton("← Назад", 244, y, 176, 44);
            _btnStart.Click += _btnStart_Click;
            _btnBack.Click  += (s, e) => this.Close();
            this.Controls.AddRange(new Control[] { _btnStart, _btnBack });
        }

        private void AddStatLabel(Panel panel, string key, string value, int x, int y, int w)
        {
            var lKey = new Label { Text = key, Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary, Location = new Point(x, y), AutoSize = true, BackColor = Color.Transparent };
            var lVal = new Label { Text = value, Font = AppTheme.FontBodyBold, ForeColor = AppTheme.TextPrimary, Location = new Point(x, y + 16), Size = new Size(w, 20), BackColor = Color.Transparent };
            panel.Controls.AddRange(new Control[] { lKey, lVal });
        }

        private void _cmbMode_Changed(object sender, EventArgs e)
        {
            string mode = _cmbMode.SelectedItem?.ToString();
            _lblModeDesc.Text = GetModeDescription(mode);
            _cmbTime.Enabled = (mode == "На час");
        }

        private string GetModeDescription(string mode)
        {
            switch (mode)
            {
                case "Класичний":   return "Гра до 20 раундів. Більше очок — перемога!";
                case "На час":      return "Введіть максимум слів за вибраний час.";
                case "Виживання":   return "Час скорочується кожен раунд. Довше — краще!";
                case "Турнір":      return "Серія з 5 раундів. 3 бали за перемогу, 1 за нічию.";
                case "Тренування":  return "Без штрафів та очок. Ідеально для практики.";
                default:            return "";
            }
        }

        private void _btnStart_Click(object sender, EventArgs e)
        {
            string mode       = _cmbMode.SelectedItem?.ToString() ?? "Класичний";
            string category   = _cmbCategory.SelectedItem?.ToString() ?? "Тварини";
            string difficulty = _cmbDifficulty.SelectedItem?.ToString() ?? "Середній";
            int timeSeconds   = 60;

            if (_cmbTime.SelectedItem != null)
                int.TryParse(_cmbTime.SelectedItem.ToString().Split(' ')[0], out timeSeconds);

            if (mode == "Турнір")
            {
                var tForm = new TournamentForm(_saveManager, _player);
                tForm.ShowDialog(this.Owner);
                this.Close();
                return;
            }

            var gameForm = new GameForm(_saveManager, _player, mode, category, difficulty, timeSeconds);
            gameForm.ShowDialog(this.Owner);
            this.Close();
        }
    }
}
