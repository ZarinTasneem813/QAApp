using System;

namespace QAApp.Models
{
    public class Answer
    {
        public int Id { get; set; }

        public int QuestionId { get; set; }

        public string Content { get; set; } = "";

        public string UserName { get; set; } = "";

        public bool IsAccepted { get; set; }

        public Question? Question { get; set; }
    }
}