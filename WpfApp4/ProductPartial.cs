using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace WpfApp4
{
    // Имя класса должно совпадать с классом товара из EF (Product_ или Product)
    public partial class Product_
    {
        // Наименование товара из справочника Item_name$
        public string ItemTitle => Item_name_ != null ? Item_name_.Item_name : "Без названия";

        // Категория товара
        public string CategoryTitle => Product_category_ != null ? Product_category_.Product_category : ""; 

        // Производитель
        public string ManufacturerTitle => Manufacturer_ != null ? Manufacturer_.Manufacturer : "";

        // Поставщик
        public string SupplierTitle => Suplier_ != null ? Suplier_.Supplier : "";

        // Общее количество на складе по всем размерам
        public double TotalQuantity
        {
            get
            {
                if (Products_sizes_ == null || !Products_sizes_.Any())
                    return 0;
                return Products_sizes_.Sum(s => s.Quantity_in_stock ?? 0);
            }
        }

        // Единица измерения
        public string UnitName
        {
            get
            {
                var firstSize = Products_sizes_?.FirstOrDefault();
                return firstSize != null ? firstSize.Unit : "шт.";
            }
        }

        // Путь к фото или заглушке picture.png
        public string ImagePath
        {
            get
            {
                // Проверяем, указано ли имя файла в БД (поле Photo)
                if (!string.IsNullOrWhiteSpace(Photo))
                {
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos", Photo.Trim());
                    if (File.Exists(fullPath))
                        return fullPath;
                }

                // Если фото в БД не указано или файл отсутствует — берем заглушку picture.png из той же папки Photos
                string placeholderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos", "picture.png");
                if (File.Exists(placeholderPath))
                    return placeholderPath;

                // Резервный путь, если picture.png лежит в ресурсах проекта (папка Resources)
                return "/Resources/picture.png";
            }
        }



        // Наличие скидки
        public bool HasDiscount => (Current_discount ?? 0) > 0;

        // Итоговая цена с учетом скидки
        public double FinalPrice
        {
            get
            {
                double basePrice = Price ?? 0;
                double discount = Current_discount ?? 0;
                return Math.Round(basePrice * (1 - discount / 100.0), 2);
            }
        }

        // Видимость старой перечеркнутой цены
        public Visibility OldPriceVisibility => HasDiscount ? Visibility.Visible : Visibility.Collapsed;

        // Цвет фона строки/карточки по ТЗ:
        // Нет на складе -> Голубой; Скидка > 15% -> #2E8B57; иначе белый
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
