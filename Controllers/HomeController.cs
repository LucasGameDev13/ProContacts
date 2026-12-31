
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProContacts.Data;
using ProContacts.Models;
using ProContacts.ViewModels;


namespace ProContacts.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string id)
        {
            var vm = ReadProfessional(id);

            return View(vm);
        }

        public IActionResult CreateProfessional()
        {
            return View();
        }

        private ProfessionalViewModel ReadProfessional(string id)
        {
            var filters = new Filter(id);

            IQueryable<Professional> query = _context.Professional
                .Include(p => p.Gender)
                .Include(p => p.Profession);

            if (filters.HasProfession)
                query = query.Where(p => p.ProfessionId == filters.ProfessionId);

            if (filters.HasGender)
                query = query.Where(p => p.GenderId == filters.GenderId);

            var vm = new ProfessionalViewModel
            {
                Professionals = query.ToList(),
                Professions = _context.Profession.OrderBy(p => p.Name).ToList(),
                Genders = _context.Gender.OrderBy(g => g.Name).ToList(),
                Filters = filters
            };

            return vm;
        }

        public IActionResult EditProfessionals(int id)
        {
            var professionalIndex = _context.Professional.Find(id);

            if(professionalIndex != null)
            {
                return View(professionalIndex);
            }

            return NotFound();
            
        }

        public IActionResult RemoveProfessionals(int id)
        {
            var professionalIndex = _context.Professional.Find(id);

            if(professionalIndex != null)
            {
                _context.Professional.Remove(professionalIndex);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }








        public IActionResult CreateProfession()
        {
            return View();
        }

        public IActionResult CreateGender()
        {
            return View();
        }





        [HttpPost]
        public IActionResult Filter(string[] Filter)
        {
            string id = string.Join("-", Filter);
            return RedirectToAction("Index", new { id });
        }

    }
}
