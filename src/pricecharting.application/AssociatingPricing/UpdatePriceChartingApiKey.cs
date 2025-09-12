using Ardalis.Result;
using Mediator;
using pricecharting.application.Contracts;

namespace pricecharting.application.AssociatingPricing;

public static class UpdatePriceChartingApiKey
{
    public record Command(string? PriceChartingApiKey) : ICommand<Result>;

    public class Handler(IPricingService pricing) : ICommandHandler<Command, Result>
    {
        public async ValueTask<Result> Handle(Command command, CancellationToken cancellationToken)
        {
            if (command.PriceChartingApiKey != null)
            {
                await pricing.SetPricingApiKeyAsync(command.PriceChartingApiKey, cancellationToken);
            }
            else
            {
                await pricing.ClearApiKeyAsync(cancellationToken);
            }

            return Result.Success();
        }
    }
}