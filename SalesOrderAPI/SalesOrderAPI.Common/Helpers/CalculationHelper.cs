namespace SalesOrderAPI.Common.Helpers;

public static class CalculationHelper
{
    public static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
