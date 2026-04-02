// OrderPage.xaml.cs (исправленный под Auctions)
using SDFG.Entities;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace SDFG.Pages
{
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();
            var currentUser = App.CurrentUser;
            UsernameLabel.Text = $"Добро пожаловать! {currentUser.FIO}";
            DataContext = this;

            using (var context = new CarAuctionEntities())
            {
                var auctions = context.Auctions.Include("Lot").Include("Lot.Manufacturer").Include("Lot.Category").ToList();
                LviewOrderProduct.ItemsSource = auctions;
            }
        }

        private void UpdateOrder()
        {
            try
            {
                using (var context = new CarAuctionEntities())
                {
                    var auctions = context.Auctions.Include("Lot").Include("Lot.Manufacturer").Include("Lot.Category").ToList();
                    LviewOrderProduct.ItemsSource = auctions;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении списка аукционов:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnOrderAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.AddEditOrderPage());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateOrder();
            if (App.CurrentUser != null && App.CurrentUser.Roles != null)
            {
                if (App.CurrentUser.Roles.Name_Role == "Менеджер")
                {
                    BtnOrderAdd.Visibility = Visibility.Collapsed;
                }
                else
                {
                    BtnOrderAdd.Visibility = Visibility.Visible;
                }
            }
        }

        private void DelOrder_Click(object sender, RoutedEventArgs e)
        {
            var currentAuction = (sender as Button)?.DataContext as Entities.Auctions;
            if (currentAuction != null &&
                MessageBox.Show($"Вы уверены, что хотите удалить аукцион № {currentAuction.Id_Auction}?",
                               "Подтверждение удаления", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var context = new CarAuctionEntities())
                {
                    var auction = context.Auctions.Find(currentAuction.Id_Auction);
                    if (auction != null)
                    {
                        context.Auctions.Remove(auction);
                        context.SaveChanges();
                    }
                }
                UpdateOrder();
            }
        }

        private void EditOrder(object sender, RoutedEventArgs e)
        {
            var currentAuction = (sender as Button).DataContext as Entities.Auctions;
            NavigationService.Navigate(new Pages.AddEditOrderPage(currentAuction));
        }
    }
}