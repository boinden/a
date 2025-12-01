using ShoeStoreManagement1.Data;
using ShoeStoreManagement1.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoeStoreManagement1
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper dbHelper;

        public LoginForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();

            // Создаем элементы управления программно
            CreateControls();
        }

        private void CreateControls()
        {
            // Настройка формы
            this.Text = "Вход в систему";
            this.Size = new System.Drawing.Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Создаем элементы управления
            var lblLogin = new Label { Text = "Логин:", Location = new System.Drawing.Point(50, 50), Size = new System.Drawing.Size(50, 20) };
            var lblPassword = new Label { Text = "Пароль:", Location = new System.Drawing.Point(50, 80), Size = new System.Drawing.Size(50, 20) };

            var txtLogin = new TextBox { Location = new System.Drawing.Point(110, 47), Size = new System.Drawing.Size(200, 20) };
            var txtPassword = new TextBox { Location = new System.Drawing.Point(110, 77), Size = new System.Drawing.Size(200, 20), PasswordChar = '*' };

            var btnLogin = new Button { Text = "Войти", Location = new System.Drawing.Point(110, 120), Size = new System.Drawing.Size(90, 30) };
            var btnGuest = new Button { Text = "Гость", Location = new System.Drawing.Point(210, 120), Size = new System.Drawing.Size(90, 30) };

            // Добавляем обработчики событий
            btnLogin.Click += (s, e) =>
            {
                string login = txtLogin.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                User user = dbHelper.GetUser(login, password);
                if (user != null)
                {
                    MainForm mainForm = new MainForm(user);
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnGuest.Click += (s, e) =>
            {
                User guest = new User { FullName = "Гость", Role = "Guest" };
                MainForm mainForm = new MainForm(guest);
                mainForm.Show();
                this.Hide();
            };

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[] { lblLogin, lblPassword, txtLogin, txtPassword, btnLogin, btnGuest });
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
