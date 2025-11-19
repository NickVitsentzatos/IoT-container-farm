using ContainerFarmsApp.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace ContainerFarmsApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SecurityPage : ContentPage
    {
        private const string SECURITY_BUZZER_DESIRED_PROPERTY = "securityBuzzer";


        public SecurityPage()
        {
            InitializeComponent();
            BindingContext = new SecurityViewModel(App.MainViewModel.SelectedContainer.SecuritySubsystem) { Navigation = App.MainViewModel.Navigation };
            Title = App.MainViewModel.SelectedContainer.Name + "'s Security Subsystem";
        }

        private async void Switch_Toggled(object sender, ToggledEventArgs e)
        {
            Switch mySwitch = sender as Switch;
            await App.MainViewModel.UpdateDeviceTwinDesiredProperty(SECURITY_BUZZER_DESIRED_PROPERTY, mySwitch.IsToggled.ToString().ToLower());
        }
    }
}