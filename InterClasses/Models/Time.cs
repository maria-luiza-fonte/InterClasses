using System.ComponentModel.DataAnnotations;

namespace InterClasses.Models
{
    public class Time
    {
        public int TimeId { get; set; }


        [Required(ErrorMessage = "O Nome do Time é Obrigatório.")]
        [MaxLength(50, ErrorMessage = "O Nome do Time pode ter no máximo 50 caracteres.")]
        [Display(Name = "Nome do Time")]
        public string? Name { get; set; }

        [Display(Name = "Esporte")]
        public int EsporteId { get; set; }
        public Esporte? Esporte { get; set; }
    }
}
