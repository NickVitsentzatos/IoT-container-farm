using Xamarin.Essentials;

namespace ContainerFarmsApp.Utilities
{
    /// <summary>
    /// Contains logic for validating that the application
    /// is connected to the internet.
    /// </summary>
    public class NetworkConnectivity
    {
        public NetworkConnectivity()
        {
            if (Connectivity.NetworkAccess == NetworkAccess.None)
                CloseApplication();

            Connectivity.ConnectivityChanged += OnConnectivityChanged;
        }

        /// <summary>
        /// Event listener for when the network status changes.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="eventArgs">The event args.</param>
        private static void OnConnectivityChanged(object sender, ConnectivityChangedEventArgs eventArgs)
        {
            if (eventArgs.NetworkAccess != NetworkAccess.None)
                return;

            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }

        /// <summary>
        /// Displays an alert and closes the application.
        /// </summary>
        private static async void CloseApplication()
        {
            await Globals.MessageService.ShowAlert("You are not connected to the internet." +
                                                   "Please connect to the internet before using this app.");
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }
    }
}