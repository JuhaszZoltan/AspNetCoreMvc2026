using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WorkshopWeb.Models;

namespace WorkshopWeb.Documents;

// 27.1: a PDF felépítése.
// Rendelés-visszaigazolás. Nem számla!
public class OrderDocument(Order order) : IDocument
{
    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(2, Unit.Centimetre);
            page.DefaultTextStyle(style => style.FontSize(11));
            page.Header().Element(ComposeHeader);
            page.Content().PaddingVertical(20).Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text("Korong Kézművesház").FontSize(18).SemiBold();
            row.AutoItem().AlignBottom().Text($"{order.Id}. rendelés");
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);
            column.Item().Text("Rendelés-visszaigazolás").FontSize(15);
            column.Item().Text($"Megrendelve: {order.CreatedAt:yyyy. MM. dd. HH:mm}");
            column.Item().Text($"Név: {order.Name}");
            column.Item().Text($"Szállítási cím: {order.Address}");
            column.Item().Text($"Állapot: {order.Status}");
            column.Item().PaddingTop(12).Element(ComposeItems);
        });
    }

    private void ComposeItems(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn();
                columns.ConstantColumn(90);
                columns.ConstantColumn(60);
                columns.ConstantColumn(90);
            });
            // Oldaltörés után a táblázat tetején megismétlődik.
            table.Header(header =>
            {
                header.Cell().Element(HeadCell).Text("Termék");
                header.Cell().Element(HeadCell).AlignRight().Text("Egységár");
                header.Cell().Element(HeadCell).AlignRight().Text("Darab");
                header.Cell().Element(HeadCell).AlignRight().Text("Összesen");
            });
            foreach (OrderItem item in order.Items)
            {
                table.Cell().Element(BodyCell).Text(item.ProductName);
                table.Cell().Element(BodyCell).AlignRight().Text($"{item.UnitPrice:N0} Ft");
                table.Cell().Element(BodyCell).AlignRight().Text($"{item.Quantity}");
                table.Cell().Element(BodyCell).AlignRight()
                    .Text($"{item.Quantity * item.UnitPrice:N0} Ft");
            }
            table.Cell().ColumnSpan(4).PaddingTop(8).AlignRight()
                .Text($"Fizetendő: {order.Total:N0} Ft").FontSize(13).SemiBold();
        });
    }

    private static void ComposeFooter(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text("Ez a visszaigazolás nem számla.").FontSize(9);
            row.AutoItem().Text(text =>
            {
                text.DefaultTextStyle(style => style.FontSize(9));
                text.CurrentPageNumber();
                text.Span(" / ");
                text.TotalPages();
            });
        });
    }

    private static IContainer HeadCell(IContainer container)
    {
        return container.BorderBottom(1).PaddingVertical(4)
            .DefaultTextStyle(style => style.SemiBold());
    }

    private static IContainer BodyCell(IContainer container)
    {
        return container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1)
            .PaddingVertical(4);
    }
}
