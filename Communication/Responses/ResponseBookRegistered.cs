namespace BookstoreManager.Communication.Responses
{
    public class ResponseBookRegistered
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}