using ShoeStoreManagement1.Data;
using ShoeStoreManagement1.Models;
using System;
using System.IO;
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
    public partial class ProductEditForm : Form
    {
        private DatabaseHelper dbHelper;
        private Product currentProduct;
        private bool isEditMode;
        private string selectedImagePath;

        public ProductEditForm(Product product)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            currentProduct = product;
            isEditMode = product != null;

            CreateControls();
            LoadData();
        }

        private void CreateControls()
        {
            this.Text = isEditMode ? "Редактирование товара" : "Добавление товара";
            this.Size = new System.Drawing.Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var lblTitle = new Label
            {
                Text = isEditMode ? "Редактирование товара" : "Добавление нового товара",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(300, 25),
                Font = new Font("Microsoft Sans Serif", 14, FontStyle.Bold)
            };

            var lblProductId = new Label
            {
                Text = isEditMode ? $"ID: {currentProduct.ProductID}" : "Новый товар",
                Location = new System.Drawing.Point(400, 25),
                Size = new System.Drawing.Size(150, 20)
            };

            // Поля ввода
            int yPos = 60;
            var lblArticle = new Label { Text = "Артикул:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(80, 20) };
            var txtArticle = new TextBox { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(200, 20), Name = "txtArticle" };
            if (isEditMode) txtArticle.Enabled = false;

            yPos += 30;
            var lblName = new Label { Text = "Наименование:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var txtName = new TextBox { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(300, 20), Name = "txtName" };

            yPos += 30;
            var lblCategory = new Label { Text = "Категория:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(80, 20) };
            var cmbCategory = new ComboBox { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(200, 21), DropDownStyle = ComboBoxStyle.DropDownList, Name = "cmbCategory" };

            yPos += 30;
            var lblDescription = new Label { Text = "Описание:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(80, 20) };
            var txtDescription = new TextBox { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(300, 60), Multiline = true, ScrollBars = ScrollBars.Vertical, Name = "txtDescription" };

            yPos += 70;
            var lblManufacturer = new Label { Text = "Производитель:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var cmbManufacturer = new ComboBox { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(200, 21), DropDownStyle = ComboBoxStyle.DropDownList, Name = "cmbManufacturer" };

            yPos += 30;
            var lblSupplier = new Label { Text = "Поставщик:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(80, 20) };
            var cmbSupplier = new ComboBox { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(200, 21), DropDownStyle = ComboBoxStyle.DropDownList, Name = "cmbSupplier" };

            yPos += 30;
            var lblPrice = new Label { Text = "Цена:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(80, 20) };
            var txtPrice = new TextBox { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(100, 20), Name = "txtPrice" };
            txtPrice.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
                    e.Handled = true;
                if (e.KeyChar == '.') e.KeyChar = ',';
            };

            yPos += 30;
            var lblUnit = new Label { Text = "Ед. измерения:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var txtUnit = new TextBox { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(100, 20), Name = "txtUnit", Text = "шт" };

            yPos += 30;
            var lblStock = new Label { Text = "Кол-во на складе:", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var numStock = new NumericUpDown { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(100, 20), Minimum = 0, Maximum = 10000, Name = "numStock" };

            yPos += 30;
            var lblDiscount = new Label { Text = "Скидка (%):", Location = new System.Drawing.Point(20, yPos), Size = new System.Drawing.Size(100, 20) };
            var numDiscount = new NumericUpDown { Location = new System.Drawing.Point(120, yPos), Size = new System.Drawing.Size(100, 20), Minimum = 0, Maximum = 100, DecimalPlaces = 2, Name = "numDiscount" };

            // Изображение
            var picImage = new PictureBox
            {
                Location = new System.Drawing.Point(350, 60),
                Size = new System.Drawing.Size(200, 150),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                Name = "picImage"
            };

            var btnSelectImage = new Button
            {
                Text = "Выбрать изображение",
                Location = new System.Drawing.Point(350, 220),
                Size = new System.Drawing.Size(120, 30)
            };
            btnSelectImage.Click += (s, e) => SelectImage();

            // Кнопки
            var btnSave = new Button { Text = "Сохранить", Location = new System.Drawing.Point(350, 350), Size = new System.Drawing.Size(100, 30) };
            var btnCancel = new Button { Text = "Отмена", Location = new System.Drawing.Point(460, 350), Size = new System.Drawing.Size(100, 30) };

            btnSave.Click += (s, e) => SaveProduct();
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Добавляем все контролы
            this.Controls.AddRange(new Control[] {
                lblTitle, lblProductId,
                lblArticle, txtArticle, lblName, txtName, lblCategory, cmbCategory,
                lblDescription, txtDescription, lblManufacturer, cmbManufacturer,
                lblSupplier, cmbSupplier, lblPrice, txtPrice, lblUnit, txtUnit,
                lblStock, numStock, lblDiscount, numDiscount,
                picImage, btnSelectImage, btnSave, btnCancel
            });
        }

        private void LoadData()
        {
            // Заполняем выпадающие списки
            var categories = dbHelper.GetCategories();
            var manufacturers = dbHelper.GetManufacturers();
            var suppliers = dbHelper.GetSuppliers();

            var cmbCategory = this.Controls["cmbCategory"] as ComboBox;
            var cmbManufacturer = this.Controls["cmbManufacturer"] as ComboBox;
            var cmbSupplier = this.Controls["cmbSupplier"] as ComboBox;

            cmbCategory.Items.AddRange(categories.ToArray());
            cmbManufacturer.Items.AddRange(manufacturers.ToArray());
            cmbSupplier.Items.AddRange(suppliers.ToArray());

            // Если редактирование - заполняем поля
            if (isEditMode && currentProduct != null)
            {
                (this.Controls["txtArticle"] as TextBox).Text = currentProduct.Article;
                (this.Controls["txtName"] as TextBox).Text = currentProduct.Name;
                cmbCategory.Text = currentProduct.Category;
                (this.Controls["txtDescription"] as TextBox).Text = currentProduct.Description;
                cmbManufacturer.Text = currentProduct.Manufacturer;
                cmbSupplier.Text = currentProduct.Supplier;
                (this.Controls["txtPrice"] as TextBox).Text = currentProduct.Price.ToString("N2");
                (this.Controls["txtUnit"] as TextBox).Text = currentProduct.Unit;
                (this.Controls["numStock"] as NumericUpDown).Value = currentProduct.StockQuantity;
                (this.Controls["numDiscount"] as NumericUpDown).Value = currentProduct.Discount;

                // Загрузка изображения
                if (!string.IsNullOrEmpty(currentProduct.ImagePath) && File.Exists(currentProduct.ImagePath))
                {
                    (this.Controls["picImage"] as PictureBox).Image = Image.FromFile(currentProduct.ImagePath);
                }
            }
            else
            {
                // Автогенерация артикула для нового товара
                (this.Controls["txtArticle"] as TextBox).Text = $"ART{dbHelper.GetMaxProductId() + 1:0000}";
                LoadDefaultImage();
            }
        }

        private void LoadDefaultImage()
        {
            var picImage = this.Controls["picImage"] as PictureBox;
            // Создаем заглушку
            Bitmap bmp = new Bitmap(200, 150);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                using (Font font = new Font("Arial", 12))
                {
                    g.DrawString("Нет изображения", font, Brushes.Black, 40, 60);
                }
            }
            picImage.Image = bmp;
        }

        private void SelectImage()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Выберите изображение товара";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var picImage = this.Controls["picImage"] as PictureBox;
                        picImage.Image = Image.FromFile(openFileDialog.FileName);
                        selectedImagePath = openFileDialog.FileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SaveProduct()
        {
            if (!ValidateInput()) return;

            try
            {
                var product = new Product
                {
                    Article = (this.Controls["txtArticle"] as TextBox).Text.Trim(),
                    Name = (this.Controls["txtName"] as TextBox).Text.Trim(),
                    Category = (this.Controls["cmbCategory"] as ComboBox).Text,
                    Description = (this.Controls["txtDescription"] as TextBox).Text.Trim(),
                    Manufacturer = (this.Controls["cmbManufacturer"] as ComboBox).Text,
                    Supplier = (this.Controls["cmbSupplier"] as ComboBox).Text,
                    Price = decimal.Parse((this.Controls["txtPrice"] as TextBox).Text),
                    Unit = (this.Controls["txtUnit"] as TextBox).Text.Trim(),
                    StockQuantity = (int)(this.Controls["numStock"] as NumericUpDown).Value,
                    Discount = (this.Controls["numDiscount"] as NumericUpDown).Value
                };

                bool success;
                if (isEditMode)
                {
                    product.ProductID = currentProduct.ProductID;
                    success = dbHelper.UpdateProduct(product);
                }
                else
                {
                    success = dbHelper.AddProduct(product);
                }

                if (success)
                {
                    MessageBox.Show(isEditMode ? "Товар успешно обновлен!" : "Товар успешно добавлен!",
                                  "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении товара", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            var txtArticle = this.Controls["txtArticle"] as TextBox;
            var txtName = this.Controls["txtName"] as TextBox;
            var cmbCategory = this.Controls["cmbCategory"] as ComboBox;
            var txtPrice = this.Controls["txtPrice"] as TextBox;

            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                MessageBox.Show("Введите артикул товара", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtArticle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Выберите категорию товара", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCategory.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrice.Focus();
                return false;
            }

            return true;
        }
    }
}