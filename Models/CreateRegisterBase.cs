namespace BookstoreManager.Models
{
    public class CreateRegisterBase
    {
        private Guid Id { get; set; } = Guid.NewGuid();
        internal DateTime CreatedAt { get; set; }
        internal DateTime UpdatedAt { get; set; }
        internal DateTime DeletedAt { get; set; }
    }
}
