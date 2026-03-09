using QAApp.Models;
using System.Collections.Generic;

namespace QAApp.Repositories
{
    public interface IQuestionRepository
    {
        IEnumerable<Question> GetAll();

        Question GetById(int id);

        void Add(Question question);

        void Update(Question question);

        void Delete(int id);

        void Save();
    }
}