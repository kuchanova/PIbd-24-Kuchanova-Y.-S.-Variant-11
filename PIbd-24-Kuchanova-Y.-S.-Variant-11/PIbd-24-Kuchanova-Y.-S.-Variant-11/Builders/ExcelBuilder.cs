using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace LibraryApp.Builders
{
    public class ExcelBuilder
    {
        private readonly SheetData _sheetData = new SheetData();

        public void AddHeader(string text)
        {
            var row = new Row();

            row.Append(CreateCell(text, 1));

            _sheetData.Append(row);
        }

        public void AddText(string text)
        {
            var row = new Row();

            row.Append(CreateCell(text, 0));

            _sheetData.Append(row);
        }

        public void AddTable(IEnumerable<object[]> data, object[] totalRow)
        {
            var rows = data.ToList();

            if (rows.Count == 0)
                throw new ArgumentException("Таблица не содержит данных.");

            int columnCount = rows.First().Length;

            if (columnCount == 0)
                throw new ArgumentException("Таблица не содержит столбцов.");

            if (rows.Any(row => row.Length != columnCount))
                throw new ArgumentException("Количество значений в строках не совпадает.");

            if (totalRow.Length != columnCount)
                throw new ArgumentException("Некорректное количество столбцов итоговой строки.");

            _sheetData.Append(CreateRow(rows.First(), 3));

            foreach (var row in rows.Skip(1))
            {
                _sheetData.Append(CreateRow(row, 2));
            }

            _sheetData.Append(CreateRow(totalRow, 3));
        }

        private Row CreateRow(object[] values, uint styleIndex)
        {
            var cells = values.Select(value => CreateCell(value, styleIndex));

            return new Row(cells);
        }

        private Cell CreateCell(object? value, uint styleIndex)
        {
            var cell = new Cell
            {
                StyleIndex = styleIndex
            };

            if (value is int || value is long || value is double || value is decimal || value is float)
            {
                cell.DataType = CellValues.Number;
                cell.CellValue = new CellValue(Convert.ToString(value, CultureInfo.InvariantCulture) ?? "0");
            }
            else
            {
                cell.DataType = CellValues.InlineString;
                cell.InlineString = new InlineString(new Text(value?.ToString() ?? string.Empty));
            }

            return cell;
        }

        private Stylesheet CreateStyles()
        {
            var fonts = new Fonts(
                new Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
                new Font(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Calibri" }),
                new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" })
            );

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
            );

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

            var cellFormats = new CellFormats(
                new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },
                new CellFormat { FontId = 1, FillId = 0, BorderId = 0, ApplyFont = true },
                new CellFormat(new Alignment { Vertical = VerticalAlignmentValues.Center, WrapText = true })
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 1,
                    ApplyBorder = true,
                    ApplyAlignment = true
                },
                new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true })
                {
                    FontId = 2,
                    FillId = 0,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyBorder = true,
                    ApplyAlignment = true
                }
            );

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }

        public void Save(string fileName)
        {
            using var document = SpreadsheetDocument.Create(fileName, SpreadsheetDocumentType.Workbook);

            var workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStyles();
            stylesPart.Stylesheet.Save();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();

            var columnCount = _sheetData.Elements<Row>()
                .Select(row => row.Elements<Cell>().Count())
                .DefaultIfEmpty(1)
                .Max();

            var columns = new Columns(
                new Column { Min = 1, Max = 1, Width = 35, CustomWidth = true }
            );

            if (columnCount > 1)
            {
                columns.Append(new Column { Min = 2, Max = (uint)columnCount, Width = 25, CustomWidth = true });
            }

            worksheetPart.Worksheet = new Worksheet(columns, (SheetData)_sheetData.CloneNode(true));

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());

            var sheet = new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            };

            sheets.Append(sheet);

            worksheetPart.Worksheet.Save();
            workbookPart.Workbook.Save();
        }
    }
}