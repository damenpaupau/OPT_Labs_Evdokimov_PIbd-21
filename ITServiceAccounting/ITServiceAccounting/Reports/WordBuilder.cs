using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ITServiceAccounting.Reports
{
    public class WordBuilder : IDisposable
    {
        private readonly WordprocessingDocument _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            _document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = _document.AddMainDocumentPart();
            mainPart.Document = new Document();
            _body = mainPart.Document.AppendChild(new Body());
        }

        public WordBuilder AddHeader(string text)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());

            // Жирное начертание для названия сущности 
            run.AppendChild(new RunProperties(new Bold(), new FontSize { Val = "28" }));
            run.AppendChild(new Text(text));

            return this;
        }

        public WordBuilder AddTable(List<string[]> rows)
        {
            if (rows == null || rows.Count == 0)
                return this;

            var table = new Table();

            // Рамки таблицы и ширина 100% (5000 в пятидесятых долях процента)
            var tableProperties = new TableProperties(
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
                new TableBorders(
                    new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 }
                )
            );
            table.AppendChild(tableProperties);

            for (int i = 0; i < rows.Count; i++)
            {
                var tr = new TableRow();
                foreach (var cellText in rows[i])
                {
                    var tc = new TableCell();
                    var paragraph = new Paragraph();
                    var run = new Run();

                    // Шапку таблицы (нулевую строку) дополнительно выделяем жирным
                    if (i == 0)
                    {
                        run.AppendChild(new RunProperties(new Bold()));
                    }

                    run.AppendChild(new Text(cellText ?? string.Empty));
                    paragraph.AppendChild(run);
                    tc.AppendChild(paragraph);
                    tr.AppendChild(tc);
                }
                table.AppendChild(tr);
            }

            _body.AppendChild(table);
            _body.AppendChild(new Paragraph()); // Пустой абзац-отступ после таблицы

            return this;
        }

        public void Save()
        {
            _document.MainDocumentPart?.Document.Save();
            _document.Dispose();
        }

        public void Dispose()
        {
            _document?.Dispose();
        }
    }
}
