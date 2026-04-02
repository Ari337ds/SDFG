// ProductPage.xaml.cs (исправленный под Lots)
using SDFG.Entities;
using System;
using System.Collections.Generic;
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
using SDFG.Pages;
namespace SDFG.Pages
{
    public partial class ProductPage : Page
    {
        public ProductPage()
        {
            InitializeComponent();
            var currentUser = App.CurrentUser;
            UsernameLabel.Text = $"Добро пожаловать! {currentUser.FIO}";
            DataContext = this;

            using (var context = new CarAuctionEntities())
            {
                LviewProduct.ItemsSource = context.Lots.Include("Manufacturers").Include("Categories").ToList();
            }

            ComboSortBy.SelectedIndex = 0;
            ComboSortSuplier.SelectedIndex = 0;
            UpdateProduct();
        }

        private void UpdateProduct()
        {
            using (var context = new CarAuctionEntities())
            {
                var lots = context.Lots.Include("Manufacturers").Include("Categories").ToList();

                // Сортировка по году (вместо количества на складе)
                if (ComboSortBy.SelectedIndex == 0)
                    lots = lots.OrderBy(p => p.Year).ToList();
                else
                    lots = lots.OrderByDescending(p => p.Year).ToList();

                // Фильтрация по производителю (вместо поставщика)
                if (ComboSortSuplier.SelectedIndex == 0)
                { }
                else if (ComboSortSuplier.SelectedIndex == 1)
                    lots = lots.Where(p => p.Manufacturers.NameManufacturer == "Toyota").ToList();
                else if (ComboSortSuplier.SelectedIndex == 2)
                    lots = lots.Where(p => p.Manufacturers.NameManufacturer.ToLower() == "BMW".ToLower()).ToList();

                // Поиск по названию лота
                lots = lots.Where(p => p.Name.ToLower().Contains(TBoxSearch.Text.ToLower())).ToList();

                LviewProduct.ItemsSource = lots;
            }
        }

        private void ComboSortBy_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateProduct();
        private void ComboSortCount_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateProduct();
        private void ComboSortSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateProduct();
        private void TBoxSearch_SelectionChanged(object sender, RoutedEventArgs e) => UpdateProduct();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.AddEditProductPage());
        }

        private void BtnOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.OrderPage());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateProduct();
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue && this.Visibility == Visibility.Visible)
            {
                using (var context = new CarAuctionEntities())
                {
                    var freshLots = context.Lots.Include("Manufacturers").Include("Categories").ToList();
                    LviewProduct.ItemsSource = freshLots;
                }
                UpdateProduct();
            }
        }

        private void Edid_Click(object sender, RoutedEventArgs e)
        {
            var currentLot = (sender as Button).DataContext as Entities.Lots;
            NavigationService.Navigate(new Pages.AddEditProductPage(currentLot));
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            var currentLot = (sender as Button)?.DataContext as Entities.Lots;
            if (currentLot == null) return;

            using (var context = new CarAuctionEntities())
            {
                // Проверка, есть ли аукцион с этим лотом и существуют ли ставки
                var auction = context.Auctions.FirstOrDefault(a => a.Lot_Id == currentLot.Id_Lot);
                bool hasBids = auction != null && context.Bids.Any(b => b.Auction_Id == auction.Id_Auction);

                if (hasBids)
                {
                    MessageBox.Show("Данный лот участвует в аукционе, на который уже сделаны ставки, и не может быть удалён.",
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверка, что лот не участвует в активном аукционе
                if (auction != null && auction.Status == "Активен")
                {
                    MessageBox.Show("Невозможно удалить лот, участвующий в активном аукционе.",
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"Вы уверены, что хотите удалить лот '{currentLot.Name}'?",
                                     "Подтверждение удаления", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    context.Lots.Remove(currentLot);
                    context.SaveChanges();
                    UpdateProduct();
                }
            }
        }

        private void Page_Loaded_2(object sender, RoutedEventArgs e)
        {
            UpdateProduct();

            if (App.CurrentUser != null && App.CurrentUser.Roles != null)
            {
                if (App.CurrentUser.Roles.Name_Role == "Пользователь" || App.CurrentUser.Roles.Name_Role == "Гость")
                {
                    ComboSortBy.Visibility = Visibility.Collapsed;
                    ComboSortSuplier.Visibility = Visibility.Collapsed;
                    TBoxSearch.Visibility = Visibility.Collapsed;
                    BtnAdd.Visibility = Visibility.Collapsed;
                    BtnOrder.Visibility = Visibility.Collapsed;
                }
                else if (App.CurrentUser.Roles.Name_Role == "Менеджер")
                {
                    ComboSortBy.Visibility = Visibility.Visible;
                    ComboSortSuplier.Visibility = Visibility.Visible;
                    TBoxSearch.Visibility = Visibility.Visible;
                    BtnAdd.Visibility = Visibility.Collapsed;
                    BtnOrder.Visibility = Visibility.Visible;
                }
                else
                {
                    ComboSortBy.Visibility = Visibility.Visible;
                    ComboSortSuplier.Visibility = Visibility.Visible;
                    TBoxSearch.Visibility = Visibility.Visible;
                    BtnAdd.Visibility = Visibility.Visible;
                    BtnOrder.Visibility = Visibility.Visible;
                }
            }
            else
            {
                ComboSortBy.Visibility = Visibility.Collapsed;
                ComboSortSuplier.Visibility = Visibility.Collapsed;
                TBoxSearch.Visibility = Visibility.Collapsed;
                BtnAdd.Visibility = Visibility.Collapsed;
                BtnOrder.Visibility = Visibility.Collapsed;
            }
        }
    }
}