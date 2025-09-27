using DemoCICD.Application.Abstractions.Messages;

namespace DemoCICD.Application.UseCases.v1.Commands.Product
{
    public sealed class CreateProductCommand : ICommand
    {
        public string Name { get; set; }
    }
}
