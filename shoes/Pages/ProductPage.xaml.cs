using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Shapes;

namespace shoes.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private ObservableCollection<Product> Products { get; set; }
        private ObservableCollection<Supplier> Suppliers { get; set; }
        MainWindow MainWindow = Application.Current.MainWindow as MainWindow;
        public ProductPage()
        {
            InitializeComponent();
            load();
            loadMenu();
        }
        private void loadMenu()
        {
            if (Core.AuthUsers != null)
            {
                AdminMenu.Visibility = Visibility.Visible;
                if (Core.AuthUsers.RoleId == 1) { GoToAddWindow.Visibility = Visibility.Visible; GoToEditWindow.Visibility = Visibility.Visible; }
            }
            else
            {

            }
        }
        /// <summary>
        /// Загрузка данных в комбобоксы и листвью.
        /// </summary>
        private void load()
        {
            Products = new ObservableCollection<Product>(
                Core.BicycleEntities.Product.Where(a => a.IsActive).ToList());
            Suppliers = new ObservableCollection<Supplier>(
                Core.BicycleEntities.Supplier.ToList());
            Suppliers.Insert(0, new Supplier
            {
                Id = 0,
                Name = "Все поставщики"
            });
            CmbSupplier.ItemsSource = Suppliers;
            CmbSupplier.SelectedIndex = 0;
            ApplyFilters();
        }
        private void ApplyFilters()
        {
            if (Products == null)
                return;
            IEnumerable<Product> query = Products;
            if (CmbSupplier.SelectedItem is Supplier supplier && supplier.Id != 0)
            {
                query = query.Where(p => p.SupplierId == supplier.Id);
            }
            if (!string.IsNullOrWhiteSpace(Search.Text))
            {
                query = query.Where(p =>
                    p.Category != null &&
                    p.Category.Name != null &&
                    p.Category.Name.Contains(Search.Text));
            }
            switch (SortComboBox.SelectedIndex)
            {
                case 0:
                    query = query.OrderByDescending(p => p.Price);
                    break;
                case 1:
                    query = query.OrderBy(p => p.Price);
                    break;
                case 2:
                    query = query.OrderByDescending(p => p.Remains);
                    break;
                case 3:
                    query = query.OrderBy(p => p.Remains);
                    break;
                case 4:
                    query = query.OrderByDescending(p => p.Discount);
                    break;
                case 5:
                    query = query.OrderBy(p => p.Discount);
                    break;
            }
            ProductsListView.ItemsSource = query.ToList();
        }
        private void Search_SelectionChanged(object sender, RoutedEventArgs e)
        {
            ProductsListView.ItemsSource = Products.Where(a => a.Category.Name.Contains(Search.Text)).ToList();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
        private void GoToEditPage_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem != null)
            {
                MainWindow.MainFrame.NavigationService.Navigate(new EditProductPage(ProductsListView.SelectedItem as Product));
            }
        }
        private void GoToAddWindow_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.MainFrame.NavigationService.Navigate(new EditProductPage(null));
        }

        private void CmbSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
    }
}
