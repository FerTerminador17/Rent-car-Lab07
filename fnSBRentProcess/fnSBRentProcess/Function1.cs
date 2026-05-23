using System;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace fnSBRentProcess;

public class ProcessoLocacao
{
    private readonly ILogger<ProcessoLocacao> _logger;
    private readonly IConfiguration _configuration;

    public ProcessoLocacao(ILogger<ProcessoLocacao> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    [Function(nameof(ProcessoLocacao))]
    public async Task Run(
        [ServiceBusTrigger("fila-locacao-auto", Connection = "ServiceBusConnection")]
        Azure.Messaging.ServiceBus.ServiceBusReceivedMessage message,
        ServiceBusMessageActions messageActions)
    {
        _logger.LogInformation("Message ID: {id}", message.MessageId);
        var body = message.Body.ToString();
        _logger.LogInformation("Message Body: {body}", body);
        _logger.LogInformation("Message Content-Type: {contentType}", message.ContentType);

        RentModel rentModel = null;
        try
        {
            rentModel = JsonSerializer.Deserialize<RentModel>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (rentModel is null)
            {
                _logger.LogError("mensagem mal formatada");
                await messageActions.DeadLetterMessageAsync(message, null, "Mensagem mal formatada");
                return;
            }

            var connectionString = _configuration.GetConnectionString("SqlConnectionString");
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            SqlCommand command = new SqlCommand(@"INSERT INTO Locacao (Nome, Email, Modelo, Ano, TempoAluguel) 
    VALUES (@Nome, @Email, @Modelo, @Ano, @TempoAluguel)", connection);

            command.Parameters.AddWithValue("@Nome", rentModel.nome ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Email", rentModel.email ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Modelo", rentModel.modelo ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Ano", rentModel.ano);
            command.Parameters.AddWithValue("@TempoAluguel", rentModel.tempoAluguel ?? (object)DBNull.Value);

            await command.ExecuteNonQueryAsync();
            connection.Close();

            var serviceBusConnection = _configuration.GetSection("ServiceBusConnection").Value.ToString();
            var serviceBusQueue = _configuration.GetSection("ServiceBusQueue").Value.ToString();

            SendMessageTopay(serviceBusConnection, serviceBusQueue, rentModel);

            await messageActions.CompleteMessageAsync(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message", message.MessageId);
            await messageActions.DeadLetterMessageAsync(message, null, "Error processing message");
            throw;
        }
    }

    private void SendMessageTopay(string serviceBusConnection, string serviceBusQueue, RentModel rentModel)
    {
        ServiceBusClient serviceBusClient = new ServiceBusClient(serviceBusConnection);
        ServiceBusSender serviceBusSender = serviceBusClient.CreateSender(serviceBusQueue);
        ServiceBusMessage message = new ServiceBusMessage(JsonSerializer.Serialize(rentModel));
        message.ContentType = "application/json";
        message.ApplicationProperties.Add("Tipo", "Pagamento");
        message.ApplicationProperties.Add("Nome", rentModel.nome);
        message.ApplicationProperties.Add("Email", rentModel.email);
        message.ApplicationProperties.Add("Modelo", rentModel.modelo);
        message.ApplicationProperties.Add("Ano", rentModel.ano);
        message.ApplicationProperties.Add("TempoAluguel", rentModel.tempoAluguel);
        message.ApplicationProperties.Add("Data", rentModel.data.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK"));

        serviceBusSender.SendMessageAsync(message).Wait();
        serviceBusSender.DisposeAsync();
    }
}