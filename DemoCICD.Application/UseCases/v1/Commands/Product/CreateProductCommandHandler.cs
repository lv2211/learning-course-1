using DemoCICD.Application.Abstractions.Messages;
using DemoCICD.Domain.Shared;

namespace DemoCICD.Application.UseCases.v1.Commands.Product
{
    public sealed class CreateProductCommandHandler : ICommandHandler<CreateProductCommand>
    {
        public Task<Result> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
