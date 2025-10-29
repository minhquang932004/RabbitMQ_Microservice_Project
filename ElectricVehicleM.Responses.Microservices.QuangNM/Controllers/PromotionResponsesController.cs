using ElectricVehicleM.BusinessObject.Shared.Model.QuangNM;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace ElectricVehicleM.Responses.Microservices.QuangNM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionResponsesController : ControllerBase
    {
        // In-memory store for demonstration
        private static readonly ConcurrentDictionary<int, PromotionResponse> _responses = new();

        // Called by your RabbitMQ consumer when a message arrives
        public static void StoreResponse(PromotionResponse response)
        {
            _responses[response.PromotionId] = response;
        }

        // GET api/PromotionResponses/5
        [HttpGet("{promotionId}")]
        public IActionResult Get(int promotionId)
        {
            if (_responses.TryGetValue(promotionId, out var response))
            {
                return Ok(new
                {
                    status = 200,
                    message = "Promotion processed successfully.",
                    data = response
                });
            }
            else
            {
                return NotFound(new
                {
                    status = 404,
                    message = "Promotion response not found."
                });
            }
        }
    }
}
