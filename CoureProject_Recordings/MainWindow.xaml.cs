using CoureProject_Recordings.Models;
using CoureProject_Recordings.Windows;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CoureProject_Recordings
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private RecordingsContext context;
        public MainWindow()
        {
            context = new RecordingsContext();
            InitializeComponent();
        }

        //Обновление содержаний гридов
        public void UpdateRecordGrid(string SearchRecordFile = "")
        {
            var data =  from record in context.Records
                        join user in context.Users on record.UserId equals user.Id
                        join device in context.Devices on record.DeviceId equals device.Id
                        where record.RecordFilePath.Contains(SearchTextBox.Text)
                        select new RecordDisplay()
                        {
                            Id = record.Id,
                            DeviceName = device.DeviceName,
                            UserName = user.UserName,
                            RecordStartTime = record.RecordStartTime,
                            RecordEndTime = record.RecordEndTime,
                            RecordFilePath = record.RecordFilePath
                        };
            RecordDataGrid.ItemsSource = data.ToList();
        }
        public void UpdateDeviceGrid(string SearchDeviceName = "")
        {
            var data = from device in context.Devices
                       join manufacturer in context.Manufacturers on device.ManufacturerId equals manufacturer.Id
                       join location in context.Locations on device.LocationId equals location.Id
                       where device.DeviceName.Contains(SearchDeviceName)
                       select new DeviceDisplay()
                       {
                           Id = device.Id,
                           DeviceName = device.DeviceName,
                           ManufacturerName = manufacturer.ManufacturerName,
                           LocationName = location.LocationName,
                       };
            DeviceDataGrid.ItemsSource = data.ToList();
        }

        //Удаление Record и Device
        private void DeleteRecord_Click(object sender, RoutedEventArgs e)
        {
            if(RecordDataGrid.SelectedItem == null) return;

            RecordDisplay recordDisplay = (RecordDisplay)RecordDataGrid.SelectedItem;
            Record record = context.Records.FirstOrDefault(elem => elem.Id == recordDisplay.Id);
            context.Records.Remove(record);
            context.SaveChanges();
            UpdateRecordGrid();
        }
        private void DeleteDevice_Click(object sender, RoutedEventArgs e)
        {
            if(DeviceDataGrid.SelectedItem == null) return;

            DeviceDisplay deviceDisplay = (DeviceDisplay)DeviceDataGrid.SelectedItem;
            Device device = context.Devices.FirstOrDefault(elem => elem.Id == deviceDisplay.Id);
            foreach(Record record in context.Records)
            {
                if (record.DeviceId == deviceDisplay.Id) {context.Records.Remove(record); context.SaveChanges(); }
            }
            context.Devices.Remove(device);
            context.SaveChanges();
            UpdateDeviceGrid();
        }

        //Добавление Record и Device
        private void AddRecord_Click(object sender, RoutedEventArgs e)
        {
            AddRecordWindow window = new AddRecordWindow();
            if (window.ShowDialog() == true)
            {
                UpdateRecordGrid();
            }
        }
        private void AddDevice_Click(object sender, RoutedEventArgs e)
        {
            AddDevice window = new AddDevice();
            if(window.ShowDialog() == true)
            {
                UpdateDeviceGrid();
            }
        }

        //Редактирование Record и Device
        private void EditRecord_Click(object sender, RoutedEventArgs e)
        {
            if (RecordDataGrid.SelectedItem == null) return;
            RecordDisplay selectedRecord = (RecordDisplay)RecordDataGrid.SelectedItem;
            Record record = context.Records.FirstOrDefault(elem => elem.Id == selectedRecord.Id);
            EditRecordWindow window = new EditRecordWindow(record);
            if (window.ShowDialog() == true)
            {
                UpdateRecordGrid();
            }
        }
        private void EditDevice_Click(object sender, RoutedEventArgs e)
        {
            if (DeviceDataGrid.SelectedItem == null) return;
            DeviceDisplay deviceDisplay = (DeviceDisplay)DeviceDataGrid.SelectedItem;
            Device device = context.Devices.FirstOrDefault(elem => elem.Id == deviceDisplay.Id);

            EditDeviceWindow window = new EditDeviceWindow(device);
            if (window.ShowDialog() == true)
            {
                UpdateDeviceGrid();
            }
        }

        //Редактирование справочников (Users, Manufacturers, Locations)
        private void EditUsers_Click(object sender, RoutedEventArgs e)
        {
            EditUsersWindow window = new EditUsersWindow();
            if (window.ShowDialog() == true)
            {
                UpdateRecordGrid();
            }
        }
        private void EditManufacturers_Click(object sender, RoutedEventArgs e)
        {
            EditManufacturesWindow window = new EditManufacturesWindow();
            if(window.ShowDialog() == true)
            {
                UpdateDeviceGrid();
            }
        }
        private void EditLocations_Click(object sender, RoutedEventArgs e)
        {
            EditLocationsWindow window = new EditLocationsWindow();
            if( window.ShowDialog() == true)
            {
                UpdateDeviceGrid();
            }
        }

        //Переключение DataGrid и Toolbar для Records и Devices
        private void ShowRecordsButton_Checked(object sender, RoutedEventArgs e)
        {
            if (ShowRecordsButton.IsChecked == true)
            {
                RecordDataGrid.Visibility = Visibility.Visible;
                RecordToolBar.Visibility = Visibility.Visible;
                UpdateRecordGrid();
            }
        }
        private void ShowRecordsButton_Unchecked(object sender, RoutedEventArgs e)
        {
            if (ShowRecordsButton.IsChecked == false)
            {
                RecordDataGrid.Visibility = Visibility.Hidden;
                RecordToolBar.Visibility = Visibility.Hidden;
            }
        }

        private void ShowDevicesButton_Checked(object sender, RoutedEventArgs e)
        {
            if (ShowDevicesButton.IsChecked == true)
            {
                DeviceDataGrid.Visibility = Visibility.Visible;
                DeviceToolBar.Visibility = Visibility.Visible;
                UpdateDeviceGrid();
            }
        }

        private void ShowDevicesButton_Unchecked(object sender, RoutedEventArgs e)
        {
            if(ShowDevicesButton.IsChecked == false)
            {
                DeviceDataGrid.Visibility = Visibility.Hidden;
                DeviceToolBar.Visibility = Visibility.Hidden;
            }
        }

        //Проигравание видео Record
        private void PlayVideo_Click(object sender, RoutedEventArgs e)
        {
            if (RecordDataGrid.SelectedItem == null) return;
            RecordDisplay selectedRecord = (RecordDisplay)RecordDataGrid.SelectedItem;
            Record record = context.Records.FirstOrDefault(elem => elem.Id == selectedRecord.Id);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(record.RecordFilePath) { UseShellExecute = true });
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(RecordDataGrid.Visibility == Visibility.Visible) UpdateRecordGrid(SearchTextBox.Text);
            if (DeviceDataGrid.Visibility == Visibility.Visible) UpdateDeviceGrid(SearchTextBox.Text);
        }
    }
}