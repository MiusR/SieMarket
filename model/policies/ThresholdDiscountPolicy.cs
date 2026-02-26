using SiemensTakeHome.model.orders;
using SiemensTakeHome.model.policies;

public sealed class ThresholdDiscountPolicy : IPolicy
{
    private readonly decimal threshold;
    private readonly decimal discountPercentage;

    public ThresholdDiscountPolicy(decimal threshold, decimal discountPercentage)
    {
        this.threshold = threshold;
        this.discountPercentage = discountPercentage;
    }

    public decimal Apply(Order order, decimal currentTotal)
    {
        if (currentTotal >= threshold)
        {
            var discount = currentTotal * discountPercentage;
            return currentTotal - discount;
        }

        return currentTotal;
    }
}