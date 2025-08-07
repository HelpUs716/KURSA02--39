using KURSA02.Models;
using KURSA02.Services;
using KURSA02.ViewModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KURSA02.Views
{
    public partial class AddPersonWindow : Window
    {
        public Person Person { get; set; }
        public AddPersonWindow(Person person)
        {
            InitializeComponent();
            Person = person;
            DataContext = Person;
        }

        private void Button_Click_Save(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Button_Click_Cancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}