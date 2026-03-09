namespace QAApp.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public int QuestionId { get; set; }

        public string Content { get; set; } = "";

        public string UserName { get; set; } = "";
    }
}