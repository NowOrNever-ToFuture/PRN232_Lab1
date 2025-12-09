using ElectricVehicleManagement.Repositories.MinhNQ.ModelExtentions;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using ElectricVehicleManagement.Services.MinhNQ.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace ElectricVehicleManagement.WebApi.MinhNQ.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DealersMinhNqController : ControllerBase
    {
        private readonly IDealersMinhNqService _service;

        public DealersMinhNqController(IDealersMinhNqService service)
        {
            _service = service;
        }
        // GET: api/<DealersMinhNqController>
        [EnableQuery]
        [Authorize(Roles = "1,2")]
        [HttpGet]
        public async Task<IEnumerable<DealersMinhNq>> Get()
        {
            return await _service.GetAllAsync();
        }

        // GET api/<DealersMinhNqController>/5
        [Authorize(Roles = "1,2")]
        [HttpGet("{id}")]
        public async Task<DealersMinhNq> Get(int id)
        {
            return await _service.GetByIdAsync(id);
        }

        // POST api/<DealersMinhNqController>
        [Authorize(Roles = "1,2")]
        [HttpPost]
        public async Task<int> Post(DealersMinhNq dealersMinhNq)
        {
            return await _service.CreateAsync(dealersMinhNq);
        }

        // PUT api/<DealersMinhNqController>/5
        [Authorize(Roles = "1,2")]
        [HttpPut]
        public async Task<int> Put(DealersMinhNq dealersMinhNq)
        {
            return await _service.UpdateAsync(dealersMinhNq);
        }

        // DELETE api/<DealersMinhNqController>/5
        [Authorize(Roles = "2")]
        [HttpDelete("{id}")]
        public async Task<Boolean> Delete(int id)
        {
            return await _service.DeleteAsync(id);
        }

        [Authorize(Roles = "1,2")]
        [HttpGet("Search")]
        public async Task<IEnumerable<DealersMinhNq>> Search(string DeallerName, string PhoneNumber, DateTime? ContractDate)
        {
            return await _service.SearchAsync(DeallerName, PhoneNumber, ContractDate);
        }

        [Authorize(Roles = "1,2")]
        [HttpPost("SearchWithPaging")]
        public async Task<PaginationResult<List<DealersMinhNq>>> SearchWithPaging(DealersMinhNqSearchRequest searchRequest)
        {
            return await _service.SearchWithPagingAsync(searchRequest);
        }
    }
}
