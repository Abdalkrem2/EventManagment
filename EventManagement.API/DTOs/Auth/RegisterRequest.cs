using System.ComponentModel.DataAnnotations;

namespace EventManagement.API.DTOs.Auth
{
    public class RegisterRequest
    {
        [Required(ErrorMessage ="The name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; }=string.Empty;

        [Required(ErrorMessage = "The Email is required")]
        [EmailAddress(ErrorMessage ="The Email is not valid")]
        public string Email { get; set; } = string.Empty;


        [Required(ErrorMessage = "The Phone Number is required")]

        public string PhoneNumber {  get; set; } = string.Empty;


        [Required(ErrorMessage = "The Password is required")]
        public string Password {  get; set; } = string.Empty;


        [Required]
        [Compare(nameof(Password), ErrorMessage = "The password doesnt match")]
        public string ConfirmPassword { get; set; }= string.Empty;
    }
}
