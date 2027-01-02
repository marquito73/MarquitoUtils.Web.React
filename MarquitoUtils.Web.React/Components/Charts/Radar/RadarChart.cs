namespace MarquitoUtils.Web.React.Components.Charts.Radar
{
    /// <summary>
    /// A radar chart is a graphical method of displaying multivariate data in the form of a two-dimensional chart of three or more quantitative variables represented on axes starting from the same point.
    /// </summary>
    /// <typeparam name="TData">The type of data used in the radar chart.</typeparam>
    public sealed class RadarChart<TData> : Chart<TData>
        where TData : IRadarData
    {
        /// <summary>
        /// Gets or sets the radar types for the radar chart. Each radar type represents a different data series in the chart.
        /// </summary>
        public ISet<RadarType> RadarTypes { get; set; } = new HashSet<RadarType>();
        /// <summary>
        /// Gets or sets the color of the radar grid lines in the chart. This property allows customization of the grid line color to enhance the visual appearance of the radar chart.
        /// </summary>
        public required string RadarGridColor { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="RadarChart{TData}"/> class with the specified identifier.
        /// </summary>
        /// <param name="id">The identifier for the radar chart.</param>
        public RadarChart(string id) : base(id)
        {
        }

        /// <summary>
        /// Adds a new radar type to the radar chart with the specified properties, including name, data key, stroke color, and fill color. This method allows dynamic addition of radar types to the chart.
        /// </summary>
        /// <param name="name">The name of the radar type.</param>
        /// <param name="dataKey">The data key associated with the radar type.</param>
        /// <param name="strokeColor">The stroke color of the radar type.</param>
        /// <param name="fillColor">The fill color of the radar type.</param>
        public void AddRadarType(string name, string dataKey, string strokeColor, string fillColor)
        {
            this.RadarTypes.Add(new RadarType()
            {
                Name = name,
                DataKey = dataKey,
                StrokeColor = strokeColor,
                FillColor = fillColor,
            });
        }
    }
}
