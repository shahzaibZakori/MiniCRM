using Microsoft.AspNetCore.Mvc;
using MiniCRM.Application.DTOs;
using MiniCRM.Application.Interfaces;

namespace MiniCRM.Controllers.Api
{
    [ApiController]
    [Route("api/leads")]
    public class LeadsApiController : ControllerBase
    {
          private readonly ILeadService _leadService;
        public LeadsApiController(ILeadService leadService)
        {
            _leadService = leadService;
        }
        // GET: api/leads
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var leads = await _leadService.GetAllLeadsAsync();
            return Ok(leads);
        }

        

        // POST: api/leads
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLeadDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (success, message) = await _leadService.CreateLeadAsync(dto);
            if(!success)
            {
                ModelState.AddModelError(string.Empty, message);
                return BadRequest(new{message});
            }
            
            return Ok(new {message});
        }

        // GET: api/leads/5
        public async Task<IActionResult> GetById(int id)
        {
            var lead = await _leadService.GetLeadByIdAsync(id);
            if(lead == null)
            {
                return NotFound(new{message = "Lead not found" });
            }
            return Ok(lead);

        }

        // POST: api/leads/5/convert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Convert(int id)
        {
            var (success, message) = await _leadService.ConvertLeadAsync(id, "Admin");
            if(!success)
            {
                 return BadRequest(new{message});
            }
            return Ok(new {message});

        }

        // POST:api/leads/5/Reject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var (success, message) = await _leadService.RejectLeadAsync(id, "Admin");
            if(!success)
            {
                return BadRequest(new{message});
            }
            return Ok(new {message});
        }
         // POST: api/leads/5/qualify
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Qualify(int id)
        {
            var (success, message) = await _leadService.QualifyLeadAsync(id, "Admin");
            if(!success)
            {
                return BadRequest(new{message});
            }
            return Ok(new {message});
        }
    }
}
