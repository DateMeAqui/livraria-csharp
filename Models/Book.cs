namespace BookstoreManager.Models
{
    public class Book : CreateRegisterBase
    {
       
        private string Title { get; set; } = string.Empty;
        private string author { get; set; } = string.Empty;
        private string genre { get; set; } = string.Empty;
        private decimal price { get; set; }
        private int stock { get; set; }
    }
}
