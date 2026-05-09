using System.ComponentModel.DataAnnotations;

namespace SGTHApi.Modelos
{
    public class Paciente
    {
        public string? IdPaciente { get; set; }

        [Required]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        public string Sintomas { get; set; } = string.Empty;

        [Range(1, 5)]
        public int NivelGravedad { get; set; }

        [Required]
        public string CarnetMedico { get; set; } = string.Empty;

        public string Estado { get; set; } = "En Espera";
    }
}