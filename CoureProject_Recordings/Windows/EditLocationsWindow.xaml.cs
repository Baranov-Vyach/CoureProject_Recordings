using CoureProject_Recordings.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CoureProject_Recordings.Windows
{
    /// <summary>
    /// Логика взаимодействия для EditLocationsWindow.xaml
    /// </summary>
    public partial class EditLocationsWindow : Window
    {
        private RecordingsContext context;
        private ObservableCollection<Location> locations;
        public EditLocationsWindow()
        {
            context = new RecordingsContext();
            InitializeComponent();

            locations = new ObservableCollection<Location>(context.Locations);
            DataGrid.ItemsSource = locations;

            ((INotifyCollectionChanged)locations).CollectionChanged += OnCollectionChanged;
        }
        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (var newLoc in e.NewItems)
                {
                    context.Locations.Add(newLoc as Location);
                }
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (var deleteLoc in e.OldItems)
                {
                    foreach (var device in context.Devices)
                    {
                        if (device.LocationId == ((Location)deleteLoc).Id)
                        {
                            context.Devices.Remove(device);
                        }
                    }
                    context.Locations.Remove((Location)deleteLoc);
                }
            }
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            context.SaveChanges();
            this.DialogResult = true;
            this.Close();
        }

        private void DataGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                e.Handled = true;
            }
        }
    }
}
