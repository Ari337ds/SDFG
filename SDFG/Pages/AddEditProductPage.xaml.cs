// AddEditProductPage.xaml.cs (исправленный под Lot)
using SDFG.Entities;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace SDFG.Pages
{
    public partial class AddEditProductPage : Page
    {
        private Entities.Lots _currentLot = null;
        private string _selectedImagePath;

        public AddEditProductPage()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        public AddEditProductPage(Entities.Lots lot)
        {
            InitializeComponent();
            _currentLot = lot;
            LoadComboBoxes();

            Title = "Редактировать лот";
            TBArt.Text = _currentLot.Model;
            TextBoxName.Text = _currentLot.Name;
            TextBoxDesc.Text = _currentLot.Description;
            ComboCategory.SelectedValue = _currentLot.Category_Id;
            ComboSuplier.SelectedValue = _currentLot.Manufacturer_Id;
            TextBoxPrice.Text = _currentLot.StartPrice.ToString("N2");
            ComboUnit.Text = _currentLot.Mileage.ToString();
            TextBoxCount.Text = _currentLot.Year.ToString();
            TextBoxDiscount.Text = _currentLot.Status;
            _selectedImagePath = _currentLot.ImageUrl;
        }

        private void LoadComboBoxes()
        {
            using (var context = new CarAuctionEntities())
            {
                var categories = context.Categories.ToList();
                ComboCategory.Items.Clear();
                ComboCategory.ItemsSource = categories;
                ComboCategory.DisplayMemberPath = "NameCategory";
                ComboCategory.SelectedValuePath = "Id_Category";

                var manufacturers = context.Manufacturers.ToList();
                ComboSuplier.ItemsSource = null;
                ComboSuplier.Items.Clear();
                ComboSuplier.ItemsSource = manufacturers;
                ComboSuplier.DisplayMemberPath = "NameManufacturer";
                ComboSuplier.SelectedValuePath = "Id_Manufacturer";
            }
        }

        private string CheckErrors()
        {
            var errorbuilder = new StringBuilder();
            if (string.IsNullOrWhiteSpace(TextBoxName.Text))
                errorbuilder.AppendLine("Наименование должно быть заполнено!");
            if (string.IsNullOrWhiteSpace(TextBoxDesc.Text))
                errorbuilder.AppendLine("Описание должно быть заполнено!");
            if (ComboSuplier.SelectedValue == null)
                errorbuilder.AppendLine("Производитель должен быть выбран!");
            if (ComboCategory.SelectedValue == null)
                errorbuilder.AppendLine("Категория должна быть выбрана!");

            decimal price = 0;
            if (decimal.TryParse(TextBoxPrice.Text, out price) == false || price <= 0)
                errorbuilder.AppendLine("Стартовая цена должна быть положительной");

            int mileage = 0;
            if (int.TryParse(ComboUnit.Text, out mileage) == false || mileage < 0)
                errorbuilder.AppendLine("Пробег должен быть целым неотрицательным числом");

            int year = 0;
            if (int.TryParse(TextBoxCount.Text, out year) == false || year < 1900 || year > DateTime.Now.Year)
                errorbuilder.AppendLine("Год выпуска должен быть от 1900 до текущего");

            if (errorbuilder.Length > 0)
                errorbuilder.Insert(0, "Устраните следующие ошибки:\n");
            return errorbuilder.ToString();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var errorMessage = CheckErrors();
            if (errorMessage.Length > 0)
            {
                MessageBox.Show(errorMessage, "Ошибка!",
                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using (var context = new CarAuctionEntities())
            {
                if (_currentLot == null)
                {
                    var newLot = new Entities.Lots
                    {
                        Name = TextBoxName.Text,
                        Description = TextBoxDesc.Text,
                        Manufacturer_Id = (int)ComboSuplier.SelectedValue,
                        Category_Id = (int)ComboCategory.SelectedValue,
                        Model = TBArt.Text,
                        Year = int.Parse(TextBoxCount.Text),
                        Mileage = int.Parse(ComboUnit.Text),
                        StartPrice = decimal.Parse(TextBoxPrice.Text),
                        Status = TextBoxDiscount.Text,
                        ImageUrl = _selectedImagePath
                    };
                    context.Lots.Add(newLot);
                    context.SaveChanges();
                    MessageBox.Show("Лот добавлен.", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _currentLot.Name = TextBoxName.Text;
                    _currentLot.Description = TextBoxDesc.Text;
                    _currentLot.Manufacturer_Id = (int)ComboSuplier.SelectedValue;
                    _currentLot.Category_Id = (int)ComboCategory.SelectedValue;
                    _currentLot.Model = TBArt.Text;
                    _currentLot.Year = int.Parse(TextBoxCount.Text);
                    _currentLot.Mileage = int.Parse(ComboUnit.Text);
                    _currentLot.StartPrice = decimal.Parse(TextBoxPrice.Text);
                    _currentLot.Status = TextBoxDiscount.Text;
                    _currentLot.ImageUrl = _selectedImagePath;
                    context.SaveChanges();
                    MessageBox.Show("Информация обновлена.", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            NavigationService.Navigate(new Pages.ProductPage());
        }

        private void BtnFoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;";
            dialog.Title = "Выберите изображение";

            if (dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
            }
        }
    }
}