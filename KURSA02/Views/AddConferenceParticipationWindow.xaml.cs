using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using KURSA02.Models;
using KURSA02.Services;
using KURSA02.ViewModels;

namespace KURSA02.Views
{
    public partial class AddConferenceParticipationWindow : Window
    {
        public ConferenceParticipation ConferenceParticipation { get; set; }
        private readonly Repository _repository = new();

        public AddConferenceParticipationWindow(ConferenceParticipation conf)
        {
            InitializeComponent();

            ConferenceParticipation = conf;

            DataContext = ConferenceParticipation;
            LoadPersonsAsync();
        }
        private async void LoadPersonsAsync()
        {
            try
            {
                var persons = await _repository.GetAllPeopleAsync();
                Participants.ItemsSource = persons;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки участников: {ex.Message}");
            }
        }
        private void Button_Click_Save(object sender, RoutedEventArgs e)
        {
            //if (Participants.SelectedItem == null)
            //{
            //    MessageBox.Show("Выберите участника!");
            //    return;
            //}
            //var selectedPerson = Participants.SelectedItem as Person;
            //ConferenceParticipation.PersonId = selectedPerson.Id;
            //ConferenceParticipation.Person = selectedPerson;



            DialogResult = true;
        }
        private void Button_Click_Cancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}