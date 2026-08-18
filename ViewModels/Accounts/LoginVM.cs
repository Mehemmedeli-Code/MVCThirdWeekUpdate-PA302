using System.ComponentModel.DataAnnotations;

namespace MiniProjectMVC.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Username or Email is required")]
        [MaxLength(256)]
        public string UsernameOrEmail { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool IsPersisted { get; set; }
    }
}
