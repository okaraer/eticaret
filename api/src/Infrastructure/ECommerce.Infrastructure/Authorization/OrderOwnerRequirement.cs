using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Infrastructure.Authorization;

public sealed class OrderOwnerRequirement : IAuthorizationRequirement
{
}
