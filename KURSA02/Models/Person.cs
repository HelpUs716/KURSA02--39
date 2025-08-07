using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace KURSA02.Models
{
    public class Person : INotifyPropertyChanged, IDataErrorInfo
    {
        
        private string? _lastName;
        private string? _firstName;
        private string? _middleName;
        private string? _email;
        private string? _city;
        public int Id { get; set; }

        public string? FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged(nameof(FirstName));
            }
        }

        public string? LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged(nameof(LastName));
            }
        }
        public string? MiddleName
        {
            get => _middleName;
            set
            {
                _middleName = value;
                OnPropertyChanged();
            }
        }

        public string? Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }
        public string? City
        {
            get => _city;
            set
            {
                if (_city != value)
                {
                    _city = value;
                    OnPropertyChanged(nameof(City));
                }
            }
        }
        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string error = null;

                switch (columnName)
                {
                    case nameof(LastName):
                        if (string.IsNullOrWhiteSpace(LastName))
                        {
                            error = "Фамилия обязательна";
                        }
                        else if (!IsValidLastName(LastName))
                        {
                            error = "Некоректная фамилия";
                        }
                        break;
                    case nameof(MiddleName):
                        if (string.IsNullOrWhiteSpace(MiddleName))
                        {
                            error = "Фамилия обязательна";
                        }
                        else if (!IsValidLastName(MiddleName))
                        {
                            error = "Некоректная фамилия";
                        }
                        break;
                    case nameof(FirstName):
                        if (string.IsNullOrWhiteSpace(FirstName))
                        {
                            error = "Фамилия обязательна";
                        }
                        else if (!IsValidLastName(FirstName))
                        {
                            error = "Некоректная фамилия";
                        }
                        break;
                    case nameof(Email):
                        if (string.IsNullOrWhiteSpace(Email))
                        {
                            error = "Email обязателен";
                        }
                        else if (!IsValidEmail(Email))
                        {
                            error = "Некорректный адрес электронной почты";
                        }
                        break;
                    case nameof(City):
                        if (string.IsNullOrWhiteSpace(City))
                        {
                            error = "Город обязателен";
                        }
                        else if(!IsValidLastName(City))
                        {
                            error = "Некорректный город";
                        }
                        break;
                }
                return error;
            }
        }
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            Regex regex = new Regex(pattern);
            return Regex.IsMatch(email, pattern);

        }
   
        private bool IsValidLastName(string LastName)
        {
            string pattern = @"^[a-zA-Zа-яА-ЯёЁ]+(?:[-\s][a-zA-Zа-яА-ЯёЁ]+)*$";
            Regex regex = new Regex(pattern);
            return Regex.IsMatch(LastName, pattern);

        }

        public virtual ICollection<ConferenceParticipation> Participations { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}