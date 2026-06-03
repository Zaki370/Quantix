namespace Api.Security.Attributes;

using Microsoft.AspNetCore.Authorization;
using Domain.Enums;

public class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(Permission permission)
    {
        Policy = $"Permission:{permission}";
    }
}
