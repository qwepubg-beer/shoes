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
        private void load()
        {
            Products = new ObservableCollection<Product>(Core.BicycleEntities.Product.Where(a => a.IsActive).ToList());
            ProductsListView.ItemsSource = Products;
            Suppliers = new ObservableCollection<Supplier> (Core.BicycleEntities.Supplier.ToList());
            CmbSupplier.ItemsSource = Suppliers;
        }
        private void DiscountProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbSupplier.SelectedItem != null)
            {
                ProductsListView.ItemsSource = Core
            }
        }

        private void Search_SelectionChanged(object sender, RoutedEventArgs e)
        {
            ProductsListView.ItemsSource = Products.Where(a => a.Category.Name.Contains(Search.Text)).ToList();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortComboBox.SelectedItem != null)
            {
                switch (SortComboBox.SelectedIndex)
                {
                    case 0: ProductsListView.ItemsSource = Products.OrderByDescending(a => a.Price).ToList(); break;
                    case 1: ProductsListView.ItemsSource = Products.OrderBy(a => a.Price).ToList(); break;
                    case 2: ProductsListView.ItemsSource = Products.OrderByDescending(a => a.Remains).ToList(); break;
                    case 3: ProductsListView.ItemsSource = Products.OrderBy(a => a.Remains).ToList(); break;
                    case 4: ProductsListView.ItemsSource = Products.OrderByDescending(a => a.Discount).ToList(); break;
                    case 5: ProductsListView.ItemsSource = Products.OrderBy(a => a.Discount).ToList(); break;
                }
            }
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
    }
}
