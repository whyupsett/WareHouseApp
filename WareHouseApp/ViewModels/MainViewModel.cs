using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IProductService _productService;
        private readonly IStockMovementService _stockService;

        // Коллекции для отображения
        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<Category> Categories { get; set; }

        // Выбранные элементы
        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                ((RelayCommand)AddStockCommand).RaiseCanExecuteChanged();
                ((RelayCommand)RemoveStockCommand).RaiseCanExecuteChanged();
                ((RelayCommand)ShowHistoryCommand).RaiseCanExecuteChanged();
            }
        }

        // Поля для ввода
        private int _movementQuantity;
        public int MovementQuantity
        {
            get => _movementQuantity;
            set
            {
                _movementQuantity = value;
                OnPropertyChanged();
            }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set
            {
                _comment = value;
                OnPropertyChanged();
            }
        }

        // Команды
        public ICommand LoadProductsCommand { get; set; }
        public ICommand AddStockCommand { get; set; }
        public ICommand RemoveStockCommand { get; set; }
        public ICommand ShowHistoryCommand { get; set; }
        public ICommand AddProductCommand { get; set; }

        public MainViewModel(IProductService productService, IStockMovementService stockService)
        {
            _productService = productService;
            _stockService = stockService;

            Products = new ObservableCollection<Product>();
            Categories = new ObservableCollection<Category>();

            // Инициализация команд
            LoadProductsCommand = new RelayCommand(async () => await LoadProducts(), () => true);
            AddStockCommand = new RelayCommand(async () => await AddStock(), () => SelectedProduct != null && MovementQuantity > 0);
            RemoveStockCommand = new RelayCommand(async () => await RemoveStock(), () => SelectedProduct != null && MovementQuantity > 0);
            ShowHistoryCommand = new RelayCommand(async () => await ShowHistory(), () => SelectedProduct != null);
            AddProductCommand = new RelayCommand(async () => await AddNewProduct(), () => true);

            // Загрузка данных
            Task.Run(async () => await LoadProducts());
            Task.Run(async () => await LoadCategories());
        }

        private async Task LoadProducts()
        {
            var products = await _productService.GetAllProductsAsync();

            Application.Current.Dispatcher.Invoke(() =>
            {
                Products.Clear();
                foreach (var product in products)
                    Products.Add(product);
            });
        }

        private async Task LoadCategories()
        {
            var categories = await _productService.GetAllCategoriesAsync();

            Application.Current.Dispatcher.Invoke(() =>
            {
                Categories.Clear();
                foreach (var category in categories)
                {
                    Categories.Add(category);
                    System.Diagnostics.Debug.WriteLine($"Загружена категория: {category.Name}"); // Отладка
                }

                System.Diagnostics.Debug.WriteLine($"Всего загружено категорий: {Categories.Count}");
            });
        }

        private async Task AddStock()
        {
            try
            {
                await _stockService.AddStockInAsync(SelectedProduct.Id, MovementQuantity, Comment);
                await LoadProducts();
                MovementQuantity = 0;
                Comment = string.Empty;
                MessageBox.Show("Товар успешно оприходован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task RemoveStock()
        {
            try
            {
                await _stockService.AddStockOutAsync(SelectedProduct.Id, MovementQuantity, Comment);
                await LoadProducts();
                MovementQuantity = 0;
                Comment = string.Empty;
                MessageBox.Show("Товар успешно списан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ShowHistory()
        {
            var movements = await _stockService.GetMovementsByProductIdAsync(SelectedProduct.Id);

            // Создаем окно истории
            var historyWindow = new Views.HistoryWindow(movements, SelectedProduct.Name);
            historyWindow.ShowDialog();
        }

        private async Task AddNewProduct()
        {
            var addProductWindow = new Views.AddProductWindow(_productService, Categories.ToList());
            if (addProductWindow.ShowDialog() == true)
            {
                await LoadProducts();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    // Реализация RelayCommand
    public class RelayCommand : ICommand
    {
        private readonly Func<Task> _asyncExecute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Func<Task> asyncExecute, Func<bool> canExecute = null)
        {
            _asyncExecute = asyncExecute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute();

        public async void Execute(object parameter)
        {
            await _asyncExecute();
        }

        public event EventHandler CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}