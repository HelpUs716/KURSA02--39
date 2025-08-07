using KURSA02.Models;
using KURSA02.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace KURSA02.Converteres
{
    public class PersonIDToFIO : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            using (DatabaseContext db = new DatabaseContext())
            {
                int id = (int)value;
                Person person = db.People.FirstOrDefault(p => p.Id == id)!;
                return person.LastName + " " + person.FirstName + " " + person.MiddleName;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
