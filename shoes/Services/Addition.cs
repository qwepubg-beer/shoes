using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
namespace shoes
{
    public partial class Product
    {
        public string Name => Sex ? "Женская обувь" : "Мужская обувь";
        private static readonly Brush HighDiscountBrush = new SolidColorBrush(Color.FromRgb(0x7F, 0xFF, 0x00));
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
                    string productsFolder = Path.Combine(baseDir, "products");
                    if (!Directory.Exists(productsFolder))
                        Directory.CreateDirectory(productsFolder);
                    if (!string.IsNullOrWhiteSpace(Photo))
                    {
                        string oldFileName = Path.GetFileName(Photo);
                        if (oldFileName != "picture.png")
                        {
                            string oldFullPath = Path.Combine(baseDir, Photo.TrimStart('\\', '/'));
                            if (File.Exists(oldFullPath))
                            {
                                try
                                {
                                    File.Delete(oldFullPath);
                                }
                                catch (IOException)
                                {
                                }
                            }
                        }
                    }
                    string extension = Path.GetExtension(value);
                    if (string.IsNullOrEmpty(extension)) extension = ".png";
                    string newFileName = $"{Guid.NewGuid()}{extension}";
                    string destinationPath = Path.Combine(productsFolder, newFileName);
                    File.Copy(value, destinationPath, true);
                    Photo = $"{newFileName}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}");
                }
            }
        }
    }
}
