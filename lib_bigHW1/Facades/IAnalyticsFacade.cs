namespace lib_bigHW1.Facades
{
    public interface IAnalyticsFacade
    {
        double GetIncomeExpenseDifference(DateTime startDate, DateTime endDate);
        Dictionary<string, double> GetOperationsGroupedByCategory();
    }
}