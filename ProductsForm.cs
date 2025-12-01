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
    public partial class ProductsForm : Form
    {
        private DatabaseHelper dbHelper;
        private User currentUser;
        private List<Product> products;
        private List<Product> filteredProducts;

        public ProductsForm(User user)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            currentUser = user;

            CreateControls();
            LoadProducts();
        }

        private void CreateControls()
        {
            this.Text = currentUser.Role == "Guest" ? "Просмотр товаров" : "Управление товарами";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Поиск
            var lblSearch = new Label { Text = "Поиск:", Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(50, 20) };
            var txtSearch = new TextBox { Location = new System.Drawing.Point(70, 17), Size = new System.Drawing.Size(200, 20) };
            txtSearch.TextChanged += (s, e) => ApplyFilters();

            // Фильтр поставщиков
            var lblSupplier = new Label { Text = "Поставщик:", Location = new System.Drawing.Point(290, 20), Size = new System.Drawing.Size(70, 20) };
            var cmbSupplier = new ComboBox { Location = new System.Drawing.Point(360, 17), Size = new System.Drawing.Size(150, 21), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSupplier.SelectedIndexChanged += (s, e) => ApplyFilters();

            // Сортировка
            var lblSort = new Label { Text = "Сортировка:", Location = new System.Drawing.Point(530, 20), Size = new System.Drawing.Size(70, 20) };
            var cmbSort = new ComboBox { Location = new System.Drawing.Point(600, 17), Size = new System.Drawing.Size(150, 21), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSort.Items.AddRange(new string[] { "Количество на складе", "Цена", "Скидка" });
            cmbSort.SelectedIndexChanged += (s, e) => ApplyFilters();

            var rbAsc = new RadioButton { Text = "Возрастание", Location = new System.Drawing.Point(760, 18), Size = new System.Drawing.Size(90, 20), Checked = true };
            var rbDesc = new RadioButton { Text = "Убывание", Location = new System.Drawing.Point(760, 40), Size = new System.Drawing.Size(90, 20) };
            rbAsc.CheckedChanged += (s, e) => ApplyFilters();
            rbDesc.CheckedChanged += (s, e) => ApplyFilters();

            // DataGridView для товаров
            var dgvProducts = new DataGridView
            {
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(940, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Колонки
            dgvProducts.Columns.Add("Article", "Артикул");
            dgvProducts.Columns.Add("Name", "Наименование");
            dgvProducts.Columns.Add("Category", "Категория");
            dgvProducts.Columns.Add("Manufacturer", "Производитель");
            dgvProducts.Columns.Add("Supplier", "Поставщик");
            dgvProducts.Columns.Add("Price", "Цена");
            dgvProducts.Columns.Add("FinalPrice", "Итоговая цена");
            dgvProducts.Columns.Add("Unit", "Ед. изм.");
            dgvProducts.Columns.Add("Stock", "Кол-во");
            dgvProducts.Columns.Add("Discount", "Скидка");

            // Статус
            var lblStatus = new Label { Text = "Найдено товаров: 0", Location = new System.Drawing.Point(20, 480), Size = new System.Drawing.Size(200, 20), Name = "lblStatus" };

            // Кнопки
            var btnAdd = new Button { Text = "Добавить", Location = new System.Drawing.Point(20, 510), Size = new System.Drawing.Size(100, 30), Visible = currentUser.Role != "Guest" };
            var btnEdit = new Button { Text = "Редактировать", Location = new System.Drawing.Point(130, 510), Size = new System.Drawing.Size(100, 30), Visible = currentUser.Role != "Guest" };
            var btnDelete = new Button { Text = "Удалить", Location = new System.Drawing.Point(240, 510), Size = new System.Drawing.Size(100, 30), Visible = currentUser.Role != "Guest" };
            var btnBack = new Button { Text = "Назад", Location = new System.Drawing.Point(860, 510), Size = new System.Drawing.Size(100, 30) };

            // Обработчики кнопок
            btnAdd.Click += (s, e) =>
            {
                if (currentUser.Role == "Admin")
                {
                    var editForm = new ProductEditForm(null);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts();
                    }
                }
            };

            btnEdit.Click += (s, e) =>
            {
                if (dgvProducts.SelectedRows.Count > 0 && currentUser.Role == "Admin")
                {
                    var productId = (int)dgvProducts.SelectedRows[0].Tag;
                    var product = products.Find(p => p.ProductID == productId);
                    if (product != null)
                    {
                        var editForm = new ProductEditForm(product);
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadProducts();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите товар для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            btnDelete.Click += (s, e) =>
            {
                if (dgvProducts.SelectedRows.Count > 0 && currentUser.Role == "Admin")
                {
                    var productId = (int)dgvProducts.SelectedRows[0].Tag;
                    var product = products.Find(p => p.ProductID == productId);

                    if (product != null)
                    {
                        var result = MessageBox.Show($"Удалить товар \"{product.Name}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            // Здесь будет удаление
                            MessageBox.Show("Товар удален (функция будет реализована)", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadProducts();
                        }
                    }
                }
            };

            btnBack.Click += (s, e) => this.Close();

            // Сохраняем ссылки на контролы
            this.Controls.AddRange(new Control[] {
                lblSearch, txtSearch, lblSupplier, cmbSupplier, lblSort, cmbSort, rbAsc, rbDesc,
                dgvProducts, lblStatus, btnAdd, btnEdit, btnDelete, btnBack
            });

            // Сохраняем для использования в методах
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox && ctrl.Location.X == 70) ctrl.Name = "txtSearch";
                if (ctrl is ComboBox && ctrl.Location.X == 360) ctrl.Name = "cmbSupplier";
                if (ctrl is ComboBox && ctrl.Location.X == 600) ctrl.Name = "cmbSort";
                if (ctrl is RadioButton && ctrl.Text == "Возрастание") ctrl.Name = "rbAsc";
                if (ctrl is RadioButton && ctrl.Text == "Убывание") ctrl.Name = "rbDesc";
                if (ctrl is DataGridView) ctrl.Name = "dgvProducts";
            }
        }

        private void LoadProducts()
        {
            products = dbHelper.GetAllProducts();
            filteredProducts = new List<Product>(products);

            // Заполняем фильтр поставщиков
            var cmbSupplier = this.Controls["cmbSupplier"] as ComboBox;
            cmbSupplier.Items.Clear();
            cmbSupplier.Items.Add("Все поставщики");

            var suppliers = new HashSet<string>();
            foreach (var product in products)
            {
                suppliers.Add(product.Supplier);
            }
            foreach (var supplier in suppliers)
            {
                cmbSupplier.Items.Add(supplier);
            }
            cmbSupplier.SelectedIndex = 0;

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var txtSearch = this.Controls["txtSearch"] as TextBox;
            var cmbSupplier = this.Controls["cmbSupplier"] as ComboBox;
            var cmbSort = this.Controls["cmbSort"] as ComboBox;
            var rbAsc = this.Controls["rbAsc"] as RadioButton;
            var dgvProducts = this.Controls["dgvProducts"] as DataGridView;
            var lblStatus = this.Controls["lblStatus"] as Label;

            string searchText = txtSearch?.Text.ToLower() ?? "";
            string selectedSupplier = cmbSupplier?.SelectedItem?.ToString();

            filteredProducts = products.FindAll(p =>
                (string.IsNullOrEmpty(searchText) ||
                 p.Name.ToLower().Contains(searchText) ||
                 p.Article.ToLower().Contains(searchText) ||
                 p.Category.ToLower().Contains(searchText) ||
                 p.Manufacturer.ToLower().Contains(searchText) ||
                 p.Supplier.ToLower().Contains(searchText) ||
                 (p.Description ?? "").ToLower().Contains(searchText)) &&
                (selectedSupplier == "Все поставщики" || p.Supplier == selectedSupplier)
            );

            // Сортировка
            if (cmbSort?.SelectedItem != null)
            {
                string sortBy = cmbSort.SelectedItem.ToString();
                bool ascending = rbAsc?.Checked ?? true;

                switch (sortBy)
                {
                    case "Количество на складе":
                        filteredProducts.Sort((a, b) => ascending ?
                            a.StockQuantity.CompareTo(b.StockQuantity) :
                            b.StockQuantity.CompareTo(a.StockQuantity));
                        break;
                    case "Цена":
                        filteredProducts.Sort((a, b) => ascending ?
                            a.Price.CompareTo(b.Price) :
                            b.Price.CompareTo(a.Price));
                        break;
                    case "Скидка":
                        filteredProducts.Sort((a, b) => ascending ?
                            a.Discount.CompareTo(b.Discount) :
                            b.Discount.CompareTo(a.Discount));
                        break;
                }
            }

            DisplayProducts();
            lblStatus.Text = $"Найдено товаров: {filteredProducts.Count}";
        }

        private void DisplayProducts()
        {
            var dgvProducts = this.Controls["dgvProducts"] as DataGridView;
            if (dgvProducts == null) return;

            dgvProducts.Rows.Clear();

            foreach (var product in filteredProducts)
            {
                int rowIndex = dgvProducts.Rows.Add();
                DataGridViewRow row = dgvProducts.Rows[rowIndex];

                row.Cells["Article"].Value = product.Article;
                row.Cells["Name"].Value = product.Name;
                row.Cells["Category"].Value = product.Category;
                row.Cells["Manufacturer"].Value = product.Manufacturer;
                row.Cells["Supplier"].Value = product.Supplier;
                row.Cells["Price"].Value = product.Price.ToString("N2") + " руб.";
                row.Cells["FinalPrice"].Value = product.HasDiscount ? product.FinalPrice.ToString("N2") + " руб." : "-";
                row.Cells["Unit"].Value = product.Unit;
                row.Cells["Stock"].Value = product.StockQuantity;
                row.Cells["Discount"].Value = product.Discount.ToString("N1") + "%";

                // Подсветка строк
                if (product.HighDiscount)
                {
                    row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2E8B57");
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (!product.InStock)
                {
                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                }

                // Подсветка цены со скидкой
                if (product.HasDiscount)
                {
                    row.Cells["Price"].Style.ForeColor = Color.Red;
                    row.Cells["Price"].Style.Font = new Font(dgvProducts.Font, FontStyle.Strikeout);
                }

                row.Tag = product.ProductID;
            }
        }
    }
}
