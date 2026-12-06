using System.ComponentModel.DataAnnotations;

namespace DoAnNhom08LTW.Models.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}