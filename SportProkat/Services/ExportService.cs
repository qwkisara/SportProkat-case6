using System.Data;
using ClosedXML.Excel;

namespace SportProkat.Services;

public static class ExportService
{
    public static void Excel(DataTable table, string path)
    {
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add("СпортПрокат");
        sheet.Cell(1, 1).InsertTable(table);
        sheet.Columns().AdjustToContents();
        book.SaveAs(path);
    }
}
