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
using Path = System.IO.Path;

namespace CoureProject_Recordings.Windows
{
    /// <summary>
    /// Логика взаимодействия для EditRecordWindow.xaml
    /// </summary>
    public partial class EditRecordWindow : Window
    {
        private RecordingsContext context;
        private List<string> videos;
        public Record editRecord;
        public EditRecordWindow(Record record)
        {
            InitializeComponent();
            context = new RecordingsContext();
            editRecord = record;
            videos = Directory.GetFiles("RecordVideos\\").ToList();

            DeviceComboBox.ItemsSource = context.Devices.ToList();
            DeviceComboBox.SelectedIndex = DeviceComboBox.Items.IndexOf(context.Devices.FirstOrDefault(elem => elem.Id == editRecord.DeviceId));
            UserComboBox.ItemsSource = context.Users.ToList();
            UserComboBox.SelectedIndex = UserComboBox.Items.IndexOf(context.Users.FirstOrDefault(elem => elem.Id == editRecord.UserId));

            VideoComboBox.ItemsSource = videos;
            VideoComboBox.SelectedIndex = VideoComboBox.Items.IndexOf(editRecord.RecordFilePath);

            StartTimePciker.Value = editRecord.RecordStartTime;
        }

        private bool checkFileds()
        {
            string errors = string.Empty;
            if (DeviceComboBox.SelectedItem == null) errors += "- Device is empty";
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
        private void SaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!checkFileds()) return;
            editRecord.DeviceId = (DeviceComboBox.SelectedItem as Device).Id;
            editRecord.UserId = (UserComboBox.SelectedItem as User).Id;
            editRecord.RecordStartTime = (DateTime)StartTimePciker.Value;
            editRecord.RecordFilePath = VideoComboBox.SelectedItem as string;
            TimeSpan duration = new FFProbe().GetMediaInfo(editRecord.RecordFilePath).Duration;
            editRecord.RecordEndTime = editRecord.RecordStartTime + duration;

            context.Records.Update(editRecord);
            context.SaveChanges();
            this.DialogResult = true;
            this.Close();
        }
    }
}
