using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace ContainerFarmsApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ContainersCollectionPage : ContentPage
    {
        public ContainersCollectionPage()
        {
            InitializeComponent();
            BindingContext = App.MainViewModel;
            App.MainViewModel.Navigation = Navigation;
        }
    }
}