using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
namespace shoes
{
    public partial class Product
    {
        public string Name => Sex ? "Женская обувь" : "Мужская обувь";
        private static readonly Brush HighDiscountBrush = new SolidColorBrush(Color.FromRgb(0x2E, 0x8B, 0x57));
        private static readonly Brush OutOfStockBrush = Brushes.LightBlue;
        public bool IsOutOfStock => Remains <= 0;
        public bool HasDiscount => Discount > 0;
        public bool HasHighDiscount => Discount > 15;
        public double FinalPrice
        {
            get
            {
                if (!HasDiscount) return Price;
                return Price * (1.0 - Discount / 100.0);
            }
        }
        public Brush RowBackground
        {
            get
            {
                if (IsOutOfStock) return OutOfStockBrush;
                if (HasHighDiscount) return HighDiscountBrush;
                return Brushes.Transparent;
            }
        }
        public string ImageP
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                if (string.IsNullOrWhiteSpace(Photo))
                    return Path.Combine(baseDir, "Images", "picture.png");
                string relativePath = Photo.TrimStart('\\', '/');
                string fullPath = Path.Combine(baseDir, "Images", relativePath);
                return File.Exists(fullPath) ? fullPath : Path.Combine(baseDir, "Images", "picture.png");
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !File.Exists(value))
                    return;

                try
                {
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string productsFolder = Path.Combine(baseDir, "Images");
                    if (!Directory.Exists(productsFolder))
                        Directory.CreateDirectory(productsFolder);
                    if (!string.IsNullOrWhiteSpace(Photo))
                    {
                        string oldFileName = Path.GetFileName(Photo);
                        if (oldFileName != "picture.png")
                        {
                            string oldFullPath = Path.Combine(productsFolder, oldFileName);
                            if (File.Exists(oldFullPath))
                            {
                                try { File.Delete(oldFullPath); }
                                catch (IOException) { }
                            }
                        }
                    }
                    string extension = Path.GetExtension(value);
                    if (string.IsNullOrEmpty(extension)) extension = ".png";
                    string newFileName = $"{Guid.NewGuid()}{extension}";
                    File.Copy(value, Path.Combine(productsFolder, newFileName), true);

                    Photo = newFileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

    }
    public partial class Order
    {
        public string Article
        {
            get
            {
                var orderLines = Core.FootwearEntities.OrderLine
                    .Where(a => a.OrderId == Id)
                    .Include(a => a.Product)
                    .ToList();

                if (!orderLines.Any())
                    return string.Empty;
                List<string> resultList = new List<string>();
                foreach (var line in orderLines)
                {
                    string productName = line.Product != null ? line.Product.Art : "AAAAA";
                    resultList.Add($"{productName},{line.Count}");
                }
                return string.Join(", ", resultList);
            }
        }
    }
}
