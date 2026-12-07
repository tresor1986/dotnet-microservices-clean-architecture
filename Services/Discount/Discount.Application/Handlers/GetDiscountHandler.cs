using Discount.Application.DTO;
using Discount.Application.Extension;
using Discount.Application.Mappers;
using Discount.Application.Queries;
using Discount.Core.Repositories;
using Grpc.Core;
using MediatR;

namespace Discount.Application.Handlers
{
    public class GetDiscountHandler : IRequestHandler<GetDiscountQuery, CouponDto>
    {
        private readonly IDiscountRepository _discountRepository;

        public GetDiscountHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
        }
        public async Task<CouponDto> Handle(GetDiscountQuery request, CancellationToken cancellationToken)
        {
            //Validate the input
            if (string.IsNullOrWhiteSpace(request.ProductName))
            {
                var validationErrors = new Dictionary<string, string>()
                {
                    { "ProductName", "Product name cannot be empty." }
                };
                throw GrpcErrorHelper.CreateValidationException(validationErrors);
            }
            //Retrieve the discount from the repositor
            var coupon = await  _discountRepository.GetDiscount(request.ProductName);
            if(coupon == null)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"Could not get discount for product: {request.ProductName}"));
            }
            //Mapping t
            return coupon.ToDto();
        }
    }
}
