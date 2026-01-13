using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ПО_Музсервис
{
    public partial class Form1 : Form
    {
        private object guna2TextBox2;
        private Guna2TextBox emailTextbox;
        private Guna2TextBox passwordTextbox;

        public Form1()
        {

            //НИКОГДА НЕ ДЕЛАТЬ ДОСТУП ТОЛЬКО ДЛЯ ЧТЕНИЯ!!
            //УБЕДИТЕЛЬНАЯ ПРОСЬБА НЕ ТРОГАТЬ СТИЛИЗАЦИЮ, ПО ПРИЧИНЕ ОФИЦИАЛЬНОГО ОДОБРЕНИЯ СО СТОРОНЫ КОМПАНИИ!!
            //ЕСЛИ ПРОИСХОДЯТ КАКИЕ-ТО РЕДАКТИРОВАНИЯ ПРОСЬБА СОХРАНЯТЬ КОПИЮ ОРИГИНАЛА!!

            InitializeComponent();
            // стилизация
            this.BackColor = Color.FromArgb(38, 50, 56);     // темно-серый цвет фона
            this.Size = new Size(400, 600);                  // ширина и высота окна
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = string.Empty;

            // вверх панели с логотипом
            var topPanel = new Panel
            {
                BackColor = Color.FromArgb(66, 75, 82),       // цвет верхней панели
                Dock = DockStyle.Top,                         // размещение
                Height = 150                                  // высота панели
            };
            this.Controls.Add(topPanel);

            // лого 
            var logoPicture = new PictureBox
            {
                ImageLocation = @"C:\Users\Требушний Алексей\OneDrive\Desktop\Музсервис ПО\logo2.png",  // путь для лого
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 100,                                 // ширина лого
                Height = 100,                                // высота лого
                Location = new Point((this.Width / 2) - 55, 25)
            };
            topPanel.Controls.Add(logoPicture);


            var titleLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Авторизация",
                Location = new Point(this.Width / 2 - 90, 170)
            };
            this.Controls.Add(titleLabel);

            // почта
            emailTextbox = new Guna2TextBox
            {
                PlaceholderText = "E-mail",
                FillColor = Color.FromArgb(48, 57, 66),
                BorderRadius = 10,
                ForeColor = Color.LightGray,
                Parent = this,
                Size = new Size(300, 40),
                Location = new Point(40, 220),
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.CustomSource
            };
            var emailAutoComplete = new AutoCompleteStringCollection();
            emailAutoComplete.AddRange(new string[] { "example1@example.com", "example2@example.com", "example3@example.com" });
            emailTextbox.AutoCompleteCustomSource = emailAutoComplete;
            this.Controls.Add(emailTextbox);

            // пароль
            passwordTextbox = new Guna2TextBox
            {
                PlaceholderText = "Пароль",
                FillColor = Color.FromArgb(48, 57, 66),
                BorderRadius = 10,
                ForeColor = Color.LightGray,
                Parent = this,
                Size = new Size(300, 40),
                Location = new Point(40, 280),
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.CustomSource
            };
            var passwordAutoComplete = new AutoCompleteStringCollection();
            passwordAutoComplete.AddRange(new string[] { "password1", "password2", "password3" });
            passwordTextbox.AutoCompleteCustomSource = passwordAutoComplete;
            this.Controls.Add(passwordTextbox);
            this.guna2TextBox2 = passwordTextbox;

            // "не робот"
            var notRobotCheckbox = new Guna2CheckBox
            {
                Text = "Я не робот",
                ForeColor = Color.White,
                Parent = this,
                Size = new Size(300, 40),
                Location = new Point(40, 340)
            };

            // внешний вид флажка
            notRobotCheckbox.CheckedState.FillColor = Color.FromArgb(38, 166, 154);       // цвет флажка
            notRobotCheckbox.CheckedState.BorderThickness = 2;                          // толщина границы при отметке
            notRobotCheckbox.CheckedState.BorderColor = Color.FromArgb(38, 166, 154);    // цвет границы при отметке

            notRobotCheckbox.UncheckedState.BorderThickness = 2;                         // толщина границы
            notRobotCheckbox.UncheckedState.BorderColor = Color.Silver;                  // цвет границы

            this.Controls.Add(notRobotCheckbox);

            // кнопка
            var loginButton = new Guna2Button
            {
                Text = "Войти",
                FillColor = Color.FromArgb(38, 166, 154),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(300, 40),
                BorderRadius = 10,
                Location = new Point(40, 450)
            };
            loginButton.Click += LoginButton_Click;
            this.Controls.Add(loginButton);

        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            // Проверка на заполненность полей
            if (string.IsNullOrEmpty(emailTextbox.Text) || string.IsNullOrEmpty(passwordTextbox.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Если поля заполнены, переход на другую форму
            var Form2 = new Form2(); // Замените NextForm на название вашей формы
            Form2.Show();
            this.Hide(); // Скрываем текущую форму
        }

    }
}