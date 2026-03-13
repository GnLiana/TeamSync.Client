using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TeamSync.Client.Network;
using TeamSync.Shared.Models;
using TeamSync.Shared.Services;
using TeamSync.Shared.Services;
using System.Linq;


namespace TeamSync.Client
{
    public partial class MainWindow : Window
    {
        private User _currentUser;
        private TcpChatClient _client;
        private AuthService _authService;
        private MessageService _messageService;
        private User _selectedUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _authService = new AuthService();
            _messageService = new MessageService();

            CurrentUserText.Text = $"{user.Nickname} (@{user.Username})";

            LoadUsers();
            ConnectToServer();
        }

        private void LoadUsers()
        {
            var users = new List<User>();

            var user1 = new User();
            user1.Id = 2;
            user1.Username = "mary";
            user1.Nickname = "мери";
            user1.IsOnline = true;
            users.Add(user1);

            var user2 = new User();
            user2.Id = 3;
            user2.Username = "pip";
            user2.Nickname = "пип";
            user2.IsOnline = false;
            users.Add(user2);

            var user3 = new User();
            user3.Id = 4;
            user3.Username = "charlie";
            user3.Nickname = "чарли";
            user3.IsOnline = true;
            users.Add(user3);

            UsersListBox.ItemsSource = users;
        }

        private async void ConnectToServer()
        {
            try
            {
                _client = new TcpChatClient();

                _client.MessageReceived += OnMessageReceived;

                await _client.ConnectAsync();

                StatusText.Text = "В сети";
                StatusText.Foreground = System.Windows.Media.Brushes.LightGreen;
                SendButton.IsEnabled = true;    
                AttachButton.IsEnabled = true;

                await _client.SendMessageAsync($"USER:{_currentUser.Id}:{_currentUser.Nickname}");

                MessagesListBox.Items.Add("Подключено к серверу!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к серверу: {ex.Message}");
                StatusText.Text = "Нет подключения";
            }
        }

        private void OnMessageReceived(string message)
        {
            Dispatcher.Invoke(() =>
            {
                if (message.StartsWith("FILE:"))
                {
                    string[] parts = message.Split(new[] { ':' }, 4);
                    if (parts.Length >= 4)
                    {
                        string fileName = parts[1];
                        string fileSize = parts[2];
                        string base64Data = parts[3];

                        var result = MessageBox.Show(
                            $"Получен файл: {fileName}\nРазмер: {fileSize} байт\n\nСохранить файл?",
                            "Входящий файл",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            var saveDialog = new Microsoft.Win32.SaveFileDialog();
                            saveDialog.FileName = fileName;

                            if (saveDialog.ShowDialog() == true)
                            {
                                try
                                {
                                    byte[] fileBytes = Convert.FromBase64String(base64Data);
                                    System.IO.File.WriteAllBytes(saveDialog.FileName, fileBytes);
                                    MessagesListBox.Items.Add($"Файл сохранен: {fileName}");
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}");
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (_selectedUser != null)
                    {
                        var msg1 = new Message
                        {
                            SenderId = _selectedUser.Id,
                            ReceiverId = _currentUser.Id,
                            Content = message,
                            Timestamp = DateTime.Now,
                            IsDelivered = true,
                            IsRead = false
                        };
                        _messageService.SaveMessage(msg1);
                    }

                    MessagesListBox.Items.Add($"Собеседник: {message}");
                }
            });
        }

        private void UsersListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (UsersListBox.SelectedItem is User selectedUser)
            {
                _selectedUser = selectedUser;
                SendButton.IsEnabled = true;
                AttachButton.IsEnabled = true;
                MessagesListBox.Items.Clear();

                var history = _messageService.GetChatHistory(_currentUser.Id, selectedUser.Id);
                foreach (var msg in history)
                {
                    string senderName = msg.SenderId == _currentUser.Id ? "Вы" : selectedUser.Nickname;
                    MessagesListBox.Items.Add($"[{msg.Timestamp:HH:mm}] {senderName}: {msg.Content}");
                }

                MessagesListBox.Items.Add($"--- Чат с {selectedUser.Nickname} ---");
            }
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите собеседника!");
                return;
            }

            if (!string.IsNullOrWhiteSpace(MessageTextBox.Text) && _client != null)
            {
                string messageText = MessageTextBox.Text;

                var msg2 = new Message
                {
                    SenderId = _currentUser.Id,
                    ReceiverId = _selectedUser.Id,
                    Content = messageText,
                    Timestamp = DateTime.Now,
                    IsDelivered = false,
                    IsRead = false
                };

                _messageService.SaveMessage(msg2);

                MessagesListBox.Items.Add($"[{DateTime.Now:HH:mm}] Вы: {messageText}");

                await _client.SendMessageAsync(messageText);

                MessageTextBox.Clear();
            }
        }

        private async void AttachButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите собеседника!");
                return;
            }

            if (_client == null)  
            {
                MessageBox.Show("Нет подключения к серверу!");
                return;
            }

            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Title = "Выберите файл для отправки";
            dialog.Filter = "Все файлы (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string filePath = dialog.FileName;
                    string fileName = System.IO.Path.GetFileName(filePath);
                    long fileSize = new System.IO.FileInfo(filePath).Length;

                    MessagesListBox.Items.Add($"Отправка файла: {fileName} ({(fileSize / 1024)} КБ)...");

                    byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                    string fileBase64 = Convert.ToBase64String(fileBytes);

                    string fileMessage = $"FILE:{fileName}:{fileSize}:{fileBase64}";

                    await _client.SendMessageAsync(fileMessage);

                    MessagesListBox.Items.Add($"Файл {fileName} отправлен!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при отправке файла: {ex.Message}");
                }
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _client?.Disconnect();
            _authService.Logout(_currentUser.Id);

            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _client?.Disconnect();
            _authService.Logout(_currentUser.Id);
        }
    }
}