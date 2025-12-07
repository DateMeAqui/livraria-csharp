using System.ComponentModel.DataAnnotations;

namespace BookstoreManager.Communication.Requests
{
    public class RequestBookJson
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "O título deve ter entre 2 e 150 caracteres")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "O autor é obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O autor deve ter entre 2 e 100 caracteres")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "O gênero é obrigatório")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "O gênero deve ter entre 2 e 50 caracteres")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, 99999.99, ErrorMessage = "O preço deve estar entre R$ 0,01 e R$ 99.999,99")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "O estoque é obrigatório")]
        [Range(0, 99999, ErrorMessage = "O estoque deve estar entre 0 e 99.999")]
        public int Stock { get; set; }
    }
}



