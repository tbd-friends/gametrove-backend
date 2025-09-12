using Ardalis.Result;
using Mediator;
using pricecharting.application.Contracts;
using pricecharting.domain.Pricing;

namespace pricecharting.application.AssociatingPricing;

public static class AssociatePricingWithCopy
{
    public record Command(
        Guid Identifier,
        int PriceChartingId) : ICommand<Result>;

    public class Handler(
        IPricingService pricing) : ICommandHandler<Command, Result>
    {
        public async ValueTask<Result> Handle(Command command, CancellationToken cancellationToken)
        {
            var product = await pricing.FetchProductByIdAsync(command.PriceChartingId, cancellationToken);

            if (product == Product.Invalid)
            {
                return Result.Error("Unable to retrieve game from PriceCharting");
            }

            // copy.AssociateWithPriceCharting(PriceChartingSnapshot.Create(command.PriceChartingId,
            //     product.Name,
            //     product.ConsoleName,
            //     product.CompleteInBoxPrice,
            //     product.LoosePrice,
            //     product.NewPrice
            // ));
            //
            // await copies.UpdateAsync(copy, cancellationToken);

            return Result.Success();
        }
    }
}