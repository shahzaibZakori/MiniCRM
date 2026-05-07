using Microsoft.AspNetCore.Mvc;
using MiniCRM.Application.Interfaces;

namespace MiniCRM.Controllers
{
    public class ContactsController : Controller
    {
        private readonly IContactRepository contactRepo;
        public ContactsController(IContactRepository contactRepo)
        {
            this.contactRepo = contactRepo;
        }

        // GET: /Contacts
        public async Task<IActionResult> Index()
        {
            var contacts = await contactRepo.GetAllCAsync();
            return View(contacts);
        }
    }
}
