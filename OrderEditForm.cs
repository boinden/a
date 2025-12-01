using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreManagement1.Data;
using ShoeStoreManagement1.Models;

namespace ShoeStoreManagement1
{
    public partial class OrderEditForm : Form
    {
        private DatabaseHelper dbHelper;
        private Order currentOrder;
        private bool isEditMode;
        private List<PickupAddress> addresses;

        public OrderEditForm(Order order)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            currentOrder = order;
            isEditMode = order != null;

            CreateControls();
            LoadData();
        }

        private void CreateControls()
        {
            this.Text = isEditMode ? "Редактирование заказа" : "Добавление заказа";
            this.Size = new System.Drawing.Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var lblTitle = new Label
            {
                Text = isEditMode ? "Редактирование заказа" : "Добавление нового заказа",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(300, 25),
                Font = new Font("Microsoft Sans Serif", 14, FontStyle.Bold)
            };

            var lblOrderId = new Label
            {
                Text = isEditMode ? $"ID: {currentOrder?.OrderID}" : "Новый заказ",
                Location = new System.Drawing.Point(400, 25),
                Size = new System.Drawing.Size(150, 20)
            };

            // Поля ввода
            int yPos = 60;
            var lblOrderNumber = new Label { Text = "Номер заказа:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var txtOrderNumber = new TextBox { Location = new System.Drawing.Point(130, yPos), Size = new System.Drawing.Size(100, 20), Name = "txtOrderNumber" };

            yPos += 30;
            var lblOrderDate = new Label { Text = "Дата заказа:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var dtpOrderDate = new DateTimePicker { Location = new System.Drawing.Point(130, yPos), Size = new System.Drawing.Size(150, 20), Name = "dtpOrderDate" };

            yPos += 30;
            var chkDeliveryDate = new CheckBox { Text = "Установить дату выдачи", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(200, 20), Name = "chkDeliveryDate" };
            chkDeliveryDate.CheckedChanged += (s, e) => UpdateDeliveryDateVisibility();

            yPos += 30;
            var lblDeliveryDate = new Label { Text = "Дата выдачи:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20), Name = "lblDeliveryDate" };
            var dtpDeliveryDate = new DateTimePicker { Location = new System.Drawing.Point(130, yPos), Size = new System.Drawing.Size(150, 20), Name = "dtpDeliveryDate" };

            yPos += 30;
            var lblPickupAddress = new Label { Text = "Адрес пункта выдачи:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(120, 20) };
            var cmbPickupAddress = new ComboBox { Location = new System.Drawing.Point(150, yPos), Size = new System.Drawing.Size(350, 21), DropDownStyle = ComboBoxStyle.DropDownList, Name = "cmbPickupAddress" };

            yPos += 30;
            var lblClientName = new Label { Text = "ФИО клиента:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var txtClientName = new TextBox { Location = new System.Drawing.Point(130, yPos), Size = new System.Drawing.Size(300, 20), Name = "txtClientName" };

            yPos += 30;
            var lblReceiveCode = new Label { Text = "Код для получения:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(120, 20) };
            var txtReceiveCode = new TextBox { Location = new System.Drawing.Point(150, yPos), Size = new System.Drawing.Size(100, 20), Name = "txtReceiveCode" };

            yPos += 30;
            var lblStatus = new Label { Text = "Статус заказа:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var cmbStatus = new ComboBox { Location = new System.Drawing.Point(130, yPos), Size = new System.Drawing.Size(150, 21), DropDownStyle = ComboBoxStyle.DropDownList, Name = "cmbStatus" };

            // Кнопки
            var btnSave = new Button { Text = "Сохранить", Location = new System.Drawing.Point(350, 350), Size = new System.Drawing.Size(100, 30) };
            var btnCancel = new Button { Text = "Отмена", Location = new System.Drawing.Point(460, 350), Size = new System.Drawing.Size(100, 30) };

            btnSave.Click += (s, e) => SaveOrder();
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Добавляем все контролы
            this.Controls.AddRange(new Control[] {
                lblTitle, lblOrderId,
                lblOrderNumber, txtOrderNumber, lblOrderDate, dtpOrderDate,
                chkDeliveryDate, lblDeliveryDate, dtpDeliveryDate,
                lblPickupAddress, cmbPickupAddress, lblClientName, txtClientName,
                lblReceiveCode, txtReceiveCode, lblStatus, cmbStatus,
                btnSave, btnCancel
            });
        }

        private void LoadData()
        {
            // Заполняем выпадающие списки
            addresses = dbHelper.GetAllAddresses();
            var cmbPickupAddress = this.Controls["cmbPickupAddress"] as ComboBox;
            cmbPickupAddress.Items.Clear();
            foreach (var address in addresses)
            {
                cmbPickupAddress.Items.Add(address.Address);
            }

            var cmbStatus = this.Controls["cmbStatus"] as ComboBox;
            cmbStatus.Items.AddRange(new string[] { "Новый", "Завершен" });

            // Если редактирование - заполняем поля
            if (isEditMode && currentOrder != null)
            {
                (this.Controls["txtOrderNumber"] as TextBox).Text = currentOrder.OrderNumber;
                (this.Controls["dtpOrderDate"] as DateTimePicker).Value = currentOrder.OrderDate;

                if (currentOrder.DeliveryDate.HasValue)
                {
                    (this.Controls["chkDeliveryDate"] as CheckBox).Checked = true;
                    (this.Controls["dtpDeliveryDate"] as DateTimePicker).Value = currentOrder.DeliveryDate.Value;
                }

                // Устанавливаем адрес
                if (currentOrder.PickupAddressID > 0 && currentOrder.PickupAddressID <= addresses.Count)
                {
                    (this.Controls["cmbPickupAddress"] as ComboBox).SelectedIndex = currentOrder.PickupAddressID - 1;
                }

                (this.Controls["txtClientName"] as TextBox).Text = currentOrder.ClientName;
                (this.Controls["txtReceiveCode"] as TextBox).Text = currentOrder.ReceiveCode;
                (this.Controls["cmbStatus"] as ComboBox).Text = currentOrder.Status;
            }
            else
            {
                // Автогенерация номера заказа
                (this.Controls["txtOrderNumber"] as TextBox).Text = (dbHelper.GetMaxOrderId() + 1).ToString();
                (this.Controls["dtpOrderDate"] as DateTimePicker).Value = DateTime.Now;
                (this.Controls["dtpDeliveryDate"] as DateTimePicker).Value = DateTime.Now.AddDays(7);
                (this.Controls["cmbStatus"] as ComboBox).SelectedIndex = 0; // Новый
            }

            UpdateDeliveryDateVisibility();
        }

        private void UpdateDeliveryDateVisibility()
        {
            var chkDelivery = this.Controls["chkDeliveryDate"] as CheckBox;
            var lblDelivery = this.Controls["lblDeliveryDate"] as Label;
            var dtpDelivery = this.Controls["dtpDeliveryDate"] as DateTimePicker;

            bool visible = chkDelivery.Checked;
            lblDelivery.Visible = visible;
            dtpDelivery.Visible = visible;
        }

        private void SaveOrder()
        {
            if (!ValidateInput()) return;

            try
            {
                var order = new Order
                {
                    OrderNumber = (this.Controls["txtOrderNumber"] as TextBox).Text.Trim(),
                    OrderDate = (this.Controls["dtpOrderDate"] as DateTimePicker).Value,
                    DeliveryDate = (this.Controls["chkDeliveryDate"] as CheckBox).Checked ?
                                 (DateTime?)(this.Controls["dtpDeliveryDate"] as DateTimePicker).Value : null,
                    PickupAddressID = (this.Controls["cmbPickupAddress"] as ComboBox).SelectedIndex + 1,
                    ClientName = (this.Controls["txtClientName"] as TextBox).Text.Trim(),
                    ReceiveCode = (this.Controls["txtReceiveCode"] as TextBox).Text.Trim(),
                    Status = (this.Controls["cmbStatus"] as ComboBox).Text
                };

                bool success;
                if (isEditMode)
                {
                    order.OrderID = currentOrder.OrderID;
                    success = dbHelper.UpdateOrder(order);
                }
                else
                {
                    success = dbHelper.AddOrder(order);
                }

                if (success)
                {
                    MessageBox.Show(isEditMode ? "Заказ успешно обновлен!" : "Заказ успешно добавлен!",
                                  "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            var txtOrderNumber = this.Controls["txtOrderNumber"] as TextBox;
            var cmbPickupAddress = this.Controls["cmbPickupAddress"] as ComboBox;
            var txtClientName = this.Controls["txtClientName"] as TextBox;
            var txtReceiveCode = this.Controls["txtReceiveCode"] as TextBox;
            var cmbStatus = this.Controls["cmbStatus"] as ComboBox;

            if (string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show("Введите номер заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtOrderNumber.Focus();
                return false;
            }

            if (cmbPickupAddress.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите адрес пункта выдачи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbPickupAddress.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Введите ФИО клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClientName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtReceiveCode.Text))
            {
                MessageBox.Show("Введите код для получения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtReceiveCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbStatus.Text))
            {
                MessageBox.Show("Выберите статус заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbStatus.Focus();
                return false;
            }

            return true;
        }
    }
}
