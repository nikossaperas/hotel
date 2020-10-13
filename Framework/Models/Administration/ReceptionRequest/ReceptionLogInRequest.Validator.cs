using FluentValidation;

namespace Framework.Models.Administration.ReceptionRequest
{
	public class ReceptionLogInRequestValidator : AbstractValidator<ReceptionLogInRequest> 
	{
		public ReceptionLogInRequestValidator()
		{
			RuleFor(x => x.Email).NotEmpty().WithMessage("Please provide a valid e-mail address");
			RuleFor(x => x.Email).EmailAddress().WithMessage("Please provide a valid e-mail address");
			RuleFor(x => x.Password).NotEmpty().WithMessage("Please provide a password");
        }
	}
}
