using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using WarehouseApp.Models;

namespace WarehouseApp.Views
{
    public partial class HistoryWindow : Window
    {
        public List<StockMovement> Movements { get; set; }
        public string Title { get; set; }

        public HistoryWindow(List<StockMovement> movements, string productName)
        {
            InitializeComponent();
            Movements = movements;
            Title = $"История операций: {productName}";
            DataContext = this;
        }
    }

    // Конвертер для цвета текста в зависимости от типа операции
    public class TypeToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string type = value as string;
            if (type == "In")
                return Brushes.Green;
            else if (type == "Out")
                return Brushes.Red;
            return Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}