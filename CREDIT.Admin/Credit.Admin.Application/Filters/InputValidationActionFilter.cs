using CREDIT.Core.Global;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Filters
{
	public class InputValidationActionFilter : Attribute, IAsyncActionFilter
	{
		public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
		{
			if (!context.ModelState.IsValid)
			{
				//Customize your error message
				string messages = string.Join("; ", context.ModelState.Values
						 .SelectMany(x => x.Errors)
						 .Select(x => !string.IsNullOrWhiteSpace(x.ErrorMessage) ? x.ErrorMessage : x.Exception?.Message.ToString()));
				context.RouteData.Values.Add("message", messages);
				throw new AppException(messages);
			}
			await next();
		}
	}
}
