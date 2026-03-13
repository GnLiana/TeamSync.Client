using System;
using System.Threading.Tasks;
using TeamSync.ServerApp.Network;

namespace TeamSync.ServerApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Запуск TeamSync Server...");

            var server = new TcpServer();

            try
            {
                await server.StartAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}