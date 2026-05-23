using Azure.Messaging.ServiceBus;
using fnPaymanet.Properties.Model;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace fnPaymanet;

public class Paymanet
{
    private readonly ILogger<Paymanet> _logger;
    private readonly IConfiguration _configuration;
    private readonly string[] StatusList = { "Aprovado", "Reprovado", "Em análise" };
    private readonly Random random = new Random();

    public Paymanet(ILogger<Paymanet> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    [Function(nameof(Paymanet))]
    [CosmosDBOutput("%CosmosDb%", "%CosmosContainer%", Connection = "CosmosDBConnection", CreateIfNotExists = true)]
    public async Task<object?> Run(
        [ServiceBusTrigger("payment-queue", Connection = "ServiceBusConnection")]
        Azure.Messaging.ServiceBus.ServiceBusReceivedMessage message,
        ServiceBusMessageActions messageActions)
    {
        _logger.LogInformation("Message ID: {id}", message.MessageId);
        _logger.LogInformation("Message Body: {body}", message.Body);
        _logger.LogInformation("Message Content-Type: {contentType}", message.ContentType);

        PaymantModel paymanet = null;

        try
        {
            paymanet = JsonSerializer.Deserialize<PaymantModel>(message.Body.ToString(), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (paymanet == null)
            {
                await messageActions.DeadLetterMessageAsync(message, null, "The message could not be deserialized.");
                return null; // ✅ CORREÇÃO 1: retornar após DeadLetter
            }

            int index = random.Next(StatusList.Length);
            string status = StatusList[index];
            paymanet.Status = status;

            if (status == "Aprovado")
            {
                paymanet.DataAprovacacao = DateTime.Now;
                await SentToNotificationQueue(paymanet);
            }
            return paymanet;

        }
        catch (Exception ex)
        {
            await messageActions.DeadLetterMessageAsync(message, null, $"Erro:{ex.Message}");
            return null;
        }
        finally
        {
            await messageActions.CompleteMessageAsync(message);
        }
    }

    private async Task SentToNotificationQueue(PaymantModel paymanet)
    {
        var connectionString = _configuration.GetSection("ServiceBusConnection").Value.ToString();
        string queueName = _configuration.GetSection("NotificationQueue").Value.ToString();

        var serviceBusClient = new ServiceBusClient(connectionString);
        var sender = serviceBusClient.CreateSender(queueName);
        var message = new ServiceBusMessage(JsonSerializer.Serialize(paymanet))
        {
            ContentType = "application/json",
        };

        message.ApplicationProperties["IdPaymant"] = paymanet.IdPaymant;
        message.ApplicationProperties["type"] = "notification";
        message.ApplicationProperties["message"] = "Pagamento Aprovado com sucesso.";

        try
        {
            await sender.SendMessageAsync(message);
            _logger.LogInformation("Message sent to notification queue: {id}", paymanet.IdPaymant);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to notification queue");
        }
        finally
        {
            await sender.DisposeAsync();
            await serviceBusClient.DisposeAsync();
        }
    }
}