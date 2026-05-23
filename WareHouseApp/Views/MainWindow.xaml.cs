using System.Windows;
using WarehouseApp.Services;
using WarehouseApp.ViewModels;

namespace WarehouseApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(IProductService productService, IStockMovementService stockService)
        {
            InitializeComponent();
            DataContext = new MainViewModel(productService, stockService);
        }
    }
}