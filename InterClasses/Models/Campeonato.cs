using System.ComponentModel.DataAnnotations;

namespace InterClasses.Models
{
    public class Campeonato
    {
        public int CampeonatoId { get; set; }

        [Required(ErrorMessage = "O Campo Nome do Campeonato é Obrigatório.")]
        [Range(1, 999, ErrorMessage = "O Nome do Campeonato pode ter deve, no maxímo, 50 caracteres")]
        [Display(Name = "Nome do Campeonato")]
        public string Nome { get; set; }

        [Display(Name = "Esporte")]
        public int EsporteId { get; set; }
        public Esporte? Esporte { get; set; }
    }
}