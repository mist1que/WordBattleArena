using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WordMasterArena
{
    // =====================================================
    // ДИЗАЙН-КОНСТАНТИ - кольори, шрифти, розміри
    // =====================================================
    public static class AppTheme
    {
        // Кольори
        public static Color Background    = Color.FromArgb(255, 255, 255);  // #FFFFFF
        public static Color Surface       = Color.FromArgb(243, 244, 246);  // #F3F4F6
        public static Color Accent        = Color.FromArgb(59, 130, 246);   // #3B82F6
        public static Color AccentHover   = Color.FromArgb(37, 99, 235);    // #2563EB
        public static Color Success       = Color.FromArgb(34, 197, 94);    // #22C55E
        public static Color Danger        = Color.FromArgb(239, 68, 68);    // #EF4444
        public static Color TextPrimary   = Color.FromArgb(31, 41, 55);     // #1F2937
        public static Color TextSecondary = Color.FromArgb(107, 114, 128);  // #6B7280
        public static Color Border        = Color.FromArgb(229, 231, 235);  // #E5E7EB
        public static Color Gold          = Color.FromArgb(245, 158, 11);   // #F59E0B
        public static Color CardBg        = Color.FromArgb(249, 250, 251);  // #F9FAFB

        // Шрифти
        public static Font FontTitle    = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static Font FontH2       = new Font("Segoe UI", 14f, FontStyle.Bold);
        public static Font FontBody     = new Font("Segoe UI", 10f);
        public static Font FontBodyBold = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static Font FontSmall    = new Font("Segoe UI", 8.5f);
        public static Font FontMono     = new Font("Consolas", 11f);
        public static Font FontBig      = new Font("Segoe UI", 18f, FontStyle.Bold);
    }

    // =====================================================
    // ФАБРИКА UI-ЕЛЕМЕНТІВ - швидке створення красивих компонентів
    // =====================================================
    public static class UIFactory
    {
        // --- Кнопки ---

        // Основна кнопка (синя)
        public static Button MakePrimaryButton(string text, int x, int y, int w = 160, int h = 42)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Accent,
                ForeColor = Color.White,
                Font = AppTheme.FontBodyBold,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            btn.FlatAppearance.BorderSize = 0;
            RoundCorners(btn, 8);

            // Hover-ефект
            btn.MouseEnter += (s, e) => btn.BackColor = AppTheme.AccentHover;
            btn.MouseLeave += (s, e) => btn.BackColor = AppTheme.Accent;

            return btn;
        }

        // Вторинна кнопка (сіра)
        public static Button MakeSecondaryButton(string text, int x, int y, int w = 160, int h = 42)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.FontBody,
                Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = AppTheme.Border;
            RoundCorners(btn, 8);

            btn.MouseEnter += (s, e) => btn.BackColor = AppTheme.Border;
            btn.MouseLeave += (s, e) => btn.BackColor = AppTheme.Surface;

            return btn;
        }

        // Небезпечна кнопка (червона)
        public static Button MakeDangerButton(string text, int x, int y, int w = 160, int h = 42)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Danger,
                ForeColor = Color.White,
                Font = AppTheme.FontBodyBold,
                Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            RoundCorners(btn, 8);
            return btn;
        }

        // Кнопка-іконка меню (велика, з emoji)
        public static Button MakeMenuButton(string icon, string label, int x, int y)
        {
            var btn = new Button
            {
                Text = icon + "\n" + label,
                Location = new Point(x, y),
                Size = new Size(130, 90),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.FontBody,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = AppTheme.Border;
            RoundCorners(btn, 12);

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(239, 246, 255);
                btn.FlatAppearance.BorderColor = AppTheme.Accent;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = AppTheme.Surface;
                btn.FlatAppearance.BorderColor = AppTheme.Border;
            };

            return btn;
        }

        // --- Мітки ---

        public static Label MakeLabel(string text, int x, int y, Font font = null, Color? color = null)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = font ?? AppTheme.FontBody,
                ForeColor = color ?? AppTheme.TextPrimary,
                BackColor = Color.Transparent,
            };
        }

        // --- Поля введення ---

        public static TextBox MakeTextBox(int x, int y, int w = 280, int h = 40)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = AppTheme.TextPrimary,
            };
            return tb;
        }

        // --- Панелі ---

        // Карточка (панель з тінню і закругленням)
        public static Panel MakeCard(int x, int y, int w, int h, Color? bg = null)
        {
            var panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = bg ?? Color.White,
            };
            return panel;
        }

        // Горизонтальний роздільник
        public static Label MakeDivider(int x, int y, int w)
        {
            return new Label
            {
                Location = new Point(x, y),
                Size = new Size(w, 1),
                BackColor = AppTheme.Border,
            };
        }

        // Значок досягнення (картка)
        public static Panel MakeAchievementCard(string icon, string name, string desc, bool unlocked, int x, int y)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(220, 80),
                BackColor = unlocked ? Color.FromArgb(240, 253, 244) : AppTheme.Surface,
                Padding = new Padding(10),
            };

            var iconLbl = new Label
            {
                Text = unlocked ? icon : "🔒",
                Font = new Font("Segoe UI Emoji", 18f),
                Location = new Point(10, 10),
                Size = new Size(44, 44),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            var nameLbl = new Label
            {
                Text = name,
                Font = AppTheme.FontBodyBold,
                Location = new Point(60, 12),
                Size = new Size(150, 20),
                ForeColor = unlocked ? AppTheme.TextPrimary : AppTheme.TextSecondary,
                BackColor = Color.Transparent,
            };

            var descLbl = new Label
            {
                Text = desc,
                Font = AppTheme.FontSmall,
                Location = new Point(60, 34),
                Size = new Size(150, 32),
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
            };

            card.Controls.AddRange(new Control[] { iconLbl, nameLbl, descLbl });

            // Рамка
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var pen = new Pen(unlocked ? AppTheme.Success : AppTheme.Border, 1.5f))
                {
                    var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                    g.DrawRoundedRectangle(pen, rect, 10);
                }
            };

            return card;
        }

        // =====================================================
        // ДОПОМІЖНІ МЕТОДИ МАЛЮВАННЯ
        // =====================================================

        // Закруглені кути для будь-якого контролу
        public static void RoundCorners(Control ctrl, int radius)
        {
            var path = new GraphicsPath();
            var rect = new Rectangle(0, 0, ctrl.Width, ctrl.Height);
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            ctrl.Region = new Region(path);
        }

        // Намалювати прогрес-бар вручну
        public static void DrawProgressBar(Graphics g, Rectangle rect, double progress,
            Color barColor, Color bgColor, int radius = 6)
        {
            progress = Math.Max(0, Math.Min(1, progress));

            // Фон
            using (var brush = new SolidBrush(bgColor))
                g.FillRoundedRectangle(brush, rect, radius);

            // Заповнення
            if (progress > 0)
            {
                var filled = new Rectangle(rect.X, rect.Y,
                    (int)(rect.Width * progress), rect.Height);
                using (var brush = new SolidBrush(barColor))
                    g.FillRoundedRectangle(brush, filled, radius);
            }
        }
    }

    // =====================================================
    // РОЗШИРЕННЯ ДЛЯ Graphics - малювання закруглених форм
    // =====================================================
    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle rect, int radius)
        {
            using (var path = GetRoundedPath(rect, radius))
                g.FillPath(brush, path);
        }

        public static void DrawRoundedRectangle(this Graphics g, Pen pen, Rectangle rect, int radius)
        {
            using (var path = GetRoundedPath(rect, radius))
                g.DrawPath(pen, path);
        }

        private static GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
