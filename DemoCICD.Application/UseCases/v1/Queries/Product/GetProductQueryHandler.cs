using DemoCICD.Application.Abstractions.Messages;
using DemoCICD.Domain.Shared;
using MediatR;

namespace DemoCICD.Application.UseCases.v1.Queries.Product
{
    public sealed class GetProductQueryHandler : IQueryHandler<GetProductQuery, GetProductResponse>
    {
        Task<Result<GetProductResponse>> IRequestHandler<GetProductQuery, Result<GetProductResponse>>.Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
