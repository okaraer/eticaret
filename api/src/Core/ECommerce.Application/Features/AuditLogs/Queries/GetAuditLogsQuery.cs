using ECommerce.Domain.Entities;
using MediatR;

namespace ECommerce.Application.Features.AuditLogs.Queries;

public sealed record GetAuditLogsQuery() : IRequest<IReadOnlyList<AuditLog>>;
