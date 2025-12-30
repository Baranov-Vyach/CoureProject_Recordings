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
    /// Логика взаимодействия для EditDeviceWindow.xaml
    /// </summary>
    public partial class EditDeviceWindow : Window
    {
        private RecordingsContext context;
        private Device editDevice;
        public EditDeviceWindow(Device device)
        {
            context = new RecordingsContext();
            InitializeComponent();
            editDevice = device;

            ManufacturerComboBox.ItemsSource = context.Manufacturers.ToList();
            ManufacturerComboBox.SelectedIndex = ManufacturerComboBox.Items.IndexOf(context.Manufacturers.FirstOrDefault(elem => elem.Id == editDevice.ManufacturerId));

            LocationComboBox.ItemsSource = context.Locations.ToList();
            LocationComboBox.SelectedIndex = LocationComboBox.Items.IndexOf(context.Locations.FirstOrDefault(elem => elem.Id == editDevice.LocationId));

            DeviceNameTextBox.Text = editDevice.DeviceName;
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

        private void SaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!checkFields()) return;

            editDevice.ManufacturerId = ((Manufacturer)ManufacturerComboBox.SelectedItem).Id;
            editDevice.LocationId = ((Location)LocationComboBox.SelectedItem).Id;
            editDevice.DeviceName = DeviceNameTextBox.Text;

            context.Devices.Update(editDevice);
            context.SaveChanges();
            this.DialogResult = true;
            this.Close();
        }
    }
}
