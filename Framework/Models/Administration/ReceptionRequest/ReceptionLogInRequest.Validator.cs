using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;


namespace Framework.Models.Administration.ReceptionRequest
{
	public class ReceptionLogInRequestValidator<T> : AbstractValidator<T> where T: ReceptionLogInRequest
	{
		public ReceptionLogInRequestValidator()
		{
			//TODO: Move on from here!
			RuleFor(x => x.Email);
			
        }
	}
}
