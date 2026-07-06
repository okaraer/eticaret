using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.AuditLogs.Queries;

public sealed class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, IReadOnlyList<AuditLog>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuditLogsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<IReadOnlyList<AuditLog>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var logs = _unitOfWork.Repository<AuditLog>()
            .Query()
            .OrderByDescending(x => x.Timestamp)
            .ToList();

        return Task.FromResult<IReadOnlyList<AuditLog>>(logs);
    }
}
