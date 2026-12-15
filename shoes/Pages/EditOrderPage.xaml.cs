using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        private Order CurrentOrder;
        public EditOrderPage(Order order = null)
        {
            InitializeComponent();
            LoadComboBoxes();
            CurrentOrder = order;
            if (CurrentOrder != null)
            {
                LoadOrderData();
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
        private void LoadComboBoxes()
        {
            CmbStatatus.ItemsSource = Core.FootwearEntities.OrderStatus.ToList();
            CmbDeviveryPoint.ItemsSource = Core.FootwearEntities.PickupPoint.ToList();
        }       
        private void LoadOrderData()
        {
            Article.Text = CurrentOrder.Article;
            CmbStatatus.SelectedValue = CurrentOrder.Status;
            CmbDeviveryPoint.SelectedValue = CurrentOrder.PickupPoint;
            OrderDatePicker.SelectedDate = CurrentOrder.OrderedDate;
            DiliveryDatePicker.SelectedDate = CurrentOrder.DeliveryDate;
        }
        private void SaveProductToDb(bool isAdding)
        {
            if (isAdding)
            {
                CurrentOrder = new Order();
                Core.FootwearEntities.Order.Add(CurrentOrder);
            }
            CurrentOrder.OrderedDate = CurrentOrder.OrderedDate = OrderDatePicker.SelectedDate ?? DateTime.Now; 
            CurrentOrder.DeliveryDate = DiliveryDatePicker.SelectedDate ?? DateTime.Now;
            CurrentOrder.Status = CmbStatatus.SelectedValue as int? ?? 0;
            CurrentOrder.PickupPoint = CmbDeviveryPoint.SelectedValue as int? ?? 0;
            CurrentOrder.Code = CurrentOrder.Id*100 + CurrentOrder.PickupPoint1.Id*10;
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            SaveProductToDb(true);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveProductToDb(false);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentOrder == null) return;
            if (MessageBox.Show("Вы уверены, что хотите удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Core.FootwearEntities.Order.Remove(CurrentOrder);
                    Core.FootwearEntities.SaveChanges();
                    MessageBox.Show("Товар удален.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            Article.Clear();
            CmbStatatus.SelectedIndex = -1;
            CmbDeviveryPoint.SelectedIndex = -1;
            OrderDatePicker.SelectedDate = DateTime.Now;
            DiliveryDatePicker.SelectedDate = DateTime.Now;
        }
    }
}
