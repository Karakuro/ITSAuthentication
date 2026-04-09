using System.ComponentModel.DataAnnotations;

namespace ITSAuthentication.Dto
{
    public class RegisterDto
    {
        [Length(6,24)]
        public required string Username { get; set; }
        [Length(8, 24)]
        [Compare(nameof(ConfirmPassword))]
        public required string Password { get; set; }
        public required string ConfirmPassword { get; set; }
        [EmailAddress]
        public required string Email { get; set; }
    }
}
