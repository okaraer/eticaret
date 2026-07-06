using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Application.Authorization;

public sealed class OrderOwnerRequirement : IAuthorizationRequirement
{
}

