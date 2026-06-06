using System;
using System.Drawing;
using System.Windows.Forms;
using WordMasterArena.Managers;
using WordMasterArena.Models;

namespace WordMasterArena.Forms
{
    // =====================================================
    // ФОРМА ВХОДУ / СТВОРЕННЯ ПРОФІЛЮ
    // =====================================================
    public class LoginForm : Form
    {
        private SaveManager _saveManager;

        // Контролі
        private Label _lblTitle, _lblSubtitle, _lblName, _lblStatus;
        private TextBox _txtName;
        private Button _btnLogin, _btnCreate, _btnDelete;
        private ListBox _lstProfiles;
        private Panel _pnlCard;

        public LoginForm(SaveManager saveManager)
        {
            _saveManager = saveManager;
            InitializeComponents();
            LoadProfiles();
        }

        private void InitializeComponents()
        {
            // Форма
            this.Text = "WordMaster Arena — Вхід";
            this.Size = new Size(480, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = AppTheme.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = AppTheme.FontBody;

            // Заголовок
            _lblTitle = UIFactory.MakeLabel("🎮 WordMaster Arena", 30, 30, AppTheme.FontTitle, AppTheme.Accent);
            _lblSubtitle = UIFactory.MakeLabel("Гра у слова — сучасна арена знань", 30, 75, AppTheme.FontBody, AppTheme.TextSecondary);

            // Картка входу
            _pnlCard = UIFactory.MakeCard(30, 110, 400, 380);
            _pnlCard.Paint += PaintCard;

            // Заголовок картки
            var lblCardTitle = UIFactory.MakeLabel("Оберіть або створіть профіль", 20, 20, AppTheme.FontH2);
            _pnlCard.Controls.Add(lblCardTitle);

            // Поле імені
            _lblName = UIFactory.MakeLabel("Ваше ім'я:", 20, 60, AppTheme.FontBodyBold);
            _txtName = UIFactory.MakeTextBox(20, 82, 360, 38);
            _txtName.PlaceholderText = "Введіть ім'я гравця...";
            _txtName.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) _btnCreate_Click(null, null);
            };

            // Список існуючих профілів
            var lblProfiles = UIFactory.MakeLabel("Існуючі профілі:", 20, 132, AppTheme.FontBodyBold);
            _lstProfiles = new ListBox
            {
                Location = new Point(20, 154),
                Size = new Size(360, 110),
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
            };
            _lstProfiles.SelectedIndexChanged += _lstProfiles_SelectedIndexChanged;
            _lstProfiles.DoubleClick += (s, e) => _btnLogin_Click(null, null);

            // Кнопки
            _btnLogin  = UIFactory.MakePrimaryButton("▶ Увійти", 20, 278, 170, 42);
            _btnCreate = UIFactory.MakeSecondaryButton("✚ Новий профіль", 200, 278, 180, 42);
            _btnDelete = UIFactory.MakeDangerButton("🗑 Видалити", 20, 330, 170, 36);

            _btnLogin.Click  += _btnLogin_Click;
            _btnCreate.Click += _btnCreate_Click;
            _btnDelete.Click += _btnDelete_Click;

            // Статусне повідомлення
            _lblStatus = UIFactory.MakeLabel("", 20, 374, AppTheme.FontSmall, AppTheme.TextSecondary);

            _pnlCard.Controls.AddRange(new Control[]
            {
                lblCardTitle, _lblName, _txtName,
                lblProfiles, _lstProfiles,
                _btnLogin, _btnCreate, _btnDelete, _lblStatus
            });

            this.Controls.AddRange(new Control[] { _lblTitle, _lblSubtitle, _pnlCard });
        }

        // Намалювати тінь картки
        private void PaintCard(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var rect = new Rectangle(2, 2, _pnlCard.Width - 4, _pnlCard.Height - 4);
            using (var pen = new Pen(AppTheme.Border, 1.5f))
                g.DrawRoundedRectangle(pen, rect, 12);
        }

        // Завантажити список профілів
        private void LoadProfiles()
        {
            _lstProfiles.Items.Clear();
            var profiles = _saveManager.GetAllProfiles();
            foreach (var p in profiles)
                _lstProfiles.Items.Add(p);

            _btnLogin.Enabled  = _lstProfiles.Items.Count > 0;
            _btnDelete.Enabled = false;
        }

        // Вибрати профіль зі списку
        private void _lstProfiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_lstProfiles.SelectedItem != null)
            {
                _txtName.Text = _lstProfiles.SelectedItem.ToString();
                _btnDelete.Enabled = true;
                _btnLogin.Enabled  = true;
            }
        }

        // Увійти з існуючим профілем
        private void _btnLogin_Click(object sender, EventArgs e)
        {
            string name = _lstProfiles.SelectedItem?.ToString() ?? _txtName.Text.Trim();
            if (string.IsNullOrEmpty(name)) { ShowStatus("⚠️ Виберіть або введіть ім'я!", AppTheme.Danger); return; }

            var player = _saveManager.LoadPlayer(name);
            if (player == null) { ShowStatus("❌ Профіль не знайдено. Створіть новий.", AppTheme.Danger); return; }

            player.ResetDailyIfNeeded();
            OpenMainMenu(player);
        }

        // Створити новий профіль
        private void _btnCreate_Click(object sender, EventArgs e)
        {
            string name = _txtName.Text.Trim();
            if (string.IsNullOrEmpty(name)) { ShowStatus("⚠️ Введіть ім'я!", AppTheme.Danger); return; }
            if (name.Length < 2) { ShowStatus("⚠️ Ім'я занадто коротке!", AppTheme.Danger); return; }
            if (name.Length > 20) { ShowStatus("⚠️ Ім'я занадто довге (макс 20)!", AppTheme.Danger); return; }

            if (_saveManager.ProfileExists(name))
            {
                ShowStatus("⚠️ Профіль вже існує. Увійдіть!", AppTheme.Gold);
                return;
            }

            var player = new Player(name);
            _saveManager.SavePlayer(player);
            LoadProfiles();
            ShowStatus($"✅ Профіль «{name}» створено!", AppTheme.Success);
        }

        // Видалити профіль
        private void _btnDelete_Click(object sender, EventArgs e)
        {
            string name = _lstProfiles.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(name)) return;

            var result = MessageBox.Show($"Видалити профіль «{name}»?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                _saveManager.DeleteProfile(name);
                LoadProfiles();
                _txtName.Clear();
                ShowStatus($"Профіль «{name}» видалено.", AppTheme.TextSecondary);
            }
        }

        private void ShowStatus(string msg, Color color)
        {
            _lblStatus.Text = msg;
            _lblStatus.ForeColor = color;
        }

        private void OpenMainMenu(Player player)
        {
            var menu = new MainMenuForm(_saveManager, player);
            menu.Show();
            this.Hide();
            menu.FormClosed += (s, e) => this.Show();
        }
    }
}
