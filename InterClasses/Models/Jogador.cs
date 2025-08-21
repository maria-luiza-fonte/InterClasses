using System.ComponentModel.DataAnnotations;

namespace InterClasses.Models
{
    public class Jogador
    {
        public int JogadorId { get; set; }

        [Required(ErrorMessage = "O Nome do Jogador é Obrigatório.")]
        [MaxLength(50, ErrorMessage = "O Nome do Jogador pode ter no máximo 50 caracteres.")]
        [Display(Name = "Nome do Jogador")]
        public string? Nome { get; set; }


        [Required(ErrorMessage = "O Campo Numero é Obrigatório.")]
        [Range(1, 999, ErrorMessage = "O Número do Jogador deve ser entre 1 e 999.")]
        [Display(Name = "Número")]
        public int? Numero { get; set; }

        [Display(Name = "Posição")]
        public string? Posicao { get; set; }

        [Display(Name = "Time")]
        public int TimeId { get; set; }
        public Time? Time { get; set; }

    }
}
