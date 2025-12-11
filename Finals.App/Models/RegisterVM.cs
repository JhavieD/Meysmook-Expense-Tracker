using System.ComponentModel.DataAnnotations;

namespace Finals.App.Models
{
    public class RegisterVM
    {
        public RegisterVM()
        {
            LastName = "";
            Firstname = "";
            Email = "";
            Password = "";
            ConfirmPassword = "";
        }

        [Required]
        public string LastName { get; set; }
        [Required] 
        public string Firstname { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
