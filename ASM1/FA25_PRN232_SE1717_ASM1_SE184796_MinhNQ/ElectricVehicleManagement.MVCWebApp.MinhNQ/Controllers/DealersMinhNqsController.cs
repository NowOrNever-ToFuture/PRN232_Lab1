using ElectricVehicleManagement.Repositories.MinhNQ;
using ElectricVehicleManagement.Repositories.MinhNQ.ModelExtentions;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ElectricVehicleManagement.MVCWebApp.MinhNQ.Controllers
{
    public class DealersMinhNqsController : Controller
    {
        private readonly DealersMinhNqRepository _dealerRepository;
        private readonly DealerContractsMinhNqRepository _contractRepository;

        public DealersMinhNqsController()
        {
            _dealerRepository = new DealersMinhNqRepository();
            _contractRepository = new DealerContractsMinhNqRepository();
        }

        // GET: DealersMinhNqs
        public async Task<IActionResult> Index(string dealerName, string phoneNumber, DateTime? contractDate, int? currentPage, int? pageSize)
        {
            var searchRequest = new DealersMinhNqSearchRequest
            {
                dealerName = dealerName,
                phoneNumber = phoneNumber,
                contractDate = contractDate,
                CurrentPage = currentPage ?? 1,
                PageSize = pageSize ?? 10
            };

            var result = await _dealerRepository.SearchWithPagingAsync(searchRequest);

            ViewBag.DealerName = dealerName;
            ViewBag.PhoneNumber = phoneNumber;
            ViewBag.ContractDate = contractDate;
            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.PageSize = result.PageSize;

            return View(result.Items);
        }

        // GET: DealersMinhNqs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dealer = await _dealerRepository.GetByIdAsync(id.Value);
            if (dealer == null || dealer.DealerMinhNqid == 0)
            {
                return NotFound();
            }

            return View(dealer);
        }

        // GET: DealersMinhNqs/Create
        public async Task<IActionResult> Create()
        {
            await LoadContractsSelectList();
            return View();
        }

        // POST: DealersMinhNqs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DealerMinhNqid,DealerName,Location,ContactPerson,PhoneNumber,ContractDate,IsActive,SalesTarget,DebtAmount,CreatedAt,ContractMinhNqid")] DealersMinhNq dealer)
        {
            if (ModelState.IsValid)
            {
                dealer.CreatedAt = DateTime.Now;
                await _dealerRepository.CreateAsync(dealer);
                await _dealerRepository.SaveAsync();
                TempData["SuccessMessage"] = "Dealer created successfully!";
                return RedirectToAction(nameof(Index));
            }
            await LoadContractsSelectList(dealer.ContractMinhNqid);
            return View(dealer);
        }

        // GET: DealersMinhNqs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dealer = await _dealerRepository.GetByIdAsync(id.Value);
            if (dealer == null || dealer.DealerMinhNqid == 0)
            {
                return NotFound();
            }
            await LoadContractsSelectList(dealer.ContractMinhNqid);
            return View(dealer);
        }

        // POST: DealersMinhNqs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DealerMinhNqid,DealerName,Location,ContactPerson,PhoneNumber,ContractDate,IsActive,SalesTarget,DebtAmount,CreatedAt,ContractMinhNqid")] DealersMinhNq dealer)
        {
            if (id != dealer.DealerMinhNqid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _dealerRepository.Update(dealer);
                    await _dealerRepository.SaveAsync();
                    TempData["SuccessMessage"] = "Dealer updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Unable to save changes. " + ex.Message);
                }
            }
            await LoadContractsSelectList(dealer.ContractMinhNqid);
            return View(dealer);
        }

        // GET: DealersMinhNqs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dealer = await _dealerRepository.GetByIdAsync(id.Value);
            if (dealer == null || dealer.DealerMinhNqid == 0)
            {
                return NotFound();
            }

            return View(dealer);
        }

        // POST: DealersMinhNqs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var dealer = await _dealerRepository.GetByIdAsync(id);
                if (dealer != null && dealer.DealerMinhNqid != 0)
                {
                    _dealerRepository.Delete(dealer);
                    await _dealerRepository.SaveAsync();
                    TempData["SuccessMessage"] = "Dealer deleted successfully!";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to delete. " + ex.Message;
                return RedirectToAction(nameof(Delete), new { id = id });
            }
        }

        private async Task LoadContractsSelectList(object selectedContract = null)
        {
            var contracts = await _contractRepository.GetAllAsync();
            ViewBag.ContractMinhNqid = new SelectList(contracts, "ContractMinhNqid", "ContractMinhNqid", selectedContract);
        }
    }
}
