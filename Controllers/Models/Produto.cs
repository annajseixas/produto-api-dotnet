using System.ComponentModel.DataAnnotations;
namespace MinhaPrimeiraAPI.Models
{
    public class Produto
    {
        public int id { get; set; }
        [Required(ErrorMessage = "O nome do produto é obrigatório")]
        public string Nome { get; set; } = string.Empty;
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
        public decimal Preco { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "A quantidade em estoque não pode ser negativa")]
        public int QuantidadedeEstoque { get; set; }
    }
    }