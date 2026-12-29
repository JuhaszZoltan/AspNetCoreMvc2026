using WorkshopWeb.Queries;

namespace WorkshopWeb.ViewModels;

// 30.4: az irányítópult modellje.
public class DashboardViewModel
{
    // A választható időszakok, hónapban.
    public static readonly int[] Periods = [6, 12, 24];

    public int Months { get; set; }
    public List<IncomeMonth> Income { get; set; } = [];
    public int WaitingPurchases { get; set; }
    public int UnpaidOrders { get; set; }
}
