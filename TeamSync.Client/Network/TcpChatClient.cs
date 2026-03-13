using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TeamSync.Client.Network
{
    public class TcpChatClient
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private bool _isConnected;
        private readonly string _serverIp;
        private readonly int _serverPort;

        public event Action<string> MessageReceived;

        public TcpChatClient(string serverIp = "127.0.0.1", int serverPort = 8888)
        {
            _serverIp = serverIp;
            _serverPort = serverPort;
        }

        public async Task ConnectAsync()
        {
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(_serverIp, _serverPort);
                _stream = _client.GetStream();
                _isConnected = true;

                Console.WriteLine("Подключено к серверу!");

                _ = Task.Run(ListenForMessagesAsync);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения: {ex.Message}");
                throw;
            }
        }

        public async Task SendMessageAsync(string message)
        {
            if (!_isConnected)
                throw new InvalidOperationException("Клиент не подключен к серверу");

            byte[] data = Encoding.UTF8.GetBytes(message);
            await _stream.WriteAsync(data, 0, data.Length);
        }

        private async Task ListenForMessagesAsync()
        {
            byte[] buffer = new byte[1024 * 1024]; 

            try
            {
                while (_isConnected)
                {
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);

                    if (bytesRead == 0)
                    {
                        _isConnected = false;
                        break;
                    }

                    string receivedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"Получено: {receivedMessage.Substring(0, Math.Min(50, receivedMessage.Length))}...");

                    MessageReceived?.Invoke(receivedMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                _isConnected = false;
            }
        }

        public void Disconnect()
        {
            _isConnected = false;
            _stream?.Close();
            _client?.Close();
        }
    }
}