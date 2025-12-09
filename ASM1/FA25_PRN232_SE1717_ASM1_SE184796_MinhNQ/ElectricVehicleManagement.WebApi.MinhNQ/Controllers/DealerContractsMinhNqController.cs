using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using ElectricVehicleManagement.Services.MinhNQ.Services;
using Microsoft.AspNetCore.Mvc;

namespace ElectricVehicleManagement.WebApi.MinhNQ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealerContractsMinhNqController : ControllerBase
    {
        private readonly DealerContractsMinhNqService _dealerContractsMinhNqService;

        public DealerContractsMinhNqController(DealerContractsMinhNqService dealerContractsMinhNqService)
        {
            _dealerContractsMinhNqService = dealerContractsMinhNqService;
        }

        // GET: api/<ValuesController>
        [HttpGet]
        public async Task<List<DealerContractsMinhNq>> Get()
        {
            return await _dealerContractsMinhNqService.GetAllAsync();
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
