using System.Drawing.Printing;

namespace SportProkat.Services;

public static class PrintService
{
    public static void Preview(IWin32Window owner, string title, string text)
    {
        using var document = new PrintDocument { DocumentName = title };
        using var font = new Font("Arial", 11);
        string remaining = text;
        document.BeginPrint += (_, _) => remaining = text;
        document.PrintPage += (_, e) =>
        {
            if (e.Graphics == null)
                return;
            var bounds = new RectangleF(e.MarginBounds.X, e.MarginBounds.Y, e.MarginBounds.Width, e.MarginBounds.Height);
            e.Graphics.MeasureString(remaining, font, bounds.Size, StringFormat.GenericTypographic, out int chars, out int lines);
            if (chars == 0)
                throw new Exception("Проверьте поля страницы.");
            e.Graphics.DrawString(remaining[..chars], font, Brushes.Black, bounds, StringFormat.GenericTypographic);
            remaining = remaining[chars..];
            e.HasMorePages = remaining.Length > 0;
        };
        using var preview = new PrintPreviewDialog { Document = document, Width = 1000, Height = 750 };
        preview.ShowDialog(owner);
    }
}
