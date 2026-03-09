using Microsoft.AspNetCore.Mvc;
using QAApp.Models;

namespace QAApp.Controllers
{
    public class CommentsController : Controller
    {
        private readonly AppDbContext _context;

        public CommentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(Comment comment)
        {
            _context.Comments.Add(comment);
            _context.SaveChanges();

            return RedirectToAction("Details", "Questions", new { id = comment.QuestionId });
        }

        public IActionResult Delete(int id)
        {
            var comment = _context.Comments.Find(id);

            if (comment == null)
                return NotFound();

            _context.Comments.Remove(comment);
            _context.SaveChanges();

            return RedirectToAction("Details", "Questions", new { id = comment.QuestionId });
        }
    }
}