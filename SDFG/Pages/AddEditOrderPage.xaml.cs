using SDFG.Entities;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace SDFG.Pages
{
    public partial class AddEditOrderPage : Page
    {
        private Auctions _currentAuction = null;

        public AddEditOrderPage()
        {
            InitializeComponent();
            LoadLots();
        }

        public AddEditOrderPage(Auctions auction)
        {
            InitializeComponent();
            _currentAuction = auction;
            LoadLots();

            DPStartDate.SelectedDate = _currentAuction.StartDate;
            DPEndDate.SelectedDate = _currentAuction.EndDate;
            CBStatus.Text = _currentAuction.Status;

            if (_currentAuction.Lots != null)
                CBLot.SelectedValue = _currentAuction.Lots.Id_Lot;
        }

        private void LoadLots()
        {
            using (var context = new CarAuctionEntities())
            {
                var lots = context.Lots.ToList();

                if (_currentAuction != null &&
                    !lots.Any(l => l.Id_Lot == _currentAuction.Lot_Id))
                {
                    var currentLot = context.Lots.Find(_currentAuction.Lot_Id);
                    if (currentLot != null)
                        lots.Add(currentLot);
                }

                CBLot.ItemsSource = lots.OrderBy(l => l.Name).ToList();
                CBLot.DisplayMemberPath = "Name";
                CBLot.SelectedValuePath = "Id_Lot";
            }
        }

        private string CheckErrors()
        {
            var errors = new StringBuilder();

            if (DPStartDate.SelectedDate == null)
                errors.AppendLine("Укажите дату начала аукциона.");

            if (DPEndDate.SelectedDate == null)
                errors.AppendLine("Укажите дату окончания аукциона.");

            if (DPStartDate.SelectedDate != null &&
                DPEndDate.SelectedDate != null &&
                DPEndDate.SelectedDate <= DPStartDate.SelectedDate)
            {
                errors.AppendLine("Дата окончания должна быть позже даты начала.");
            }

            if (string.IsNullOrEmpty(CBStatus.Text))
                errors.AppendLine("Укажите статус аукциона.");

            if (CBLot.SelectedValue == null)
                errors.AppendLine("Выберите лот для аукциона.");

            if (errors.Length > 0)
                errors.Insert(0, "Исправьте следующие ошибки:\n");

            return errors.ToString();
        }

        private void SaveBTN(object sender, RoutedEventArgs e)
        {
            var errorMessage = CheckErrors();
            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Ошибка!",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using (var context = new CarAuctionEntities())
            {
                int selectedLotId = (int)CBLot.SelectedValue;

                if (_currentAuction == null)
                {
                    // Проверка: один лот = один аукцион
                    var existingAuction = context.Auctions
                        .FirstOrDefault(a => a.Lot_Id == selectedLotId);

                    if (existingAuction != null)
                    {
                        MessageBox.Show(
                            "Для выбранного лота уже существует аукцион.",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    var newAuction = new Auctions
                    {
                        Lot_Id = selectedLotId,
                        StartDate = DPStartDate.SelectedDate.Value,
                        EndDate = DPEndDate.SelectedDate.Value,
                        Status = CBStatus.Text
                    }; context.Auctions.Add(newAuction);
                    context.SaveChanges();

                    MessageBox.Show("Аукцион успешно создан.",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    var auction = context.Auctions
                        .FirstOrDefault(a => a.Id_Auction == _currentAuction.Id_Auction);

                    if (auction == null) return;

                    auction.StartDate = DPStartDate.SelectedDate.Value;
                    auction.EndDate = DPEndDate.SelectedDate.Value;
                    auction.Status = CBStatus.Text;

                    if (auction.Lot_Id != selectedLotId)
                    {
                        var conflict = context.Auctions.Any(a =>
                            a.Lot_Id == selectedLotId &&
                            a.Id_Auction != auction.Id_Auction);

                        if (conflict)
                        {
                            MessageBox.Show(
                                "Этот лот уже используется в другом аукционе.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                            return;
                        }

                        auction.Lot_Id = selectedLotId;
                    }

                    context.SaveChanges();

                    MessageBox.Show("Аукцион обновлён.",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                NavigationService.Navigate(new OrderPage());
            }
        }
    }
}