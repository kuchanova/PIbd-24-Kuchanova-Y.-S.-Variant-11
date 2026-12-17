using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Builders
{
    public class PdfBuilder
    {
        private readonly Document _document;
        private readonly Section _section;

        public PdfBuilder()
        {
            _document = new Document();
            _document.Styles[StyleNames.Normal]!.Font.Name = "Arial";
            _document.Styles[StyleNames.Normal]!.Font.Size = 11;

            _section = _document.AddSection();

            _section.PageSetup.PageFormat = PageFormat.A4;
            _section.PageSetup.LeftMargin = Unit.FromCentimeter(2);
            _section.PageSetup.RightMargin = Unit.FromCentimeter(2);
        }

        public void AddHeader(string text)
        {
            var paragraph = _section.AddParagraph(text);

            paragraph.Format.Font.Size = 14;
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Alignment = ParagraphAlignment.Center;
            paragraph.Format.SpaceAfter = Unit.FromPoint(10);
        }

        public void AddText(string text)
        {
            var paragraph = _section.AddParagraph(text);

            paragraph.Format.SpaceAfter = Unit.FromPoint(6);
        }

        public void AddPieChart(IEnumerable<string> labels, IEnumerable<double> values)
        {
            var labelList = labels.ToList();
            var valueList = values.ToList();

            if (labelList.Count != valueList.Count)
                throw new ArgumentException("Количество названий и значений не совпадает.");

            if (valueList.Any(value => value < 0 || double.IsNaN(value) || double.IsInfinity(value)))
                throw new ArgumentException("Некорректные значения диаграммы.");

            if (valueList.Count == 0 || valueList.Sum() == 0)
            {
                AddText("Нет данных для построения диаграммы.");
                return;
            }

            var chart = _section.AddChart(ChartType.Pie2D);

            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(12);

            var series = chart.SeriesCollection.AddSeries();

            series.HasDataLabel = true;
            series.DataLabel.Position = DataLabelPosition.Center;
            series.DataLabel.Font.Name = "Arial";
            series.DataLabel.Font.Size = 11;

            foreach (var value in valueList)
            {
                series.Add(value);
            }

            var xSeries = chart.XValues.AddXSeries();

            xSeries.Add(labelList.ToArray());

            chart.RightArea.AddLegend();
        }

        public void Save(string fileName)
        {
            var renderer = new PdfDocumentRenderer();

            renderer.Document = _document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(fileName);
        }
    }
}