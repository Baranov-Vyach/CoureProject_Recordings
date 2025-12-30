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
    /// Логика взаимодействия для EditManufacturesWindow.xaml
    /// </summary>
    public partial class EditManufacturesWindow : Window
    {
        private RecordingsContext context;
        private ObservableCollection<Manufacturer> manufacturers;
        public EditManufacturesWindow()
        {
            context = new RecordingsContext();
            InitializeComponent();

            manufacturers = new ObservableCollection<Manufacturer>(context.Manufacturers);
            DataGrid.ItemsSource = manufacturers;

            ((INotifyCollectionChanged)manufacturers).CollectionChanged += OnCollectionChanged;
        }
        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (var newManuf in e.NewItems)
                {
                    context.Manufacturers.Add(newManuf as Manufacturer);
                }
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (var deleteManuf in e.OldItems)
                {
                    foreach (var device in context.Devices)
                    {
                        if (device.ManufacturerId == ((Manufacturer)deleteManuf).Id)
                        {
                            context.Devices.Remove(device);
                        }
                    }
                    context.Manufacturers.Remove(deleteManuf as Manufacturer);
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
