namespace MarquitoUtils.Web.React.Components.Charts
{
    /// <summary>
    /// Represents a base class for chart components that can be rendered in a web application. 
    /// This class provides common properties and functionality for different types of charts, allowing developers to create various chart types by extending this base class.
    /// </summary>
    /// <typeparam name="TData">The type of data used by the chart, which must implement the <see cref="IChartData"/> interface.</typeparam>
    public abstract class Chart<TData> : Component
        where TData : IChartData
    {
        /// <summary>
        /// Gets or sets the data used by the chart. This property holds a collection of data points that will be visualized in the chart, allowing developers to bind their data to the chart component for rendering.
        /// </summary>
        public IList<TData> Data { get; set; } = new List<TData>();
        /// <summary>
        /// Gets or sets the color of the labels in the chart. This property allows customization of the label color to enhance the visual appearance of the chart.
        /// </summary>
        public required string LabelColor { get; set; }
        /// <summary>
        /// Gets or sets the size of the labels in the chart. This property allows customization of the label size to improve readability and visual presentation.
        /// </summary>
        public required int LabelSize { get; set; }
        /// <summary>
        /// Gets or sets the title of the chart. This property represents the main heading or title displayed on the chart.
        /// </summary>
        public required string ChartTitle { get; set; }
        /// <summary>
        /// Gets or sets the color of the chart title. This property allows customization of the title color to enhance the visual appearance of the chart.
        /// </summary>
        public required string ChartTitleColor { get; set; }
        /// <summary>
        /// Gets or sets the size of the chart title. This property allows customization of the title size to improve readability and visual presentation.  
        /// </summary>
        public required int ChartTitleSize { get; set; }
        /// <summary>
        /// Gets or sets the background color of the chart. This property allows customization of the chart's background color to enhance its visual appearance.
        /// </summary>
        public required string? BackgroundColor { get; set; }
        protected Chart(string id) : base(id)
        {
        }
    }
}
