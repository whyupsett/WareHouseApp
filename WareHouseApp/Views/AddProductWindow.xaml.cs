using System.Collections.Generic;
using System.Windows;
using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp.Views
{
    public partial class AddProductWindow : Window
    {
        private readonly IProductService _productService;
        private readonly List<Category> _categories;

        public AddProductWindow(IProductService productService, List<Category> categories)
        {
            InitializeComponent();
            _productService = productService;
            _categories = categories;

            // ОТЛАДКА: Проверяем, есть ли категории
            System.Diagnostics.Debug.WriteLine($"=== AddProductWindow: Получено категорий: {_categories.Count} ===");

            if (_categories == null || _categories.Count == 0)
            {
                MessageBox.Show("Категории не загружены! Добавьте категории вручную.",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                // Создаем временные категории, если их нет
                _categories = new List<Category>
        {
            new Category { Id = 1, Name = "Электроника" },
            new Category { Id = 2, Name = "Мебель" },
            new Category { Id = 3, Name = "Канцелярия" }
        };
            }

            // Загружаем категории в выпадающий список
            cmbCategory.ItemsSource = _categories;
            cmbCategory.DisplayMemberPath = "Name";

            // Выбираем первую категорию по умолчанию
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
                System.Diagnostics.Debug.WriteLine($"Выбрана категория: {((Category)cmbCategory.SelectedItem).Name}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("ВНИМАНИЕ: Нет категорий для отображения!");
            }

            // Делаем ComboBox активным и видимым
            cmbCategory.IsEnabled = true;
            cmbCategory.IsReadOnly = false;
        }

        private async void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSKU.Text))
            {
                MessageBox.Show("Введите артикул (SKU)!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSKU.Focus();
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbCategory.Focus();
                return;
            }

            try
            {
                var selectedCategory = (Category)cmbCategory.SelectedItem;

                var product = new Product
                {
                    Name = txtName.Text.Trim(),
                    SKU = txtSKU.Text.Trim().ToUpper(),
                    Quantity = 0,
                    CategoryId = selectedCategory.Id
                };

                // Подтверждение добавления
                var result = MessageBox.Show(
                    $"Добавить товар?\n\n" +
                    $"Наименование: {product.Name}\n" +
                    $"Артикул: {product.SKU}\n" +
                    $"Категория: {selectedCategory.Name}\n" +
                    $"Начальный остаток: 0",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    await _productService.AddProductAsync(product);
                    MessageBox.Show("Товар успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}