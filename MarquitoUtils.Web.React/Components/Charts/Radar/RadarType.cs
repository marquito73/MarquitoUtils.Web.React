namespace MarquitoUtils.Web.React.Components.Charts.Radar
{
    /// <summary>
    /// Represents a radar type used in a radar chart. A radar type defines the properties of a data series in the radar chart, 
    /// including its name, data key, stroke color, and fill color.
    /// </summary>
    public sealed class RadarType
    {
        /// <summary>
        /// Gets or sets the name of the radar type. This property represents the label or identifier for the data series in the radar chart.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the data key associated with the radar type. This property is used to map the radar type to the corresponding data in the chart.
        /// </summary>
        public string DataKey { get; set; }
        /// <summary>
        /// Gets or sets the stroke color of the radar type. This property defines the color of the outline of the radar type in the chart.
        /// </summary>
        public string StrokeColor { get; set; }
        /// <summary>
        /// Gets or sets the fill color of the radar type. This property defines the color used to fill the area of the radar type in the chart.
        /// </summary>
        public string FillColor { get; set; }
    }
}
