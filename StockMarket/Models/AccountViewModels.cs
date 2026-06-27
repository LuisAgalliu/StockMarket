using System.ComponentModel.DataAnnotations;

namespace StockMarket.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email-i është i detyrueshëm.")]
        [EmailAddress(ErrorMessage = "Shkruani një email të vlefshëm.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
        [StringLength(100, ErrorMessage = "{0} duhet të ketë të paktën {2} karaktere.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Fjalëkalimi")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Konfirmo fjalëkalimin")]
        [Compare("Password", ErrorMessage = "Fjalëkalimet nuk përputhen.")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email-i është i detyrueshëm.")]
        [EmailAddress(ErrorMessage = "Shkruani një email të vlefshëm.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
        [DataType(DataType.Password)]
        [Display(Name = "Fjalëkalimi")]
        public string Password { get; set; }

        [Display(Name = "Më mbaj të identifikuar")]
        public bool RememberMe { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email-i është i detyrueshëm.")]
        [EmailAddress(ErrorMessage = "Shkruani një email të vlefshëm.")]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Email-i është i detyrueshëm.")]
        [EmailAddress(ErrorMessage = "Shkruani një email të vlefshëm.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        public string Code { get; set; }

        [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
        [StringLength(100, ErrorMessage = "{0} duhet të ketë të paktën {2} karaktere.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Fjalëkalimi i ri")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Konfirmo fjalëkalimin")]
        [Compare("Password", ErrorMessage = "Fjalëkalimet nuk përputhen.")]
        public string ConfirmPassword { get; set; }
    }
}

