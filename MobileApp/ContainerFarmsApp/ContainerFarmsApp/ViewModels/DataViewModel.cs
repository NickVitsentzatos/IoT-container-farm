using System.Collections.Generic;
using ContainerFarmsApp.Repos;
using Microcharts;

namespace ContainerFarmsApp.ViewModels
{
    /// <summary>
    /// The view model for the subsystem data page.
    /// </summary>
    public class DataViewModel : ViewModel
    {
        private LineChart _chart;
        private string _title;

        #region Properties

        public LineChart Chart
        {
            get => _chart;
            set
            {
                if (_chart == value)
                    return;

                _chart = value;
                OnPropertyChanged();
            }
        }

        public string Title
        {
            get => _title;
            set
            {
                if (_title == value)
                    return;

                _title = value;
                OnPropertyChanged();
            }
        }

        #endregion

        public DataViewModel(List<float> data1, string title)
        {
            Title = title;
            Chart = ChartsRepo.GetLineChart(data1);
        }

        public DataViewModel(List<float> data1, List<float> data2, string title)
        {
            Title = title;
            Chart = ChartsRepo.GetMultiLineChart(data1, data2);
        }
    }
}
