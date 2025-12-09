using ElectricVehicleManagement.Repositories.MinhNQ;
using ElectricVehicleManagement.Repositories.MinhNQ.ModelExtentions;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Services.MinhNQ.Services
{
    public class DealersMinhNqService : IDealersMinhNqService
    {
        private readonly DealersMinhNqRepository _repository;
        public DealersMinhNqService() => _repository = new DealersMinhNqRepository();
        public async Task<int> CreateAsync(DealersMinhNq dealerMinhNq)
        {
            return await _repository.CreateAsync(dealerMinhNq);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var a = await _repository.GetByIdAsync(id);
            return await _repository.RemoveAsync(a);
        }

        public Task<List<DealersMinhNq>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public async Task<DealersMinhNq> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<DealersMinhNq>> SearchAsync(string DealerName, string PhoneNumber, DateTime? ContractDate)
        {
            return await _repository.SearchAsync(DealerName, PhoneNumber, ContractDate);
        }

        public async Task<PaginationResult<List<DealersMinhNq>>> SearchWithPagingAsync(DealersMinhNqSearchRequest searchRequest)
        {
            return await _repository.SearchWithPagingAsync(searchRequest);
        }

        public Task<int> UpdateAsync(DealersMinhNq dealerMinhNq)
        {
            return _repository.UpdateAsync(dealerMinhNq);
        }
    }
}
