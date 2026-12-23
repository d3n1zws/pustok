using Microsoft.AspNetCore.Identity;

namespace Pustok
{
    public class UserErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError PasswordRequiresDigit()
        {
            return new IdentityError
            {
                Code = "PasswordRequiresDigit",
                Description = "Reqem olmalidir."
            };
        }
    }
}