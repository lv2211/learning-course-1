using DemoCICD.Application.Abstractions.Messages;
using MediatR;

namespace DemoCICD.Application.UseCases.v1.Queries.Product
{
    public sealed class GetProductQuery : IQuery<GetProductResponse>
    {
        public string Name { get; set; }
    }
}
