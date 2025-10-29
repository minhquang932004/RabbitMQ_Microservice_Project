using ElectricVehicleM.BusinessObject.Shared.Model.QuangNM;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ElectricVehicleM.PromotionQuangNms.Microservices.QuangNM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionQuangNmsController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IBus _bus;
        private List<PromotionsQuangNm> Promotions;

        public PromotionQuangNmsController(ILogger<PromotionQuangNmsController> logger, IBus bus)
        {
            _logger = logger;
            _bus = bus;

            Promotions = new List<PromotionsQuangNm>()
            {
                new PromotionsQuangNm()
                {
                    PromotionQuangNmid = 1,
                    Title = "Lucy",
                    ApplicableModel = "Dynamo",
                    CreatedAt = DateTime.Now,
                    IsActive = true,
                },
                new PromotionsQuangNm()
                {
                    PromotionQuangNmid = 2,
                    Title = "Ezio",
                    ApplicableModel = "Assasins",
                    CreatedAt = DateTime.Now,
                    IsActive = true,
                },
                new PromotionsQuangNm()
                {
                    PromotionQuangNmid = 3,
                    Title = "Dog",
                    ApplicableModel = "Meat",
                    CreatedAt = DateTime.Now,
                    IsActive = true,
                },
            };
        }

        // GET: api/<PromotionQuangNms1>
        [HttpGet]
        public IEnumerable<PromotionsQuangNm> Get()
        {
            return Promotions;
        }

        // GET api/<PromotionQuangNms1>/5
        [HttpGet("{id}")]
        public PromotionsQuangNm Get(int id)
        {
            return Promotions.Find(r => r.PromotionQuangNmid == id);
        }

        // POST api/<PromotionQuangNms1>
        [HttpPost]
        public async Task<IActionResult> Post(PromotionsQuangNm promotion)
        {
            Uri uri = new("rabbitmq://localhost/promotionQueue");
            var endPoint = await _bus.GetSendEndpoint(uri);
            await endPoint.Send(promotion);

            var promotionJsonString = JsonSerializer.Serialize(promotion);
            string messageLog = string.Format($"----- {DateTime.Now} --- PUBLISH --- DATA (Order Json String into promotionQueue on RabbitMq --- ", promotionJsonString);
            _logger.LogInformation(messageLog);

            return Ok();

        }

        // PUT api/<PromotionQuangNms1>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<PromotionQuangNms1>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
