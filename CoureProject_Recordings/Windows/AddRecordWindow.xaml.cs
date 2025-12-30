using CoureProject_Recordings.Models;
using Microsoft.Win32;
using NReco.VideoInfo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit;
using Path = System.IO.Path;

namespace CoureProject_Recordings.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddRecordWindow.xaml
    /// </summary>
    public partial class AddRecordWindow : Window
    {
        private RecordingsContext context;
        private List<string> videos;
        public AddRecordWindow()
        {
            InitializeComponent();
            context = new RecordingsContext();
            videos = Directory.GetFiles("RecordVideos\\").ToList();

            DeviceComboBox.ItemsSource = context.Devices.ToList();
            DeviceComboBox.SelectedIndex = 0;
            UserComboBox.ItemsSource = context.Users.ToList();
            UserComboBox.SelectedIndex = 0;

            VideoComboBox.ItemsSource = videos;
            VideoComboBox.SelectedIndex = 0;
        }

        private bool checkFileds()
        {
            string errors = string.Empty;
            if(DeviceComboBox.SelectedItem == null) errors += "- Device is empty";
            if (UserComboBox.SelectedItem == null) errors += "\n- User is empty";
            if (VideoComboBox.SelectedItem == null) errors += "\n- Video is empty";
            if (StartTimePciker.Value == null) errors += "\n- Data is empty";

            if (errors != string.Empty)
            {
                System.Windows.MessageBox.Show(errors, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private void UploadVideoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "MP4 Video Files|*.mp4|All Files (*.*)|*.*";
            if (dialog.ShowDialog() == true)
            {
                string fileToCopy = dialog.FileName;
                string fileName = Path.GetFileName(fileToCopy);
                
                string recordVideosPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RecordVideos");
                string destFile = Path.Combine(recordVideosPath, fileName);
                File.Copy(fileToCopy, destFile);
                videos = Directory.GetFiles("RecordVideos\\").ToList();
                VideoComboBox.ItemsSource = videos;
            }
        }

        private void AddRecordButton_Click(object sender, RoutedEventArgs e)
        {
            if (!checkFileds()) return;
            Record newRecord = new Record()
            {
                DeviceId = (DeviceComboBox.SelectedItem as Device).Id,
                UserId = (UserComboBox.SelectedItem as User).Id,
                RecordStartTime = (DateTime)StartTimePciker.Value,
                RecordFilePath = VideoComboBox.SelectedItem as string

            };
            TimeSpan duration = new FFProbe().GetMediaInfo(newRecord.RecordFilePath).Duration;
            newRecord.RecordEndTime = newRecord.RecordStartTime + duration;

            context.Records.Add(newRecord);
            context.SaveChanges();
            this.DialogResult = true;
            this.Close();
        }
    }
}
