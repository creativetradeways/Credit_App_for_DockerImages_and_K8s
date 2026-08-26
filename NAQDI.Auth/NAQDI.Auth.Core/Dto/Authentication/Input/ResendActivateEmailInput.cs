using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CREDIT.Auth.Core.Dto.Authentication.Input;

public class ResendActivateEmailInput 
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
    [ClientIdValidation]
    public string ClientId { set; get; }

    public int ProductType { set; get; }
}