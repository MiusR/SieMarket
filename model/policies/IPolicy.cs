using SiemensTakeHome.model.orders;

namespace SiemensTakeHome.model.policies
{
    public interface IPolicy
    {
        decimal Apply(Order oreder, decimal currentTotal);
    }
}
