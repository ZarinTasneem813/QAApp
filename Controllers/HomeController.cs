using Microsoft.AspNetCore.Mvc;
using QAApp.Models;
using System.Linq;

namespace QAApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var questions = _context.Questions
                .OrderByDescending(q => q.CreatedDate)
                .ToList();

            ViewBag.TotalQuestions = questions.Count;

            return View(questions);
        }
    }
}