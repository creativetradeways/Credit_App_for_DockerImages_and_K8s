using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;
using CREDIT.Auth.Core.Global;
using System.Collections.Generic;
using Microsoft.Security.Application;
using Microsoft.Extensions.Primitives;

namespace CREDIT.Auth.API.Filters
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

            //    if (argument is string stringValue && !IsBase64String(stringValue))
            //    {
            //        // Sanitize the string argument to prevent HTML injection
            //        context.ActionArguments[key] = Encoder.HtmlEncode(stringValue, false);
            //    }
            //    else if (argument is IEnumerable<string> stringCollection)
            //    {
            //        // Sanitize enumerable of strings
            //        context.ActionArguments[key] = stringCollection
            //            .Where(value => !IsBase64String(value))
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
        //        if (!string.IsNullOrEmpty(value) && !IsBase64String(value))
        //        {
        //            // Use AntiXss to sanitize the string property
        //            property.SetValue(obj, Encoder.HtmlEncode(value, false));
        //        }
        //    }
        //}

        //bool IsBase64String(string input)
        //{
        //    Span<byte> buffer = new Span<byte>(new byte[input.Length]);
        //    return Convert.TryFromBase64String(input, buffer, out _);
        //}
    }
}
