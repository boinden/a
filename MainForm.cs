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
    public partial class MainForm : Form
    {
        private User currentUser;

        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            CreateControls();
        }

        private void CreateControls()
        {
            this.Text = "Магазин обуви";
            this.Size = new System.Drawing.Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Приветствие
            var lblWelcome = new Label
            {
                Text = "Добро пожаловать в систему!",
                Location = new System.Drawing.Point(50, 30),
                Size = new System.Drawing.Size(300, 30),
                Font = new System.Drawing.Font("Microsoft Sans Serif", 14, System.Drawing.FontStyle.Bold)
            };

            var lblUserName = new Label
            {
                Text = $"ФИО: {currentUser.FullName}",
                Location = new System.Drawing.Point(50, 70),
                Size = new System.Drawing.Size(300, 20),
                Font = new System.Drawing.Font("Microsoft Sans Serif", 10)
            };

            var lblRole = new Label
            {
                Text = $"Роль: {currentUser.Role}",
                Location = new System.Drawing.Point(50, 95),
                Size = new System.Drawing.Size(300, 20),
                Font = new System.Drawing.Font("Microsoft Sans Serif", 10)
            };

            // Кнопки
            var btnProducts = new Button
            {
                Text = currentUser.Role == "Guest" ? "Просмотр товаров" : "Управление товарами",
                Location = new System.Drawing.Point(100, 150),
                Size = new System.Drawing.Size(200, 60),
                Font = new System.Drawing.Font("Microsoft Sans Serif", 12)
            };

            var btnOrders = new Button
            {
                Text = "Управление заказами",
                Location = new System.Drawing.Point(100, 230),
                Size = new System.Drawing.Size(200, 60),
                Font = new System.Drawing.Font("Microsoft Sans Serif", 12),
                Enabled = currentUser.Role != "Guest" // Отключаем для гостя
            };

            var btnLogout = new Button
            {
                Text = "Выход",
                Location = new System.Drawing.Point(350, 300),
                Size = new System.Drawing.Size(80, 30)
            };

            // Обработчики событий
            btnProducts.Click += (s, e) =>
            {
                ProductsForm productsForm = new ProductsForm(currentUser);
                productsForm.ShowDialog();
            };

            btnOrders.Click += (s, e) =>
            {
                if (currentUser.Role == "Admin")
                {
                    OrdersForm ordersForm = new OrdersForm();
                    ordersForm.ShowDialog();
                }
            };

            btnLogout.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    LoginForm loginForm = new LoginForm();
                    loginForm.Show();
                    this.Close();
                }
            };

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[] {
                lblWelcome, lblUserName, lblRole,
                btnProducts, btnOrders, btnLogout
            });
        }
    }
}
