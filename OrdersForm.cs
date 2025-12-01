using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreManagement1.Data;
using ShoeStoreManagement1.Models;

namespace ShoeStoreManagement1
{
    public partial class OrdersForm : Form
    {
        private DatabaseHelper dbHelper;
        private List<Order> orders;
        private List<Order> filteredOrders;

        public OrdersForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();

            CreateControls();
            LoadOrders();
        }

        private void CreateControls()
        {
            this.Text = "Управление заказами";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Поиск
            var lblSearch = new Label { Text = "Поиск:", Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(50, 20) };
            var txtSearch = new TextBox { Location = new System.Drawing.Point(70, 17), Size = new System.Drawing.Size(200, 20), Name = "txtSearch" };
            txtSearch.TextChanged += (s, e) => ApplyFilters();

            // Фильтр статусов
            var lblStatus = new Label { Text = "Статус:", Location = new System.Drawing.Point(290, 20), Size = new System.Drawing.Size(50, 20) };
            var cmbStatus = new ComboBox { Location = new System.Drawing.Point(340, 17), Size = new System.Drawing.Size(150, 21), DropDownStyle = ComboBoxStyle.DropDownList, Name = "cmbStatus" };
            cmbStatus.SelectedIndexChanged += (s, e) => ApplyFilters();

            // DataGridView для заказов
            var dgvOrders = new DataGridView
            {
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(940, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Name = "dgvOrders"
            };

            // Колонки
            dgvOrders.Columns.Add("OrderNumber", "Номер заказа");
            dgvOrders.Columns.Add("OrderDate", "Дата заказа");
            dgvOrders.Columns.Add("DeliveryDate", "Дата доставки");
            dgvOrders.Columns.Add("PickupAddress", "Адрес пункта выдачи");
            dgvOrders.Columns.Add("ClientName", "ФИО клиента");
            dgvOrders.Columns.Add("ReceiveCode", "Код для получения");
            dgvOrders.Columns.Add("Status", "Статус заказа");

            // Статус
            var lblOrderCount = new Label { Text = "Найдено заказов: 0", Location = new System.Drawing.Point(20, 480), Size = new System.Drawing.Size(200, 20), Name = "lblOrderCount" };

            // Кнопки
            var btnAdd = new Button { Text = "Добавить", Location = new System.Drawing.Point(20, 510), Size = new System.Drawing.Size(100, 30) };
            var btnEdit = new Button { Text = "Редактировать", Location = new System.Drawing.Point(130, 510), Size = new System.Drawing.Size(100, 30) };
            var btnDelete = new Button { Text = "Удалить", Location = new System.Drawing.Point(240, 510), Size = new System.Drawing.Size(100, 30) };
            var btnBack = new Button { Text = "Назад", Location = new System.Drawing.Point(860, 510), Size = new System.Drawing.Size(100, 30) };

            // Обработчики кнопок
            btnAdd.Click += (s, e) =>
            {
                var editForm = new OrderEditForm(null);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            };

            btnEdit.Click += (s, e) =>
            {
                var dgv = this.Controls["dgvOrders"] as DataGridView;
                if (dgv.SelectedRows.Count > 0)
                {
                    var orderId = (int)dgv.SelectedRows[0].Tag;
                    var order = orders.Find(o => o.OrderID == orderId);
                    if (order != null)
                    {
                        var editForm = new OrderEditForm(order);
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadOrders();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите заказ для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            btnDelete.Click += (s, e) =>
            {
                var dgv = this.Controls["dgvOrders"] as DataGridView;
                if (dgv.SelectedRows.Count > 0)
                {
                    var orderId = (int)dgv.SelectedRows[0].Tag;
                    var order = orders.Find(o => o.OrderID == orderId);

                    if (order != null)
                    {
                        var result = MessageBox.Show($"Удалить заказ №{order.OrderNumber}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            if (dbHelper.DeleteOrder(orderId))
                            {
                                MessageBox.Show("Заказ успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadOrders();
                            }
                            else
                            {
                                MessageBox.Show("Ошибка при удалении заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            };

            btnBack.Click += (s, e) => this.Close();

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[] {
                lblSearch, txtSearch, lblStatus, cmbStatus,
                dgvOrders, lblOrderCount, btnAdd, btnEdit, btnDelete, btnBack
            });
        }

        private void LoadOrders()
        {
            orders = dbHelper.GetAllOrders();
            filteredOrders = new List<Order>(orders);

            // Заполняем фильтр статусов
            var cmbStatus = this.Controls["cmbStatus"] as ComboBox;
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Все статусы");
            cmbStatus.Items.Add("Новый");
            cmbStatus.Items.Add("Завершен");
            cmbStatus.SelectedIndex = 0;

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var txtSearch = this.Controls["txtSearch"] as TextBox;
            var cmbStatus = this.Controls["cmbStatus"] as ComboBox;
            var dgvOrders = this.Controls["dgvOrders"] as DataGridView;
            var lblOrderCount = this.Controls["lblOrderCount"] as Label;

            string searchText = txtSearch?.Text.ToLower() ?? "";
            string selectedStatus = cmbStatus?.SelectedItem?.ToString();

            filteredOrders = orders.FindAll(o =>
                (string.IsNullOrEmpty(searchText) ||
                 o.OrderNumber.ToLower().Contains(searchText) ||
                 o.ClientName.ToLower().Contains(searchText) ||
                 o.ReceiveCode.ToLower().Contains(searchText) ||
                 o.PickupAddress.ToLower().Contains(searchText)) &&
                (selectedStatus == "Все статусы" || o.Status == selectedStatus)
            );

            DisplayOrders();
            lblOrderCount.Text = $"Найдено заказов: {filteredOrders.Count}";
        }

        private void DisplayOrders()
        {
            var dgvOrders = this.Controls["dgvOrders"] as DataGridView;
            if (dgvOrders == null) return;

            dgvOrders.Rows.Clear();

            foreach (var order in filteredOrders)
            {
                int rowIndex = dgvOrders.Rows.Add();
                DataGridViewRow row = dgvOrders.Rows[rowIndex];

                row.Cells["OrderNumber"].Value = order.OrderNumber;
                row.Cells["OrderDate"].Value = order.OrderDate.ToString("dd.MM.yyyy");
                row.Cells["DeliveryDate"].Value = order.DeliveryDate?.ToString("dd.MM.yyyy") ?? "-";
                row.Cells["PickupAddress"].Value = order.PickupAddress;
                row.Cells["ClientName"].Value = order.ClientName;
                row.Cells["ReceiveCode"].Value = order.ReceiveCode;
                row.Cells["Status"].Value = order.Status;

                // Подсветка статусов
                if (order.Status == "Новый")
                {
                    row.Cells["Status"].Style.BackColor = Color.LightYellow;
                }
                else if (order.Status == "Завершен")
                {
                    row.Cells["Status"].Style.BackColor = Color.LightGreen;
                }

                row.Tag = order.OrderID;
            }
        }
    }
}
