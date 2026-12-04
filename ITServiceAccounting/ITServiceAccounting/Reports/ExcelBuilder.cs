using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Globalization;

namespace ITServiceAccounting.Reports
{
    public enum ExcelStyleIndex : uint
    {
        Normal = 0,       // Обычный текст без рамки
        Bold = 1,         // Жирный текст без рамки (заголовок отчета)
        NormalBorder = 2, // Обычный текст с рамкой (строки таблицы)
        BoldBorder = 3    // Жирный текст с рамкой (шапка таблицы и строка "Всего")
    }

    public class ExcelBuilder : IDisposable
    {
        private readonly SpreadsheetDocument _document;
        private readonly WorkbookPart _workbookPart;
        private readonly WorksheetPart _worksheetPart;
        private readonly List<Row> _rows = new();
        private readonly List<MergeCell> _mergeCells = new();
        private readonly Dictionary<int, int> _maxColumnLengths = new();
        private uint _currentRowIndex = 1;

        public ExcelBuilder(string filePath, string sheetName = "Отчет")
        {
            _document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            _workbookPart = _document.AddWorkbookPart();
            _workbookPart.Workbook = new Workbook();

            // Обязательно добавляем таблицу стилей в книгу
            var stylesPart = _workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = GenerateStylesheet();
            stylesPart.Stylesheet.Save();

            _worksheetPart = _workbookPart.AddNewPart<WorksheetPart>();
            _worksheetPart.Worksheet = new Worksheet();

            var sheets = _workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = _workbookPart.GetIdOfPart(_worksheetPart),
                SheetId = 1,
                Name = sheetName
            });
        }

        public ExcelBuilder AddTitle(string title, int columnsCount)
        {
            var row = new Row { RowIndex = _currentRowIndex };

            for (int col = 1; col <= columnsCount; col++)
            {
                string cellRef = $"{GetColumnName(col)}{_currentRowIndex}";
                row.Append(new Cell
                {
                    CellReference = cellRef,
                    DataType = CellValues.String,
                    CellValue = new CellValue(col == 1 ? title : string.Empty),
                    StyleIndex = (uint)ExcelStyleIndex.Bold
                });
            }

            _rows.Add(row);

            if (columnsCount > 1)
            {
                _mergeCells.Add(new MergeCell
                {
                    Reference = $"A{_currentRowIndex}:{GetColumnName(columnsCount)}{_currentRowIndex}"
                });
            }

            _currentRowIndex++;
            _currentRowIndex++; // Пустая строка-отступ после заголовка
            return this;
        }

        public ExcelBuilder AddHeaderRow(string[] headers)
        {
            AddStyledRow(headers, ExcelStyleIndex.BoldBorder, isNumericColumn: null);
            return this;
        }

        public ExcelBuilder AddDataRow(string[] values, bool[] isNumericColumn = null)
        {
            AddStyledRow(values, ExcelStyleIndex.NormalBorder, isNumericColumn);
            return this;
        }

        public ExcelBuilder AddTotalRow(string[] values, bool[] isNumericColumn = null)
        {
            AddStyledRow(values, ExcelStyleIndex.BoldBorder, isNumericColumn);
            return this;
        }

        private void AddStyledRow(string[] values, ExcelStyleIndex style, bool[] isNumericColumn)
        {
            var row = new Row { RowIndex = _currentRowIndex };

            for (int i = 0; i < values.Length; i++)
            {
                int colNumber = i + 1;
                string rawValue = values[i] ?? string.Empty;
                string cellRef = $"{GetColumnName(colNumber)}{_currentRowIndex}";

                // Учитываем длину текста для автоподбора ширины столбца
                if (!_maxColumnLengths.ContainsKey(colNumber) || rawValue.Length > _maxColumnLengths[colNumber])
                {
                    _maxColumnLengths[colNumber] = rawValue.Length;
                }

                bool isNumber = isNumericColumn != null
                    && i < isNumericColumn.Length
                    && isNumericColumn[i]
                    && decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out _);

                row.Append(new Cell
                {
                    CellReference = cellRef,
                    DataType = isNumber ? CellValues.Number : CellValues.String,
                    CellValue = new CellValue(rawValue),
                    StyleIndex = (uint)style
                });
            }

            _rows.Add(row);
            _currentRowIndex++;
        }

        public void Save()
        {
            // В OpenXML элемент Columns обязан идти до SheetData
            if (_maxColumnLengths.Any())
            {
                var columns = new Columns();
                foreach (var kvp in _maxColumnLengths.OrderBy(x => x.Key))
                {
                    double width = Math.Max(kvp.Value + 5, 12);
                    columns.Append(new Column
                    {
                        Min = (uint)kvp.Key,
                        Max = (uint)kvp.Key,
                        Width = width,
                        CustomWidth = true,
                        BestFit = true
                    });
                }
                _worksheetPart.Worksheet.Append(columns);
            }

            var sheetData = _worksheetPart.Worksheet.AppendChild(new SheetData());
            foreach (var row in _rows)
            {
                sheetData.Append(row);
            }

            if (_mergeCells.Any())
            {
                var mergeCells = new MergeCells();
                foreach (var mc in _mergeCells)
                {
                    mergeCells.Append(mc);
                }
                _worksheetPart.Worksheet.Append(mergeCells);
            }

            _worksheetPart.Worksheet.Save();
            _workbookPart.Workbook.Save();
            _document.Dispose();
        }

        private static Stylesheet GenerateStylesheet()
        {
            // 1. Шрифты (0 - обычный, 1 - жирный)
            var fonts = new Fonts(
            new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
            new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" })
            );

            // 2. Заливки (индексы 0 и 1 зарезервированы стандартом OpenXML)
            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
            );

            // 3. Границы (0 - без рамок, 1 - тонкая рамка со всех 4 сторон)
            var borders = new Borders(
                new Border(),
                new Border(
                    new LeftBorder { Style = BorderStyleValues.Thin },
                    new RightBorder { Style = BorderStyleValues.Thin },
                    new TopBorder { Style = BorderStyleValues.Thin },
                    new BottomBorder { Style = BorderStyleValues.Thin },
                    new DiagonalBorder()
                )
            );

            // 4. Форматы ячеек (индексы совпадают с enum ExcelStyleIndex)
            var cellFormats = new CellFormats(
                new CellFormat { FontId = 0, FillId = 0, BorderId = 0, ApplyFont = true },
                new CellFormat { FontId = 1, FillId = 0, BorderId = 0, ApplyFont = true },
                new CellFormat { FontId = 0, FillId = 0, BorderId = 1, ApplyFont = true, ApplyBorder = true },
                new CellFormat { FontId = 1, FillId = 0, BorderId = 1, ApplyFont = true, ApplyBorder = true }
            );

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }

        private static string GetColumnName(int columnIndex)
        {
            string columnName = string.Empty;
            while (columnIndex > 0)
            {
                int modulo = (columnIndex - 1) % 26;
                columnName = Convert.ToChar('A' + modulo) + columnName;
                columnIndex = (columnIndex - modulo) / 26;
            }
            return columnName;
        }

        public void Dispose()
        {
            _document?.Dispose();
        }
    }
}
