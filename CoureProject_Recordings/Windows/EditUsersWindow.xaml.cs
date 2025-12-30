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
    /// Логика взаимодействия для EditUsersWindow.xaml
    /// </summary>
    public partial class EditUsersWindow : Window
    {
        //База данных
        private RecordingsContext context;
        //Таблица пользователей
        private ObservableCollection<User> users;
        public EditUsersWindow()
        {
            context = new RecordingsContext();
            InitializeComponent();

            users = new ObservableCollection<User>(context.Users);
            DataGrid.ItemsSource = users;

            //Обработчик события, когда мы меняем пользователей
            ((INotifyCollectionChanged)users).CollectionChanged += OnCollectionChanged;
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            //Если мы что-то добавили в Grid, то добавляем пользователя в контекст
            if(e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach(var newUser in e.NewItems)
                {
                    context.Users.Add(newUser as User);
                }
            }
            //Если мы удалили пользователя в Grid
            if(e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach(var deleteUser in e.OldItems)
                {
                    //Удалить все записи, привязанные к этому пользователю
                    foreach(var record in context.Records)
                    {
                        if(record.UserId == ((User)deleteUser).Id)
                        {
                            context.Records.Remove(record);
                        }
                    }
                    //Удаляем пользователя
                    context.Users.Remove(deleteUser as User);
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            //Сохраняем изменения и закрываем окно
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
