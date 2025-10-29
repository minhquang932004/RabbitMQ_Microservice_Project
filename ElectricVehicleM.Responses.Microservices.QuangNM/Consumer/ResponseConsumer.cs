using ElectricVehicleM.BusinessObject.Shared.Model.QuangNM;
using ElectricVehicleM.Responses.Microservices.QuangNM.Controllers;
using MassTransit;
using System.Text.Json;

namespace ElectricVehicleM.Responses.Microservices.QuangNM.Consumer
{
    public class ResponseConsumer : IConsumer<PromotionResponse>
    {
        private readonly ILogger _logger;

        public ResponseConsumer(ILogger<ResponseConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<PromotionResponse> context)
        {
            var receivedResponse = context.Message;
            var receiveResponseJsonString = JsonSerializer.Serialize(receivedResponse);
            var messageLog = $"----- {DateTime.Now} --- RECEIVE Response Data from promotionResponseQueue on RabbitMQ --- {receiveResponseJsonString}";
            _logger.LogInformation(messageLog);
            // Process the response as needed
            PromotionResponsesController.StoreResponse(receivedResponse);
            await Task.CompletedTask;
        }
    }
}
