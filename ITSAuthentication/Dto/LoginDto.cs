using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace ITSAuthentication.Dto
{
    public class LoginDto
    {
        [Length(6, 24)]
        public required string Username { get; set; }
        [Length(8, 24)]
        public required string Password { get; set; }
    }
}
