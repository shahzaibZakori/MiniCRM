using Microsoft.AspNetCore.Mvc;
using MiniCRM.Application.DTOs;
using MiniCRM.Application.Interfaces;

namespace MiniCRM.Controllers
{
    public class LeadsController : Controller
    { 
        private readonly ILeadService _leadService;
        public LeadsController(ILeadService leadService)
        {
            _leadService = leadService;
        }
        // GET: /Leads
        public async Task<IActionResult> Index()
        {
            var leads = await _leadService.GetAllLeadsAsync();
            return View(leads);
        }

        // GET: /Leads/Create
        public IActionResult Create()
        {
             return View();
        }

        // POST: /Leads/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateLeadDto dto)
        {
            if(!ModelState.IsValid)
            {
                return View(dto);
            }

            var (success, message) = await _leadService.CreateLeadAsync(dto);
            if(!success)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(dto);
            }
            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Leads/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var lead = await _leadService.GetLeadByIdAsync(id);
            if(lead == null)
            {
                return NotFound();
            }
            return View(lead);

        }

        // POST: /Leads/Convert/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Convert(int id)
        {
            var (success, message) = await _leadService.ConvertLeadAsync(id, "Admin");
            if(!success)
            {
                TempData["Error"] = message;
            }
            else
            {
                TempData["Success"] = message;
            }
            return RedirectToAction(nameof(Index));

        }

        // POST: /Leads/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var (success, message) = await _leadService.RejectLeadAsync(id, "Admin");
            if(!success)
            {
                TempData["Error"] = message;
            }
            else
            {
                TempData["Success"] = message;
            }
            return RedirectToAction(nameof(Index));
        }
        // POST: /Leads/Qualify/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Qualify(int id)
        {
            var (success, message) = await _leadService.QualifyLeadAsync(id, "Admin");
            if(!success)
            {
                TempData["Error"] = message;
            }
            else
            {
                TempData["Success"] = message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

