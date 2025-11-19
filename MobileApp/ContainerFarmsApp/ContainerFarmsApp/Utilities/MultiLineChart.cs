using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microcharts;
using SkiaSharp;

namespace ContainerFarmsApp.Utilities
{
    /// <summary>
    /// A custom class to display a multi line chart.
    /// Source: https://github.com/AlphaTechstudios/Xamarin-Forms/tree/master/Micro%20Charts/Micro%20Charts/Micro%20Charts
    /// </summary>
    public class MultiLineChart : LineChart
    {
        public IEnumerable<IEnumerable<ChartEntry>> MultiLineEntries { get; set; }
        public List<string> LegendNames { get; set; }

        private bool _initialized;
        private float _multiLineMax, _multiLineMin;
        private readonly List<SKPoint> _points = new();

        private void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;

            foreach (var multiLineEntry in MultiLineEntries)
            {
                foreach (var chartEntry in multiLineEntry)
                {
                    if (chartEntry.Value > _multiLineMax)
                        _multiLineMax = chartEntry.Value;
                    if (chartEntry.Value < _multiLineMin)
                        _multiLineMin = chartEntry.Value;
                }
            }
        }

        public override void DrawContent(SKCanvas canvas, int width, int height)
        {
            Initialize();

            Entries = MultiLineEntries.ElementAt(0);

            var valueLabelSizes = MeasureLabels(MultiLineEntries.ElementAt(0).Select(n => n.Label).ToArray());
            var footerHeight = CalculateFooterHeaderHeight(valueLabelSizes, Orientation.Horizontal);
            var itemSize = CalculateItemSize(width, height, footerHeight, 100);
            var origin = CalculateYOrigin(itemSize.Height, 100);

            foreach (var multiLineEntry in MultiLineEntries)
            {
                Entries = multiLineEntry;
                var temporaryPoints = CalculateMultiLinePoints(itemSize, origin, 100);
                _points.AddRange(temporaryPoints);
                DrawLine(canvas, temporaryPoints, itemSize);
                DrawPoints(canvas, temporaryPoints);
                DrawArea(canvas, temporaryPoints, itemSize, origin);
                DrawFooter(canvas, multiLineEntry.Select(n => n.Label).ToArray(), valueLabelSizes, temporaryPoints, itemSize, height, footerHeight);
                
            }

            DrawLegends(canvas, width, height);
        }

        private SKPoint[] CalculateMultiLinePoints(SKSize itemSize, float origin, int headerHeight)
        {
            var result = new List<SKPoint>();

            for (int i = 0; i < Entries.Count(); i++)
            {
                var entry = Entries.ElementAt(i);

                var x = Margin + (itemSize.Width / 2) + (i * (itemSize.Width + this.Margin));
                var y = headerHeight + (((_multiLineMax - entry.Value) / (_multiLineMax - _multiLineMin)) * itemSize.Height);
                var point = new SKPoint(x, y);
                result.Add(point);
            }

            return result.ToArray();
        }

        private void DrawLegends(SKCanvas canvas, int width, int height)
        {
            if (!LegendNames.Any())
                return;

            var colors = (from List<ChartEntry> l in MultiLineEntries select l[0].Color).ToList();

            const int RADIUS_SIZE = 20;

            using var paint = new SKPaint();

            paint.TextSize = LabelTextSize;
            paint.IsAntialias = true;
            paint.IsStroke = false;

            float x = 200 + RADIUS_SIZE * 2;
            float y = 50;

            foreach (string legend in LegendNames)
            {
                paint.Color = SKColor.Parse("#000000");
                canvas.DrawText(legend, x + RADIUS_SIZE + 10, y, paint);

                paint.Color = colors.ElementAt(LegendNames.IndexOf(legend));
                canvas.DrawCircle(x, y - RADIUS_SIZE / 2 - RADIUS_SIZE / 4, RADIUS_SIZE, paint);

                x += RADIUS_SIZE * 2 + this.LabelTextSize * (legend.Length / 2 + 2);
            }

            var minPoint = _points.Min(p => p.Y);
            var maxPoint = _points.Max(p => p.Y);

            paint.Color = SKColor.Parse("#000000");
            paint.TextSize = 20;
            canvas.DrawCircle(12, minPoint, 5, paint);
            canvas.DrawText(_multiLineMax.ToString(CultureInfo.InvariantCulture), 0, minPoint - 20, paint);
            canvas.DrawCircle(12, maxPoint, 5, paint);
            canvas.DrawText(_multiLineMin.ToString(CultureInfo.InvariantCulture), 0, maxPoint - 20, paint);

            var step = maxPoint / 8;
            var valueStep = _multiLineMax / 6;
            for (int i = 1; i < 6; i++)
            {
                var tt = (maxPoint - step * i);
                if (!(minPoint < (maxPoint - step * i)) ||
                    !(Math.Abs(minPoint - (maxPoint - step * i)) >= step)) continue;
                canvas.DrawCircle(12, (maxPoint - step * i), 5, paint);
                canvas.DrawText(Math.Round(valueStep * i).ToString(CultureInfo.InvariantCulture), 0, (maxPoint - step * i) - 20, paint);
            }
        }
    }
}
