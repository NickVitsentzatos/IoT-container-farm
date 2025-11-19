using ContainerFarmsApp.ViewModels;
using ContainerFarmsApp.Views;
using System;
using ContainerFarmsApp.Utilities;
using Xamarin.Forms;

namespace ContainerFarmsApp
{
  public partial class App : Application
  {
        public static MainViewModel MainViewModel { get; set; } = new MainViewModel();

        public App()
        {
            DependencyService.Register<IMessageService, MessageService>();
            Globals.MessageService = DependencyService.Get<IMessageService>();

            InitializeComponent();

            MainPage = new NavigationPage(new MainPage());
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
