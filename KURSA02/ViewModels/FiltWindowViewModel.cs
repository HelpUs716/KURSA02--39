using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace KURSA02.ViewModels
{
    public class FiltWindowViewModel : INotifyPropertyChanged
    {
        private DateTime? _startDate;
        private DateTime? _endDate;
        private string _cityFilter = "";
        private string _hotelFilter = "";

        public string HotelFilter
        {
            get => _hotelFilter;
            set
            {
                _hotelFilter = value;
                OnPropertyChanged();
            }
        }
        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }
        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
            }
        }
        public string CityFilter
        {
            get => _cityFilter;
            set
            {
                _cityFilter = value;
                OnPropertyChanged();
            }
        }
        public ICommand ApplyCommand { get; }
        public ICommand ClearCommand { get; }

        public bool? DialogResult { get; private set; }

        public FiltWindowViewModel()
        {
            ApplyCommand = new RelayCommand(_ =>
            {
                if (StartDate > EndDate)
                {
                    System.Windows.MessageBox.Show("Начальная дата не может быть позже конечной.");
                    return;
                }

                DialogResult = true;
            });
            ClearCommand = new RelayCommand(_ =>
            {
                StartDate = null;
                EndDate = null;
                CityFilter = "";
                DialogResult = true;
            });
        }
        public List<string> HotelOptions { get; } = new List<string>
        {
            "", "Нужно", "Не нужно"
        };
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
