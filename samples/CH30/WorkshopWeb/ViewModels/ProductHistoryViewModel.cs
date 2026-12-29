using WorkshopWeb.Queries;

namespace WorkshopWeb.ViewModels;

// 28.4: egy termék múltja két forrásból.
public class ProductHistoryViewModel
{
    public int Id { get; set; }

    // Milyen volt? A temporal table-ből.
    public List<ProductVersion> Versions { get; set; } = [];

    // Ki írta át? A naplóból.
    public List<HistoryRow> Changes { get; set; } = [];
}
