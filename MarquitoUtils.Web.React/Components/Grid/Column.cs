using MarquitoUtils.Main.Common.Enums;
using MarquitoUtils.Web.React.Enums;
using System.Text.Json.Serialization;

namespace MarquitoUtils.Web.React.Components.Grid
{
    /// <summary>
    /// Represents a column in a grid component.
    /// </summary>
    public sealed class Column : Component
    {
        /// <summary>
        /// Gets or sets the caption of the column.
        /// </summary>
        public string Caption { get; set; }
        /// <summary>
        /// Gets or sets the column number, which indicates the position of the column in the grid.
        /// </summary>
        public int ColNumber { get; set; }
        /// <summary>
        /// Gets or sets the column group, which can be used to group columns together in the grid.
        /// </summary>
        [JsonNumberHandling(JsonNumberHandling.WriteAsString)]
        public int ColGroup { get; set; }
        /// <summary>
        /// Gets or sets the type of the column, indicating its content or behavior.
        /// </summary>
        public ColumnType ColType { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether the column is editable.
        /// </summary>
        public bool IsEditable { get; set; }
        /// <summary>
        /// Gets or sets the check mode for the column, which determines how the column's data is validated or checked.
        /// </summary>
        public CheckModeType CheckMode { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Column"/> class with the specified parameters.
        /// </summary>
        /// <param name="id">The unique identifier of the column.</param>
        /// <param name="caption">The caption of the column.</param>
        /// <param name="colNumber">The column number, which indicates the position of the column in the grid.</param>
        /// <param name="colType">The type of the column, indicating its content or behavior.</param>
        public Column(string id, string caption, int colNumber, ColumnType colType)
            : base(id)
        {
            this.Caption = caption;
            this.ColNumber = colNumber;
            this.ColType = colType;
        }
    }
}
