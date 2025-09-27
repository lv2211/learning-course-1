using DemoCICD.Domain.Shared;
using MediatR;

namespace DemoCICD.Application.Abstractions.Messages
{
    public interface IQuery<TResponse> : IRequest<Result<TResponse>>
    {

    }
}
