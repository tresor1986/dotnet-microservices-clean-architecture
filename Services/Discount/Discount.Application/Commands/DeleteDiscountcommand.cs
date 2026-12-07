using MediatR;

namespace Discount.Application.Commands
{
    public record DeleteDiscountcommand(string ProductName) : IRequest<bool>;
  
}
