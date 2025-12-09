using ElectricVehicleManagement.Repositories.MinhNQ;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Services.MinhNQ.Services
{
    public class DealerContractsMinhNqService
    {
        private readonly DealerContractsMinhNqRepository _repository;

        public DealerContractsMinhNqService() => _repository = new DealerContractsMinhNqRepository();

        public async Task<List<DealerContractsMinhNq>> GetAllAsync()
        {
            try
            {
                return await _repository.GetAllAsync();
            }
            catch (Exception ex) { }

            return new List<DealerContractsMinhNq>();
        }
    }
}
