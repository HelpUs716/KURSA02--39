using KURSA02.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KURSA02.ViewModels
{
    public class PersonViewModel
    {
        public int Id { get; set; }
        private Person _person;

        public PersonViewModel()
        {
            _person = new Person();
        }
        public Person Person
        {
            get => _person;
            set
            {
                _person = value;
                OnPropertyChanged(nameof(Person));
            }
        }
        public string FullName
        {
            get => $"{Person.LastName} {Person.FirstName} {Person.MiddleName}";
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    var parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 3)
                    {
                        Person.LastName = parts[0];
                        Person.FirstName = parts[1];
                        Person.MiddleName = parts[2];
                    }
                    else if (parts.Length == 2)
                    {
                        Person.LastName = parts[0];
                        Person.FirstName = parts[1];
                        Person.MiddleName = null;
                    }
                    else if (parts.Length == 1)
                    {
                        Person.LastName = parts[0];
                        Person.FirstName = null;
                        Person.MiddleName = null;
                    }
                    else
                    {
                        Person.LastName = null;
                        Person.FirstName = null;
                        Person.MiddleName = null;
                    }
                }
                else
                {
                    Person.LastName = null;
                    Person.FirstName = null;
                    Person.MiddleName = null;
                }

                OnPropertyChanged(nameof(FullName));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
