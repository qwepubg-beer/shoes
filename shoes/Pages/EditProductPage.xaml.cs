using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using static shoes.MessedgeHelper;
namespace shoes.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        private Product CurrentProduct;
        private string OldImagePath = null;
        private string TempNewImagePath = null;
        private bool isDirty = false;
        public EditProductPage(Product product = null)
        {
            InitializeComponent();
            CurrentProduct = product;
            LoadComboBoxes();

            if (CurrentProduct != null)
            {
                LoadProductData();
                BtnAdd.Visibility = Visibility.Collapsed;
                BtnSave.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;
            }
            else
            {
                BtnAdd.Visibility = Visibility.Visible;
                BtnSave.Visibility = Visibility.Collapsed;
                BtnDelete.Visibility = Visibility.Collapsed;
            }
        }
        public bool HasUnsavedChanges()
        {
            return isDirty;
        }
        private void LoadComboBoxes()
        {
            CmbCategory.ItemsSource = Core.BicycleEntities.Category.ToList();
            CmbManufactorer.ItemsSource = Core.BicycleEntities.Manufacturer.ToList();
            CmbSupplier.ItemsSource = Core.BicycleEntities.Supplier.ToList();
        }
        private void LoadProductData()
        {
            TxtId.Text = CurrentProduct.Id.ToString();
            CmbSex.SelectedIndex = CurrentProduct.Sex ? 0 : 1;
            TxtDescription.Text = CurrentProduct.Description;
            CmbCategory.SelectedValue = CurrentProduct.CategoryId;
            CmbManufactorer.SelectedValue = CurrentProduct.ManufacturerId;
            CmbSupplier.SelectedValue = CurrentProduct.SupplierId;
            TxtPrice.Text = CurrentProduct.Price.ToString();
            TxtUnit.Text = CurrentProduct.MeasuringUnit;
            TxtDiscount.Text = CurrentProduct.Discount.ToString();
            ChkIsActive.IsChecked = CurrentProduct.IsActive;
            TxtQuantity.Text = CurrentProduct.Remains.ToString();
            OldImagePath = CurrentProduct.ImageP;
        }
        private bool ValidateForm()
        {
            if (!double.TryParse(TxtPrice.Text.Replace(".", ","), out double price) || price < 0)
            {
                ShowError("Цена должна быть неотрицательным числом (разрещены сотые).");
                return false;
            }

            if (!double.TryParse(TxtQuantity.Text.Replace(".", ","), out double quantity) || quantity < 0)
            {
                ShowError("Количество не может быть отрицательным.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(TxtDiscount.Text) && (!double.TryParse(TxtDiscount.Text.Replace(".", ","), out double discount) || discount < 0 || discount > 100))
            {
                ShowError("Скидка должна быть от 0 до 100.");
                return false;
            }

            return true;
        }
        /// <summary>
        /// Изменение изображения. Открытие проводника, выбор файла изображения, сохранение в папку Images в корне проекта.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                CurrentProduct.ImageP = openFileDialog.FileName;
                ProductImage.Source = new BitmapImage(new Uri(CurrentProduct.ImageP, UriKind.Absolute));
            }
        }
        /// <summary>
        /// Добавление/изменения товара в базу данных
        /// </summary>
        /// <param name="isAdding"></param>
        private void SaveProductToDb(bool isAdding) 
        {
            if (!ValidateForm()) return;
            if (isAdding)
            {
                CurrentProduct = new Product();
                Core.BicycleEntities.Product.Add(CurrentProduct);
            }
            CurrentProduct.Description = TxtDescription.Text;
            CurrentProduct.Sex = CmbSex.SelectedIndex == 0 ? false:true;
            CurrentProduct.CategoryId = CmbCategory.SelectedValue as int? ?? 0;
            CurrentProduct.ManufacturerId = CmbManufactorer.SelectedValue as int? ?? 0;
            CurrentProduct.SupplierId = CmbSupplier.SelectedValue as int? ?? 0;
            CurrentProduct.Price = int.Parse(TxtPrice.Text.Replace(".", ","));
            CurrentProduct.Remains = int.Parse(TxtQuantity.Text.Replace(".", ","));
            CurrentProduct.MeasuringUnit = TxtUnit.Text;
            CurrentProduct.Discount = int.Parse(TxtDiscount.Text.Replace(".", ","));
            CurrentProduct.IsActive = ChkIsActive.IsChecked ?? false;
            if (TempNewImagePath != null)
            {
                if (!string.IsNullOrEmpty(OldImagePath) && OldImagePath != "picture.png")
                {
                    string oldFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", OldImagePath);
                    if (File.Exists(oldFullPath))
                    {
                        try
                        {
                            File.Delete(oldFullPath);
                        }
                        catch (Exception ex)
                        {
                            ShowError($"Ошибка сохранения: {ex.Message}");
                        }
                    }
                }
                CurrentProduct.Photo = TempNewImagePath;
            }

            try
            {
                Core.BicycleEntities.SaveChanges();
                ShowInfo("Данные успешно сохранены!");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            SaveProductToDb(true);
            isDirty = true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveProductToDb(false);
            isDirty = true;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentProduct == null) return;
            if (MessageBox.Show("Вы уверены, что хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (!string.IsNullOrEmpty(CurrentProduct.Photo))
                    {
                        string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CurrentProduct.Photo);
                        if (File.Exists(imgPath)) File.Delete(imgPath);
                    }
                    Core.BicycleEntities.Product.Remove(CurrentProduct);
                    Core.BicycleEntities.SaveChanges();
                    ShowInfo("Товар удален.");
                }
                catch (Exception ex)
                {
                    ShowError($"Ошибка удаления: {ex.Message}");
                }
            }
        }
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            CmbSex.SelectedIndex = -1;
            TxtDescription.Clear();
            TxtPrice.Clear();
            TxtQuantity.Clear();
            TxtDiscount.Clear();
            ChkIsActive.IsChecked = false;
            CmbCategory.SelectedIndex = -1;
            CmbManufactorer.SelectedIndex = -1;
            CmbSupplier.SelectedIndex = -1;
            TxtUnit.Clear();
            ProductImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            TempNewImagePath = null;
        }
    }

}

