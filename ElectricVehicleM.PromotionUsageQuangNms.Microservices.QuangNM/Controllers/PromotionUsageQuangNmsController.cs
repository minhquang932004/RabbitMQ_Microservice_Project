using ElectricVehicleM.BusinessObject.Shared.Model.QuangNM;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ElectricVehicleM.PromotionUsageQuangNms.Microservices.QuangNM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionUsageQuangNmsController : ControllerBase
    {
        //private readonly IBus _bus;
        private List<PromotionUsageQuangNm> PromotionUsages;
        public PromotionUsageQuangNmsController()
        {
            PromotionUsages = new List<PromotionUsageQuangNm>()
            {
                new PromotionUsageQuangNm()
                {
                    UsageQuangNmid = 1,
                    CustomerName = "John Doe",
                    UsedDate = DateTime.Now,
                    IsValid = true,
                },
                new PromotionUsageQuangNm()
                {
                    UsageQuangNmid = 2,
                    CustomerName = "Jane Smith",
                    UsedDate = DateTime.Now,
                    IsValid = true,
                },
                new PromotionUsageQuangNm()
                {
                    UsageQuangNmid = 3,
                    CustomerName = "Alice Johnson",
                    UsedDate = DateTime.Now,
                    IsValid = false,
                },
            };
        }

        // GET: api/<PromotionUsageQuangNms>
        [HttpGet]
        public IEnumerable<PromotionUsageQuangNm> Get()
        {
            return PromotionUsages;
        }

        // GET api/<PromotionUsageQuangNms>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<PromotionUsageQuangNms>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<PromotionUsageQuangNms>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<PromotionUsageQuangNms>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
