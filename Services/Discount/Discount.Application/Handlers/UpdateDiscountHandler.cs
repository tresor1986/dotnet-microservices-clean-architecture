using Discount.Application.Commands;
using Discount.Application.DTO;
using Discount.Application.Extension;
using Discount.Application.Mappers;
using Discount.Core.Repositories;
using Grpc.Core;
using MediatR;

namespace Discount.Application.Handlers
{
    public class UpdateDiscountHandler: IRequestHandler<UpdateDiscountCommand, CouponDto>
    {
        private readonly IDiscountRepository _discountRepository;
        public UpdateDiscountHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
        }

        public async Task<CouponDto> Handle(UpdateDiscountCommand request, CancellationToken cancellationToken)
        {
            var validationErrors = new Dictionary<string, string>();
            //Validate the input
            if (string.IsNullOrWhiteSpace(request.ProductName))
                validationErrors["ProductName"] = "Prodsuct name must not be empty. ";
            if (string.IsNullOrWhiteSpace(request.Description))
                validationErrors["Description"] = "Description must not be empty. ";
            if (request.Amount <= 0)
                validationErrors["Amount"] = "Amount must be greater than zero. ";
            if (validationErrors.Any())
                throw GrpcErrorHelper.CreateValidationException(validationErrors);

            //Convert to Entity
            var coupon = request.ToEntity();

            //Update to Db
            var update = await _discountRepository.UpdateDiscount(coupon);
            if (!update)
            {

                throw new RpcException(new Status(StatusCode.Internal, $"Could not update discount for product: {request.ProductName}"));
            }

            //Return DTO
            return coupon.ToDto();
        }
    }
}
