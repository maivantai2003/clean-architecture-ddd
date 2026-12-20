using User.Application.Abstractions.Persistence;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace User.Infrastructure.RabbitMQ
{
    public class RabbitMQConnection : IRabbitMQConnection
    {
        private readonly ConnectionFactory _factory;
        private IConnection? _connection;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public RabbitMQConnection(IConfiguration config)
        {
            _factory = new ConnectionFactory
            {
                HostName = config["RabbitMQ:HostName"] ?? "localhost",
                Port = Convert.ToInt32(config["RabbitMQ:Port"] ?? "5672"),
                VirtualHost = config["RabbitMQ:VirtualHost"] ?? "/",
                UserName = config["RabbitMQ:Username"] ?? "guest",
                Password = config["RabbitMQ:Password"] ?? "guest"
            };
        }

        public async Task<IConnection> GetConnectionAsync()
        {
            if (_connection != null && _connection.IsOpen)
                return _connection;

            await _lock.WaitAsync();
            try
            {
                if (_connection == null || !_connection.IsOpen)
                    _connection = await _factory.CreateConnectionAsync();
                return _connection;
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}
