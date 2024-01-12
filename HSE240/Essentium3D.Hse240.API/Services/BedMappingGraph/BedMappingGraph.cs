using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Services.BedMappingGraph.Interpolations;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyModel;
using OxyPlot;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using OxyPlot.Series;
using System.Reflection;

namespace Essentium3D.Hse240.API.Services.BedMappingGraph
{
    public class BedMappingGraph : IBedMappingGraph
    {
        private readonly IHseBase _hseBase;
        private readonly IRepository<BedPlanarizationRanges> _repository;
        public BedMappingGraph(IHseBase hseBase, IRepository<BedPlanarizationRanges> repository)
        {
            _hseBase = hseBase;
            _repository = repository;
        }

        private const int PlotWidth = 980;
        private const int PlotHeight = 680;
        public async Task GenerateSvg(int ToolHeadId, Stream stream)
        {
            var product = _hseBase as Hse240.Models.Hse240;

            List<double[]> results = ToolHeadId == 0 ? product.BedMapResults.BedMapResultsT0 : product.BedMapResults.BedMapResultsT1;

            int minX = (int)results.FirstOrDefault()[0];
            int minY = (int)results.FirstOrDefault()[1];
            int maxX = (int)results.LastOrDefault()[0];
            int maxY = (int)results.LastOrDefault()[1];
            int sizeX = maxX - minX;
            int sizeY = maxY - minY;

            results.ForEach((D) =>
            {
                D[0] = D[0] - minX;
                D[1] = D[1] - minY;
            });

            var data = Shepard.Process(results, sizeX, sizeY);

            var HeatMapSeries = new HeatMapSeries();
            HeatMapSeries.Interpolate = false;
            HeatMapSeries.X0 = 0;
            HeatMapSeries.X1 = maxX;
            HeatMapSeries.Y0 = 0;
            HeatMapSeries.Y1 = maxY;

            HeatMapSeries.Data = data;

            PlotModel plot = new PlotModel();
            var backgroud = "#021C24";
            var fontColor = "#FFFFFF";
            var LineColor = "#FFFFFF";
            var ThicknessColor = "#FFFFFF";

            plot.PlotMargins = new OxyThickness(120, 30, 120, 80);
            plot.Background = OxyColor.Parse(backgroud);
            plot.DefaultFont = "Roboto";
            plot.Series.Insert(0, HeatMapSeries);

            var colorAxis = new RangeColorAxis();
            colorAxis.ClearRanges();
            var Ranges = await _repository.All().OrderBy(D => D.MaxValue).ToListAsync();
            colorAxis.Maximum = Ranges.Max(s => s.MaxValue);
            colorAxis.Minimum = Ranges.Min(s => s.MinValue);
            colorAxis.IsZoomEnabled = false;
            colorAxis.AxislineColor= OxyColors.Transparent;
            colorAxis.AxislineStyle= LineStyle.Solid;
            colorAxis.CropGridlines = true;
            colorAxis.ExtraGridlineColor= OxyColors.Transparent;
            colorAxis.MajorGridlineColor= OxyColors.Transparent;
            colorAxis.MinorGridlineColor = OxyColor.Parse(LineColor);
            colorAxis.TicklineColor= OxyColor.Parse(LineColor);
            colorAxis.IntervalLength = 40;
            colorAxis.IsPanEnabled = true;
            colorAxis.Position = AxisPosition.Right;
            colorAxis.TextColor = OxyColor.Parse(fontColor);
            colorAxis.TitleColor = OxyColor.Parse(fontColor);
            colorAxis.MinimumMargin = 1;
            colorAxis.Title = " ";
            colorAxis.StartPosition = 0.02;
            colorAxis.EndPosition = 0.98;
            colorAxis.AxisTitleDistance = 60;
            Ranges.ForEach(s =>
            {
                colorAxis.AddRange(s.MinValue, s.MaxValue, OxyColor.FromRgb((Byte)s.R, (Byte)s.G, (Byte)s.B));
            });


            var XAxis = new LinearAxis();
            XAxis.Position = AxisPosition.Bottom;
            XAxis.TextColor = OxyColor.Parse(fontColor);
            XAxis.AxislineColor = OxyColor.Parse(LineColor);
            XAxis.TicklineColor = OxyColor.Parse(ThicknessColor);
            XAxis.MinorGridlineColor = OxyColor.Parse(ThicknessColor);
            XAxis.MajorGridlineColor = OxyColor.Parse(ThicknessColor);
            XAxis.ExtraGridlineColor = OxyColor.Parse(LineColor);
            XAxis.TickStyle = TickStyle.Outside;
            XAxis.MinorTicklineColor = OxyColor.Parse(LineColor);
            XAxis.TicklineColor = OxyColor.Parse(LineColor);
            XAxis.AxislineStyle = LineStyle.Solid;
            XAxis.AxislineThickness = 1;
            XAxis.MajorGridlineStyle = LineStyle.Dash;
            XAxis.MinorGridlineStyle = LineStyle.Dash;
            XAxis.MajorGridlineThickness = 1;
            XAxis.MinorGridlineThickness = 1;
            XAxis.IntervalLength = 100;
            XAxis.Minimum = 0;
            XAxis.Maximum = sizeX;
            XAxis.IsZoomEnabled = false;
            XAxis.IsPanEnabled = false;
            XAxis.FontSize = 14;
            XAxis.TitleColor = OxyColor.Parse(fontColor);
            XAxis.TitleFontSize = 21;
            XAxis.Title = "mm";
            XAxis.TitleFontWeight = 500;
            XAxis.AxisTitleDistance = 29;
            XAxis.ClipTitle = false;
            XAxis.AxisDistance = 1;
            XAxis.AxisTickToLabelDistance = 15;

            var YAxis = new LinearAxis() { Position = AxisPosition.Left };

            YAxis.TextColor = OxyColor.Parse(fontColor);
            YAxis.AxislineColor = OxyColor.Parse(LineColor);
            YAxis.TicklineColor = OxyColor.Parse(LineColor);
            YAxis.MinorGridlineColor = OxyColor.Parse(ThicknessColor);
            YAxis.MajorGridlineColor = OxyColor.Parse(ThicknessColor);
            YAxis.ExtraGridlineColor = OxyColor.Parse(LineColor);
            YAxis.TickStyle = TickStyle.Outside;
            YAxis.AxislineStyle = LineStyle.Solid;
            YAxis.AxislineThickness = 1;
            YAxis.MajorGridlineStyle = LineStyle.Dash;
            YAxis.MinorGridlineStyle = LineStyle.Dash;
            YAxis.MajorGridlineThickness = 1;
            YAxis.MinorGridlineThickness = 1;
            YAxis.Minimum = 0;
            YAxis.Maximum = sizeY;
            YAxis.IsZoomEnabled = false;
            YAxis.IsPanEnabled = false;
            YAxis.FontSize = 14;
            YAxis.TitleColor = OxyColor.Parse(fontColor);
            YAxis.TitleFontSize = 21;
            YAxis.TitleFontWeight = 500;
            YAxis.AxisDistance = 1;
            YAxis.MinorTicklineColor = OxyColor.Parse(LineColor);
            YAxis.TicklineColor = OxyColor.Parse(LineColor);
            YAxis.IntervalLength = 100;

            plot.Axes.Add(XAxis);
            plot.Axes.Add(YAxis);
            plot.Axes.Add(colorAxis);

            
            plot.PlotAreaBorderColor = OxyColors.Transparent;


            var assembly = typeof(BedMappingGraph).GetTypeInfo().Assembly;
            using var Axis = assembly.GetManifestResourceStream("Essentium3D.Hse240.API.Assets.GraphArrows.png");
            var memoryStream = new MemoryStream();
            Axis.CopyTo(memoryStream);
            memoryStream.Position = 0;
            OxyImage image;
            image = new OxyImage(memoryStream);
            var anotation = new ImageAnnotation
            {
                ImageSource = image,
                Opacity = 0.2,
                X = new PlotLength(0.05, PlotLengthUnit.RelativeToViewport),
                Y = new PlotLength(1, PlotLengthUnit.RelativeToViewport),
                OffsetY = new PlotLength(-35, PlotLengthUnit.ScreenUnits),
                OffsetX = new PlotLength(-35, PlotLengthUnit.ScreenUnits),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Bottom
            };

            plot.Annotations.Add(anotation);
            
            plot.Annotations.Add(new DelegateAnnotation(rc =>
            {
                rc.DrawText(new ScreenPoint(15, 350), "mm", OxyColor.Parse(fontColor), fontFamily: "Poppins", fontSize: 20);
                rc.DrawText(new ScreenPoint(920, 350), "mm", OxyColor.Parse(fontColor), fontFamily: "Poppins", fontSize: 20);
                rc.DrawText(new ScreenPoint(850, 30), "too far", OxyColor.Parse(fontColor), fontFamily: "Poppins", fontSize: 20);
                rc.DrawText(new ScreenPoint(850, 650), "too close", OxyColor.Parse(fontColor), fontFamily: "Poppins", fontSize: 20);
            }));


                var exporter = new SvgExporter { Width = PlotWidth, Height = PlotHeight };
            exporter.Export(plot, stream);

        }
    }
}
