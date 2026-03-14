using System.ComponentModel.DataAnnotations;
namespace Model_Binding_with_Form.Models

{
    public class User
    {
        [Required(ErrorMessage = "Name is Must")]

        public string Name { get; set; }

        [Required(ErrorMessage = "Email is Must")]
        //[EmailAddress]
        [RegularExpression("^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$",ErrorMessage = "Invalid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is Must")]
        [RegularExpression("(.{8,})",ErrorMessage = "Your password contain atleast 8 characters")]
        public string Password { get; set; }

        [Compare("Password",ErrorMessage = "Password does'nt match")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Gender is Must")]

        public Gender gender { get; set; }

        public enum Gender
        {
            Male, Female
        }
    }
}
