using MarquitoUtils.Main.Common.Enums;

namespace MarquitoUtils.Web.React.Components.Grid
{
    /// <summary>
    /// Represents a cell in a grid component, containing information about its value, position, and type.
    /// </summary>
    public sealed class Cell : Component
    {
        /// <summary>
        /// Gets or sets the value of the cell, which can be of any object type.
        /// </summary>
        public object Value { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether the cell is editable. 
        /// If true, the cell can be modified by the user; otherwise, it is read-only.
        /// </summary>
        public bool IsEditable { get; set; }
        /// <summary>
        /// Gets or sets the row number of the cell within the grid, indicating its vertical position.
        /// </summary>
        public int RowNumber { get; set; }
        /// <summary>
        /// Gets or sets the column number of the cell within the grid, indicating its horizontal position.
        /// </summary>
        public int ColNumber { get; set; }
        /// <summary>
        /// Gets or sets the name of the column to which the cell belongs.
        /// </summary>
        public string ColName { get; set; }
        /// <summary>
        /// Gets or sets the type of the cell, indicating its content or behavior.
        /// </summary>
        public ColumnType CellType { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Cell"/> class with the specified id, column number, row number, and value.
        /// </summary>
        /// <param name="id">The unique identifier of the cell.</param>
        /// <param name="colNumber">The column number of the cell within the grid.</param>
        /// <param name="rowNumber">The row number of the cell within the grid.</param>
        /// <param name="value">The value of the cell.</param>
        public Cell(string id, int colNumber, int rowNumber, object value)
            : base(id)
        {
            this.ColNumber = colNumber;
            this.RowNumber = rowNumber;
            this.Value = value;
        }
    }
}
