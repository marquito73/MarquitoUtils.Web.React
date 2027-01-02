namespace MarquitoUtils.Web.React.Components.Charts.Radar
{
    /// <summary>
    /// Interface for radar chart data.
    /// </summary>
    public interface IRadarData : IChartData
    {
        /// <summary>
        /// Gets or sets the labels for the radar chart.
        /// </summary>
        public string Subject { get; set; }
    }
}
