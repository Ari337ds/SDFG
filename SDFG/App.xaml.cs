using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SDFG
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Entities.CarAuctionEntities Context
        { get; } = new Entities.CarAuctionEntities();
        public static Entities.Users CurrentUser { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Инициализация CurrentUser
            CurrentUser = new Entities.Users (); // Или загрузка из базы данных
        }

    }
}