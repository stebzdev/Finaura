using ClosedXML.Excel;

namespace Finaura.Api.Tests.Setup.Factories;

internal static class ReportingImportWorkbookFactory
{
    internal static byte[] Create(string currency = "EUR")
    {
        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Positions");

        worksheet.Cell(1, 1).Value = "PositionCode";
        worksheet.Cell(1, 2).Value = "Description";
        worksheet.Cell(1, 3).Value = "Category";
        worksheet.Cell(1, 4).Value = "Amount";
        worksheet.Cell(1, 5).Value = "Currency";

        worksheet.Cell(2, 1).Value = "POS001";
        worksheet.Cell(2, 2).Value = "Cash";
        worksheet.Cell(2, 3).Value = "Asset";
        worksheet.Cell(2, 4).Value = 1000;
        worksheet.Cell(2, 5).Value = currency;

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
