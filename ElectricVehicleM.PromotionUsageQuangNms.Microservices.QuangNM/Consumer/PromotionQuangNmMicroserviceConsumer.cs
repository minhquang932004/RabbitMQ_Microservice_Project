using ElectricVehicleM.BusinessObject.Shared.Model.QuangNM;
using MassTransit;
using System.Text.Json;

namespace ElectricVehicleM.PromotionUsageQuangNms.Microservices.QuangNM.Consumer
{
    public class PromotionQuangNmMicroserviceConsumer : IConsumer<PromotionsQuangNm>
    {
        private readonly ILogger _logger;
        private readonly IBus _bus; // Inject IBus

        public PromotionQuangNmMicroserviceConsumer(ILogger<PromotionQuangNmMicroserviceConsumer> logger, IBus bus)
        {
            _logger = logger;
            _bus = bus;
        }

        public async Task Consume(ConsumeContext<PromotionsQuangNm> context)
        {
            var receivedPromotion = context.Message;
            var receivePromotionJsonString = JsonSerializer.Serialize(receivedPromotion);
            var messageLog = string.Format($"----- {DateTime.Now} --- RECEIVE  Data from PromotionQueue on RabbitMQ --- ", receivePromotionJsonString);
            _logger.LogInformation(messageLog);

            // Create a response object (define a suitable response model)
            var response = new PromotionResponse
            {
                PromotionId = receivedPromotion.PromotionQuangNmid,
                Status = "Processed",
                Timestamp = DateTime.UtcNow
            };

            // Send response to the response queue
            Uri responseUri = new("rabbitmq://localhost/promotionResponseQueue");
            var responseEndpoint = await _bus.GetSendEndpoint(responseUri);
            await responseEndpoint.Send(response);

            _logger.LogInformation($"Sent back the response to RabbitMQ for 3rd Service: {receivedPromotion.PromotionQuangNmid}");
        }
    }

}
