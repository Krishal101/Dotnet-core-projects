using System.ComponentModel.DataAnnotations;

namespace MVCApp.Models
{
    public class EmployeeModel
    {
        [Display(Name ="Employee ID")]
        [Range(100000, 999999, ErrorMessage ="The employee ID is invalid.")]
        public int EmployeeId { get; set; }
        [Display(Name = "First Name")]
        required
        public string  FirstName { get; set; }
        [Display(Name = "Last Name")]
        [Required]
        public string  LastName { get; set; }

        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email Address")]
        [Required]
        public string  EmailAddress { get; set; }
        [Display(Name = "Confirm Email")]
        [Compare("EmailAddress", ErrorMessage = "The emails dont match!!!")]
        public string ConfirmEmail { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100,MinimumLength =10, ErrorMessage ="The password length is inept")]
        [Display(Name = "Password")]
        [Required]
        public string Password { get; set; }

        [Display(Name ="Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="The password doesnt match!!!")]
        public string ConfirmPassword { get; set; }
    }
}
