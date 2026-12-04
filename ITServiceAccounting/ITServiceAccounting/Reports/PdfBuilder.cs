using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace ITServiceAccounting.Reports
{
    public class PdfBuilder
    {
        private readonly Document _document;

        public PdfBuilder()
        {
            _document = new Document();
            DefineStyles();
        }

        private void DefineStyles()
        {
            var normalStyle = _document.Styles["Normal"];
            normalStyle.Font.Name = "Arial";
            normalStyle.Font.Size = 11;

            // Жирный стиль для заголовка диаграммы 
            var boldStyle = _document.Styles.AddStyle("NormalBold", "Normal");
            boldStyle.Font.Bold = true;
            boldStyle.Font.Size = 14;
        }

        public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
        {
            var section = _document.AddSection();

            var titleParagraph = section.AddParagraph(title, "NormalBold");
            titleParagraph.Format.SpaceAfter = Unit.FromCentimeter(0.5);

            var chart = new Chart(ChartType.Pie2D)
            {
                Width = Unit.FromCentimeter(16),
                Height = Unit.FromCentimeter(12)
            };

            // Передаём числовые значения секторов
            var series = chart.SeriesCollection.AddSeries();
            series.Add(data.Select(x => x.Value).ToArray());

            // Передаём текстовые подписи категорий
            var xSeries = chart.XValues.AddXSeries();
            xSeries.Add(data.Select(x => x.Caption).ToArray());

            // Отображение процентов на секторах и легенды справа
            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

            var legend = chart.RightArea.AddLegend();
            legend.Format.Font.Name = "Arial";
            legend.Format.Font.Size = 10;

            section.Add(chart);
            return this;
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer(true)
            {
                Document = _document
            };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}
