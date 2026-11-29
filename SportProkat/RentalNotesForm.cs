using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace SportProkat
{
    public partial class RentalNotesForm : Form
    {
        private readonly PrintDocument notePrintDocument = new();
        private string printText = "";
        private int printOffset;
        private string savedRtf = "";
        private readonly ToolStripStatusLabel statusLabel = new("Готово");

        public RentalNotesForm()
        {
            InitializeComponent();

            Text = "Заметки по прокату";
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.BringToFront();

            notePrintDocument.DocumentName = "Заметка по прокату";
            notePrintDocument.BeginPrint += (_, _) =>
            {
                printText = richTextBox1.Text;
                printOffset = 0;
            };
            notePrintDocument.PrintPage += PrintNotePage;
            Disposed += (_, _) => notePrintDocument.Dispose();

            menuStrip1.Items.Clear();

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Новая заметка", null, NewNote);
            fileMenu.DropDownItems.Add("Открыть документ…", null, OpenNote);
            fileMenu.DropDownItems.Add("Сохранить как TXT…", null, SaveText);
            fileMenu.DropDownItems.Add("Сохранить как RTF…", null, SaveNote);
            fileMenu.DropDownItems.Add("Сохранить в Word…", null, SaveWord);
            fileMenu.DropDownItems.Add("Сохранить в PDF…", null, SavePdf);
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Параметры страницы…", null, ShowPageSetup);
            fileMenu.DropDownItems.Add("Предпросмотр печати…", null, ShowPrintPreview);
            fileMenu.DropDownItems.Add("Печать…", null, PrintNote);
            menuStrip1.Items.Add(fileMenu);

            var editMenu = new ToolStripMenuItem("Правка");
            editMenu.DropDownItems.Add("Отменить", null, (_, _) => richTextBox1.Undo());
            editMenu.DropDownItems.Add("Повторить", null, (_, _) => richTextBox1.Redo());
            editMenu.DropDownItems.Add(new ToolStripSeparator());
            editMenu.DropDownItems.Add("Вырезать", null, (_, _) => richTextBox1.Cut());
            editMenu.DropDownItems.Add("Копировать", null, (_, _) => richTextBox1.Copy());
            editMenu.DropDownItems.Add("Вставить", null, (_, _) => richTextBox1.Paste());
            editMenu.DropDownItems.Add("Удалить выделение", null,
                (_, _) => richTextBox1.SelectedText = "");
            editMenu.DropDownItems.Add("Выделить всё", null, (_, _) => richTextBox1.SelectAll());
            menuStrip1.Items.Add(editMenu);

            var formatMenu = new ToolStripMenuItem("Формат");
            formatMenu.DropDownItems.Add("Шрифт…", null, ChooseFont);
            formatMenu.DropDownItems.Add("Цвет текста…", null, ChooseColor);
            formatMenu.DropDownItems.Add(new ToolStripSeparator());
            formatMenu.DropDownItems.Add("По левому краю", null,
                (_, _) => SetAlignment(HorizontalAlignment.Left));
            formatMenu.DropDownItems.Add("По центру", null,
                (_, _) => SetAlignment(HorizontalAlignment.Center));
            formatMenu.DropDownItems.Add("По правому краю", null,
                (_, _) => SetAlignment(HorizontalAlignment.Right));
            menuStrip1.Items.Add(formatMenu);
            toolStrip1.Items.Clear();
            toolStrip1.Items.Add("Открыть", null, OpenNote);
            toolStrip1.Items.Add("Сохранить RTF", null, SaveNote);
            toolStrip1.Items.Add("Предпросмотр", null, ShowPrintPreview);
            toolStrip1.Items.Add("Печать", null, PrintNote);

            statusStrip1.Items.Clear();
            statusStrip1.Items.Add(statusLabel);

            richTextBox1.TextChanged += (_, _) => UpdateStatus();

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, (_, _) =>
            {
                MessageBox.Show(this,
                    "СпортПрокат\nРедактор заметок по прокату",
                    "О программе");
            });
            menuStrip1.Items.Add(helpMenu);
            savedRtf = richTextBox1.Rtf ?? "";
            FormClosing += (_, e) => e.Cancel = !CanLeaveNote();
        }

        private void NewNote(object? sender, EventArgs e)
        {
            if (!CanLeaveNote())
                return;

            richTextBox1.Clear();
            richTextBox1.ClearUndo();
            MarkSaved("Новая заметка");
        }

        private bool CanLeaveNote()
        {
            if ((richTextBox1.Rtf ?? "") == savedRtf)
                return true;

            var answer = MessageBox.Show(
                this, "Сохранить изменения в заметке?", "Заметки по прокату",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            return answer == DialogResult.No ||
                (answer == DialogResult.Yes && SaveLocalNote(asRtf: true));
        }

        private void MarkSaved(string message)
        {
            savedRtf = richTextBox1.Rtf ?? "";
            statusLabel.Text = message;
        }

        private void UpdateStatus()
        {
            statusLabel.Text = (richTextBox1.Rtf ?? "") == savedRtf ? "Готово" : "Текст изменён";
        }

        private void SetAlignment(HorizontalAlignment alignment)
        {
            richTextBox1.SelectionAlignment = alignment;
            UpdateStatus();
        }

        private void ShowPageSetup(object? sender, EventArgs e)
        {
            using var dialog = new PageSetupDialog { Document = notePrintDocument };
            dialog.ShowDialog(this);
        }

        private void ShowPrintPreview(object? sender, EventArgs e)
        {
            using var dialog = new PrintPreviewDialog
            {
                Document = notePrintDocument,
                Width = 900,
                Height = 650
            };

            dialog.ShowDialog(this);
        }

        private void PrintNote(object? sender, EventArgs e)
        {
            using var dialog = new PrintDialog
            {
                Document = notePrintDocument,
                UseEXDialog = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                notePrintDocument.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось напечатать заметку. " + ex.Message);
            }
        }

        private void PrintNotePage(object? sender, PrintPageEventArgs e)
        {
            var graphics = e.Graphics;
            if (graphics == null || printOffset >= printText.Length)
                return;

            string remainingText = printText.Substring(printOffset);

            using var format = new StringFormat
            {
                FormatFlags = StringFormatFlags.LineLimit
            };

            graphics.MeasureString(
                remainingText,
                richTextBox1.Font,
                e.MarginBounds.Size,
                format,
                out int charactersFitted,
                out _);

            if (charactersFitted == 0)
            {
                e.Cancel = true;
                return;
            }

            graphics.DrawString(
                remainingText.Substring(0, charactersFitted),
                richTextBox1.Font,
                Brushes.Black,
                e.MarginBounds,
                format);

            printOffset += charactersFitted;
            e.HasMorePages = printOffset < printText.Length;
        }

        private void ChooseFont(object? sender, EventArgs e)
        {
            using var dialog = new FontDialog
            {
                Font = richTextBox1.SelectionFont ?? richTextBox1.Font
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                richTextBox1.SelectionFont = dialog.Font;
                UpdateStatus();
            }
        }

        private void ChooseColor(object? sender, EventArgs e)
        {
            using var dialog = new ColorDialog
            {
                Color = richTextBox1.SelectionColor
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                richTextBox1.SelectionColor = dialog.Color;
                UpdateStatus();
            }
        }

        private void OpenNote(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Поддерживаемые документы|*.txt;*.rtf;*.docx;*.pdf;*.xlsx"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string extension = Path.GetExtension(dialog.FileName).ToLowerInvariant();

                if (extension == ".txt" || extension == ".rtf")
                {
                    if (!CanLeaveNote())
                        return;

                    if (extension == ".txt")
                        richTextBox1.Text = File.ReadAllText(dialog.FileName);
                    else
                        richTextBox1.LoadFile(dialog.FileName, RichTextBoxStreamType.RichText);

                    richTextBox1.ClearUndo();
                    MarkSaved("Документ открыт");
                    return;
                }

                using var process = Process.Start(new ProcessStartInfo
                {
                    FileName = dialog.FileName,
                    UseShellExecute = true
                });
            }
            catch (Exception ex) when (ex is Win32Exception
                or IOException or UnauthorizedAccessException or ArgumentException)
            {
                MessageBox.Show(this, "Не удалось открыть документ. " + ex.Message);
            }
        }

        private void SaveText(object? sender, EventArgs e)
        {
            SaveLocalNote(asRtf: false);
        }

        private void SaveNote(object? sender, EventArgs e)
        {
            SaveLocalNote(asRtf: true);
        }

        private bool SaveLocalNote(bool asRtf)
        {
            string extension = asRtf ? "rtf" : "txt";
            string description = asRtf ? "Документ RTF" : "Текстовый файл";
            using var dialog = CreateSaveDialog(description, extension);

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return false;

            try
            {
                if (asRtf)
                    richTextBox1.SaveFile(dialog.FileName, RichTextBoxStreamType.RichText);
                else
                    File.WriteAllText(dialog.FileName, richTextBox1.Text);

                MarkSaved(asRtf ? "Сохранено в RTF" : "Сохранено в TXT");
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Не удалось сохранить заметку. " + ex.Message);
                return false;
            }
        }

        private static SaveFileDialog CreateSaveDialog(string description, string extension)
        {
            return new SaveFileDialog
            {
                Filter = $"{description} (*.{extension})|*.{extension}",
                DefaultExt = extension,
                FileName = $"Заметка по прокату.{extension}"
            };
        }

        private void SaveWord(object? sender, EventArgs e)
        {
            SaveOfficeFile(asPdf: false);
        }

        private void SavePdf(object? sender, EventArgs e)
        {
            SaveOfficeFile(asPdf: true);
        }

        private void SaveOfficeFile(bool asPdf)
        {
            const int WordFormat = 16;
            const int PdfFormat = 17;

            string extension = asPdf ? "pdf" : "docx";

            using var dialog = CreateSaveDialog(asPdf ? "Документ PDF" : "Документ Word", extension);

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var wordType = Type.GetTypeFromProgID("Word.Application");
                if (wordType == null)
                {
                    MessageBox.Show(this, "Microsoft Word недоступен.");
                    return;
                }

                var wordInstance = Activator.CreateInstance(wordType);
                if (wordInstance == null)
                {
                    MessageBox.Show(this, "Не удалось запустить Microsoft Word.");
                    return;
                }

                dynamic word = wordInstance;

                try
                {
                    dynamic document = word.Documents.Add();

                    try
                    {
                        document.Content.Text = richTextBox1.Text;
                        document.SaveAs2(dialog.FileName, asPdf ? PdfFormat : WordFormat);
                    }
                    finally
                    {
                        document.Close(0);
                    }
                }
                finally
                {
                    word.Quit(0);
                }

                MessageBox.Show(this, "Документ сохранён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось сохранить документ. " + ex.Message);
            }
        }

        private void RentalNotesForm_Load(object sender, EventArgs e)
        {
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void вводитьЗдесьToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }
    }
}
