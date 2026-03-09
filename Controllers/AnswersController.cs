using Microsoft.AspNetCore.Mvc;
using QAApp.Models;

namespace QAApp.Controllers
{
    public class AnswersController : Controller
    {
        private readonly AppDbContext _context;

        public AnswersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(Answer answer)
        {
            _context.Answers.Add(answer);
            _context.SaveChanges();

            return RedirectToAction("Details", "Questions", new { id = answer.QuestionId });
        }

        public IActionResult Accept(int id)
        {
            var answer = _context.Answers.Find(id);

            if (answer == null)
                return NotFound();

            answer.IsAccepted = true;

            _context.SaveChanges();

            return RedirectToAction("Details", "Questions", new { id = answer.QuestionId });
        }

        public IActionResult Delete(int id)
        {
            var answer = _context.Answers.Find(id);

            if (answer == null)
                return NotFound();

            _context.Answers.Remove(answer);
            _context.SaveChanges();

            return RedirectToAction("Details", "Questions", new { id = answer.QuestionId });
        }
    }
}