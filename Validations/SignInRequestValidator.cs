using FluentValidation;
using studio_portal_apis.Models;

namespace studio_portal_apis.Validations
{
    public class SignInRequestValidator
        : AbstractValidator<SignInRequest>
    {
        public SignInRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
