using System;
using System.Threading.Tasks;
using TeamSync.Server.Network;

namespace TeamSync.Server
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