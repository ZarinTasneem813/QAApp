using QAApp.Models;
using System.Linq;

namespace QAApp.Repositories
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly AppDbContext _context;

        public QuestionRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Question> GetAll()
        {
            return _context.Questions.ToList();
        }

        public Question GetById(int id)
        {
            return _context.Questions.Find(id);
        }

        public void Add(Question question)
        {
            _context.Questions.Add(question);
        }

        public void Update(Question question)
        {
            _context.Questions.Update(question);
        }

        public void Delete(int id)
        {
            var q = _context.Questions.Find(id);

            if (q != null)
            {
                _context.Questions.Remove(q);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}