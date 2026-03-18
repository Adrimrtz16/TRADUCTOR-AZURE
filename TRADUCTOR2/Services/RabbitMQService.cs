using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using TRADUCTOR2.Models;
using TRADUCTOR2.Views;

namespace TRADUCTOR2.Services
{
    public class RabbitMQService
    {
        private IChannel _channel;

        public event Action<ChatMessage> OnMessageReceived;

        public async Task StartAsync()
        {
            var factory = new ConnectionFactory()
            {
                HostName = (string)SettingsPage.settingsDictionary["BrokerHost"],
                UserName = "guest",
                Password = "guest"
            };

            var connection = await factory.CreateConnectionAsync();
            _channel = await connection.CreateChannelAsync();

            await _channel.QueueDeclareAsync((string)SettingsPage.settingsDictionary["QueueIn"], false, false, false, null);

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var chat = JsonSerializer.Deserialize<ChatMessage>(json);

                if (chat != null)
                {
                    OnMessageReceived?.Invoke(chat);
                }

                await Task.CompletedTask;
            };

            await _channel.BasicConsumeAsync((string)SettingsPage.settingsDictionary["QueueIn"], true, consumer);
        }

        public async Task SendMessage(string content)
        {
            var message = new ChatMessage
            {
                From = (string)SettingsPage.settingsDictionary["From"],
                To = (string)SettingsPage.settingsDictionary["To"],
                Content = content
            };

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            await _channel.BasicPublishAsync("", (string)SettingsPage.settingsDictionary["QueueOut"], body);
        }
    }
}