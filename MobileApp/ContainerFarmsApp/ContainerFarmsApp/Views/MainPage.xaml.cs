using Xamarin.Forms;

namespace ContainerFarmsApp.Views
{

    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = App.MainViewModel;
            App.MainViewModel.Navigation = Navigation;
        }

        protected override void OnAppearing()
        {
            App.MainViewModel.Navigation = Navigation;
            base.OnAppearing();
        }
    }
}
