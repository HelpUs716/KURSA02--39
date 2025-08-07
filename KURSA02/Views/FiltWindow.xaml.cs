using System;
using System.Collections.Generic;
using System.Linq;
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
using KURSA02.ViewModels;


namespace KURSA02.Views
{
    public partial class FiltWindow : Window
    {
        public FiltWindowViewModel ViewModel { get; set; }

        public FiltWindow()
        {
            InitializeComponent();
            ViewModel = new FiltWindowViewModel();
            DataContext = ViewModel;
        }
        public bool? ShowDialogWithResult()
        {
            return ShowDialog();
        }
        private void Button_Click_Cancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}