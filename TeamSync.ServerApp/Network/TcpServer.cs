using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TeamSync.ServerApp.Network
{
    public class TcpServer
    {
        private TcpListener _listener;
        private bool _isRunning;
        private readonly int _port;
        private List<ClientInfo> _clients;

        public TcpServer(int port = 8888)
        {
            _port = port;
            _clients = new List<ClientInfo>();
        }

        public async Task StartAsync()
        {
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();
            _isRunning = true;

            Console.WriteLine($"Сервер запущен на порту {_port}");
            Console.WriteLine("Ожидание подключений...");

            while (_isRunning)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClientAsync(client));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            string clientId = Guid.NewGuid().ToString();
            var clientInfo = new ClientInfo { Id = clientId, TcpClient = client };
            _clients.Add(clientInfo);

            Console.WriteLine($"Клиент {clientId} подключился. Всего клиентов: {_clients.Count}");

            try
            {
                using (client)
                using (var stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024 * 1024];

                    while (client.Connected)
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                        if (bytesRead == 0)
                            break;

                        string receivedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                        if (receivedMessage.StartsWith("USER:"))
                        {
                            string[] parts = receivedMessage.Split(':');
                            if (parts.Length >= 3)
                            {
                                clientInfo.UserId = parts[1];
                                clientInfo.UserName = parts[2];
                                Console.WriteLine($"Клиент {clientId} - пользователь: {clientInfo.UserName}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"От клиента {clientId}: {receivedMessage}");
                            await BroadcastMessage(receivedMessage, clientId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка клиента {clientId}: {ex.Message}");
            }
            finally
            {
                _clients.RemoveAll(c => c.Id == clientId);
                Console.WriteLine($"Клиент {clientId} отключился. Осталось: {_clients.Count}");
            }
        }

        private async Task BroadcastMessage(string message, string senderId)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);

            foreach (var client in _clients)
            {
                if (client.Id != senderId && client.TcpClient.Connected)
                {
                    try
                    {
                        var stream = client.TcpClient.GetStream();
                        await stream.WriteAsync(data, 0, data.Length);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка отправки клиенту {client.Id}: {ex.Message}");
                    }
                }
            }
        }

        public void Stop()
        {
            _isRunning = false;
            _listener?.Stop();
            Console.WriteLine("Сервер остановлен");
        }
    }

    public class ClientInfo
    {
        public string Id { get; set; }
        public TcpClient TcpClient { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
    }
}