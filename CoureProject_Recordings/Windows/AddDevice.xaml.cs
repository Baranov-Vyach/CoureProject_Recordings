using CoureProject_Recordings.Models;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для AddDevice.xaml
    /// </summary>
    public partial class AddDevice : Window
    {
        private RecordingsContext context;
        public AddDevice()
        {
            context = new RecordingsContext();
            InitializeComponent();
            ManufacturerComboBox.ItemsSource = context.Manufacturers.ToList();
            ManufacturerComboBox.SelectedIndex = 0;
            LocationComboBox.ItemsSource = context.Locations.ToList();
            LocationComboBox.SelectedIndex = 0;
        }
        private bool checkFields()
        {
            string errors = string.Empty;
            if (string.IsNullOrWhiteSpace(DeviceNameTextBox.Text)) errors += "-Device's name is empty";
            if (ManufacturerComboBox.SelectedItem == null) errors += "\n-Manufacturer is empty";
            if (LocationComboBox.SelectedItem == null) errors += "\n-Location is empty";

            if (errors != string.Empty)
            {
                MessageBox.Show(errors, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private void AddDeviceButton_Click(object sender, RoutedEventArgs e)
        {
            if(!checkFields()) return;

            Device device = new Device()
            {
                ManufacturerId = ((Manufacturer)ManufacturerComboBox.SelectedItem).Id,
                LocationId = ((Location)LocationComboBox.SelectedItem).Id,
                DeviceName = DeviceNameTextBox.Text
            };
            context.Devices.Add(device);
            context.SaveChanges();
            this.DialogResult = true;
            this.Close();
        }
    }
}
