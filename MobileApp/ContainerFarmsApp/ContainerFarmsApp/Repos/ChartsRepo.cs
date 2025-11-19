using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ContainerFarmsApp.Utilities;
using Microcharts;
using SkiaSharp;

namespace ContainerFarmsApp.Repos
{
    /// <summary>
    /// A basic repository that holds logic to create and get charts.
    /// </summary>
    public static class ChartsRepo
    {
        /// <summary>
        /// Gets a newly created line chart with provided data.
        /// </summary>
        /// <param name="data">The data to represent.</param>
        /// <returns>A new <see cref="LineChart"/>.</returns>
        public static LineChart GetLineChart(List<float> data)
        {
            const int MAX_ENTRIES = 10;
            const float SPACING = 0.001f;
            List<float> lastTenElements = new();

            if (data.Count < MAX_ENTRIES)
            {
                lastTenElements.AddRange(data);
            }
            else
            {
                for (int i = data.Count - 1; i >= data.Count - MAX_ENTRIES; i--)
                    lastTenElements.Add(data[i]);
            }

            var minValue = data.Count == 0 ? 0 : lastTenElements.Where(n => n == lastTenElements.Min()).ToList()[0];
            var maxValue = data.Count == 0 ? 0 : lastTenElements.Where(n => n == lastTenElements.Max()).ToList()[0];
            var maxValueWithSpacing = maxValue + (maxValue * SPACING);

            return new LineChart()
            {
                Entries = GetEntries(data),
                ValueLabelOrientation = Orientation.Horizontal,
                LabelOrientation = Orientation.Horizontal,

                LineSize = 8,
                PointMode = PointMode.Circle,
                PointSize = 18,
                MinValue = minValue,
                MaxValue = maxValueWithSpacing,
                LabelTextSize = 30
            };
        }

        /// <summary>
        /// Gets a newly created multi-line chart with provided data.
        /// </summary>
        /// <param name="data1">The first data to represent.</param>
        /// <param name="data2">The second data to represent.</param>
        /// <returns>A new <see cref="MultiLineChart"/>.</returns>
        public static MultiLineChart GetMultiLineChart(List<float> data1, List<float> data2)
        {
            var entriesData1 = GetEntries(data1);
            var entriesData2 = GetEntries(data2, "#0780eb");
            var entries = new List<List<ChartEntry>> { entriesData1, entriesData2 };

            return new MultiLineChart()
            {
                MultiLineEntries = entries,
                ValueLabelOrientation = Orientation.Horizontal,
                LabelOrientation = Orientation.Horizontal,
                LegendNames = new List<string>() { "Pitch", "Roll" },
                LineAreaAlpha = 0,
                PointAreaAlpha = 0,
                LineSize = 8,
                PointMode = PointMode.Circle,
                PointSize = 18,
                MinValue = data1.Count == 0 ? 0 : data1.Where(n => n == data1.Min()).ToList()[0],
                MaxValue = data1.Count == 0 ? 0 : data1.Where(n => n == data1.Max()).ToList()[0] + 0.5f,
                LabelTextSize = 40,
                IsAnimated = false
            };
        }

        /// <summary>
        /// Given the provided data, translate the data too <see cref="ChartEntry"/> objects,
        /// and style them accordingly.
        /// </summary>
        /// <param name="data">The data to convert.</param>
        /// <param name="color">The color for that data.</param>
        /// <returns></returns>
        private static List<ChartEntry> GetEntries(IReadOnlyList<float> data, string color = "#03B500")
        {
            const int MAX_ENTRIES = 10;

            var entries = new List<ChartEntry>();
            var startingIndex = data.Count > MAX_ENTRIES ? data.Count - MAX_ENTRIES : 0;
            var currentPosition = 1;

            for (int i = startingIndex; i < data.Count; i++)
            {
                entries.Add(new ChartEntry(data[i])
                {
                    Label = currentPosition.ToString(),
                    ValueLabel = data[i].ToString(CultureInfo.InvariantCulture),
                    Color = SKColor.Parse(color)
                });

                currentPosition++;
            }

            return entries;
        }
    }
}
