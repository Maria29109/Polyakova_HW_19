using System.ComponentModel.DataAnnotations;

namespace Polyakova_HW_19.Models.DTO
{
    public class EmployeeDTO
    {
        [Required(ErrorMessage ="Укажите имя")]
        [MinLength(2,ErrorMessage = "Минимальная длина - 2 символа")]
        [MaxLength(64, ErrorMessage = "Максимальная длина - 64 символа")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Укажите Фамилию")]
        [MinLength(2, ErrorMessage = "Минимальная длина - 2 символа")]
        [MaxLength(64, ErrorMessage = "Максимальная длина - 64 символа")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Укажите Email")]
        [MinLength(2, ErrorMessage = "Минимальная длина - 2 символа")]
        [MaxLength(255, ErrorMessage = "Максимальная длина - 255 символов")]
        public string? Email { get; set; }
    }
}
