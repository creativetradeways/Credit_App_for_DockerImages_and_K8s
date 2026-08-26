using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;
using CREDIT.Core.Global;
using Microsoft.Security.Application;

namespace Credit.Shared.Filters
{
    public class InputValidationActionFilter : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next) 
        {
            if (!context.ModelState.IsValid)
            {
                //Customize your error message
                var errors = context.ModelState.Values
                         .SelectMany(x => x.Errors)
                         .Select(x => !string.IsNullOrWhiteSpace(x.ErrorMessage) ? x.ErrorMessage : x.Exception?.Message.ToString()).ToList();
                
                string messages = string.Join("; ", errors);                
                context.RouteData.Values.Add("message", messages);

                throw new AppException(messages);
            }

            //foreach (var key in context.ActionArguments.Keys.ToList())
            //{
            //    var argument = context.ActionArguments[key];

            //    if (argument is string stringValue)
            //    {
            //        // Sanitize the string argument to prevent HTML injection
            //        context.ActionArguments[key] = Encoder.HtmlEncode(stringValue, false);
            //    }
            //    else if (argument is IEnumerable<string> stringCollection)
            //    {
            //        // Sanitize enumerable of strings
            //        context.ActionArguments[key] = stringCollection
            //            .Select(value => Encoder.HtmlEncode(value, false))
            //            .ToList();
            //    }
            //    else if (argument != null)
            //    {
            //        // Recursively sanitize properties of complex objects
            //        SanitizeComplexObject(argument);
            //    }
            //}

            await next();
        }

        //private void SanitizeComplexObject(object obj)
        //{
        //    var properties = obj.GetType().GetProperties()
        //        .Where(p => p.CanRead && p.CanWrite && p.PropertyType == typeof(string));

        //    foreach (var property in properties)
        //    {
        //        var value = (string)property.GetValue(obj);
        //        if (!string.IsNullOrEmpty(value))
        //        {
        //            // Use AntiXss to sanitize the string property
        //            property.SetValue(obj, Encoder.HtmlEncode(value, false));
        //        }
        //    }
        //}
    }
}
