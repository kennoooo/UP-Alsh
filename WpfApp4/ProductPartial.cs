using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace WpfApp4
{
    public partial class Product_
    {
        public string ItemTitle => Item_name_ != null ? Item_name_.Item_name : "Без названия";

        public string CategoryTitle => Product_category_ != null ? Product_category_.Product_category : ""; 

        public string ManufacturerTitle => Manufacturer_ != null ? Manufacturer_.Manufacturer : "";

        public string SupplierTitle => Suplier_ != null ? Suplier_.Supplier : "";

        public double TotalQuantity
        {
            get
            {
                if (Products_sizes_ == null || !Products_sizes_.Any())
                    return 0;
                return Products_sizes_.Sum(s => s.Quantity_in_stock ?? 0);
            }
        }

        public string UnitName
        {
            get
            {
                var firstSize = Products_sizes_?.FirstOrDefault();
                return firstSize != null ? firstSize.Unit : "шт.";
            }
        }

        public string ImagePath
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Photo))
                {
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos", Photo.Trim());
                    if (File.Exists(fullPath))
                        return fullPath;
                }

                string placeholderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos", "picture.png");
                if (File.Exists(placeholderPath))
                    return placeholderPath;

                return "/Resources/picture.png";
            }
        }



        public bool HasDiscount => (Current_discount ?? 0) > 0;

        public double FinalPrice
        {
            get
            {
                double basePrice = Price ?? 0;
                double discount = Current_discount ?? 0;
                return Math.Round(basePrice * (1 - discount / 100.0), 2);
            }
        }
        public Visibility OldPriceVisibility => HasDiscount ? Visibility.Visible : Visibility.Collapsed;

        public Brush RowBackground
        {
            get
            {
                if (TotalQuantity <= 0)
                    return Brushes.LightBlue;

                if ((Current_discount ?? 0) > 15)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#2E8B57");

                return Brushes.White;
            }
        }
    }
}
