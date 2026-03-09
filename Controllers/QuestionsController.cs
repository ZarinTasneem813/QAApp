using Microsoft.AspNetCore.Mvc;
using QAApp.Models;
using QAApp.Repositories;
using System.Linq;

namespace QAApp.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly IQuestionRepository _repository;
        private readonly AppDbContext _context;

        public QuestionsController(IQuestionRepository repository, AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        // LIST QUESTIONS
        public IActionResult Index()
        {
            var questions = _repository.GetAll();
            return View(questions);
        }

        // DETAILS PAGE
        public IActionResult Details(int id)
        {
            var question = _repository.GetById(id);

            if (question == null)
            {
                return NotFound();
            }

            ViewBag.Answers = _context.Answers
                .Where(a => a.QuestionId == id)
                .ToList();

            ViewBag.Comments = _context.Comments
                .Where(c => c.QuestionId == id)
                .ToList();

            return View(question);
        }

        // CREATE PAGE
        public IActionResult Create()
        {
            return View();
        }

        // SAVE QUESTION
        [HttpPost]
        public IActionResult Create(Question question)
        {
            question.CreatedDate = DateTime.Now;

            _repository.Add(question);
            _repository.Save();

            return RedirectToAction("Index");
        }

        // EDIT PAGE
        public IActionResult Edit(int id)
        {
            var question = _repository.GetById(id);
            return View(question);
        }

        // UPDATE QUESTION
        [HttpPost]
        public IActionResult Edit(Question question)
        {
            _repository.Update(question);
            _repository.Save();

            return RedirectToAction("Index");
        }

        // DELETE QUESTION
        public IActionResult Delete(int id)
        {
            _repository.Delete(id);
            _repository.Save();

            return RedirectToAction("Index");
        }
    }
}