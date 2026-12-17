using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Builders
{
    public class WordBuilder
    {
        private readonly Body _body = new Body();

        public void AddHeader(string text)
        {
            var run = new Run(new RunProperties(new Bold(), new FontSize { Val = "28" }), new Text(text));
            var paragraph = new Paragraph(run);

            _body.Append(paragraph);
        }

        public void AddText(string text)
        {
            var run = new Run(new Text(text));
            var paragraph = new Paragraph(run);

            _body.Append(paragraph);
        }

        public void AddTable(IEnumerable<string[]> data, int[] columnWidths)
        {
            var rows = data.ToList();

            if (rows.Count == 0)
                throw new ArgumentException("Таблица не содержит данных.");

            if (columnWidths.Length == 0 || columnWidths.Any(width => width <= 0))
                throw new ArgumentException("Некорректная ширина столбцов.");

            if (rows.Any(row => row.Length != columnWidths.Length))
                throw new ArgumentException("Количество значений не соответствует количеству столбцов.");

            var table = new Table();

            var borders = new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 },
                new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
            );

            var properties = new TableProperties(
                new TableWidth { Width = columnWidths.Sum().ToString(), Type = TableWidthUnitValues.Dxa },
                borders,
                new TableLayout { Type = TableLayoutValues.Fixed }
            );

            table.Append(properties);

            var grid = new TableGrid(columnWidths.Select(width => new GridColumn { Width = width.ToString() }));

            table.Append(grid);

            table.Append(CreateRow(rows.First(), columnWidths, true));

            foreach (var row in rows.Skip(1))
            {
                table.Append(CreateRow(row, columnWidths, false));
            }

            _body.Append(table);
            _body.Append(new Paragraph());
        }

        private TableRow CreateRow(string[] values, int[] columnWidths, bool isBold)
        {
            var cells = values.Select((value, index) =>
            {
                var run = new Run(new Text(value ?? string.Empty));

                if (isBold)
                {
                    run.PrependChild(new RunProperties(new Bold()));
                }

                var cell = new TableCell(
                    new TableCellProperties(new TableCellWidth { Width = columnWidths[index].ToString(), Type = TableWidthUnitValues.Dxa }),
                    new Paragraph(run)
                );

                return cell;
            });

            return new TableRow(cells);
        }

        public void Save(string fileName)
        {
            using var document = WordprocessingDocument.Create(fileName, WordprocessingDocumentType.Document);

            var mainPart = document.AddMainDocumentPart();

            mainPart.Document = new Document((Body)_body.CloneNode(true));
            mainPart.Document.Save();
        }
    }
}