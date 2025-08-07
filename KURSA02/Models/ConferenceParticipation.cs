using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace KURSA02.Models
{
    public class ConferenceParticipation : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private int _personId;
        private string? _type;
        private string? _hotel;
        private DateTime? _dataPay;

        public int Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        [Required]
        public int PersonId
        {
            get => _personId;
            set
            {
                _personId = value;
                OnPropertyChanged(nameof(PersonId));
            }
        }

        public string? Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        public string? Hotel
        {
            get => _hotel;
            set
            {
                _hotel = value;
                OnPropertyChanged(nameof(Hotel));
            }
        }

        public DateTime? DataPay
        {
            get => _dataPay;
            set
            {
                _dataPay = value;
                OnPropertyChanged(nameof(DataPay));
            }
        }

        public virtual Person Person { get; set; }

        public string Error => null;

        public string this[string columnName] => null;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}