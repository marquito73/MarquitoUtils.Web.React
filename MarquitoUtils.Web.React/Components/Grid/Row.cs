using MarquitoUtils.Main.Common.Tools;
using System.Text;
using System.Text.Json.Serialization;

namespace MarquitoUtils.Web.React.Components.Grid
{
    /// <summary>
    /// Represents a row in a grid component, containing a collection of cells and associated columns.
    /// </summary>
    public sealed class Row : Component, IComparable<Row>
    {
        /// <summary>
        /// Gets or sets the row number, which uniquely identifies the row within the grid.
        /// </summary>
        [JsonRequired]
        public int RowNumber { get; set; }
        /// <summary>
        /// Gets or sets the collection of cells contained within the row. Each cell corresponds to a specific column in the grid.
        /// </summary>
        [JsonRequired]
        private ISet<Cell> Cells { get; set; } = new HashSet<Cell>();
        /// <summary>
        /// Gets or sets the collection of columns associated with the row. Each column defines the structure and properties of the corresponding cells in the row.
        /// </summary>
        [JsonRequired]
        private ISet<Column> Columns { get; set; } = new HashSet<Column>();
        /// <summary>
        /// Gets a serialized representation of the cells in the row, ordered by their column numbers. This property is used for JSON serialization and provides a convenient way to access the cells in a structured format.
        /// </summary>
        [JsonPropertyName("Cells")]
        public IEnumerable<Cell> SerializedCells => this.Columns.OrderBy(column => column.ColNumber)
            .Select(column => this.GetCell(column.ColNumber));

        /// <summary>
        /// Initializes a new instance of the Row class with the specified identifier, row number, and associated columns. 
        /// This constructor sets up the row with its unique identifier, row number, and the collection of columns that define the structure of the cells within the row.
        /// </summary>
        /// <param name="id">The unique identifier of the row.</param>
        /// <param name="rowNumber">The row number, which uniquely identifies the row within the grid.</param>
        /// <param name="columns">The collection of columns associated with the row.</param>
        public Row(string id, int rowNumber, ISet<Column> columns) : base(id)
        {
            this.RowNumber = rowNumber;
            this.Columns = columns;
        }

        /// <summary>
        /// Retrieves the cell corresponding to the specified column number within the row. If the cell does not exist, a new cell is created and added to the row's collection of cells. The method ensures that each cell is uniquely identified by its column number and row number, and it initializes the cell's properties based on the associated column's configuration.
        /// </summary>
        /// <param name="colNumber">The column number of the cell to retrieve.</param>
        /// <returns>The cell corresponding to the specified column number.</returns>
        public Cell GetCell(int colNumber)
        {
            ISet<Cell> cells = this.Cells
                .Where(cell => cell.ColNumber.Equals(colNumber))
                .Where(cell => cell.RowNumber.Equals(this.RowNumber))
                .ToHashSet();

            Cell newCell;
            if (Utils.IsEmpty(cells))
            {

                StringBuilder sbCellName = new StringBuilder();

                sbCellName.Append(this.Id).Append("_").Append("cell").Append("_")
                    .Append(colNumber).Append("_").Append(this.RowNumber);

                newCell = new Cell(sbCellName.ToString(), colNumber, this.RowNumber, "");

                Column column = this.Columns
                    .Where(col => col.ColNumber.Equals(colNumber)).First();
                newCell.CellType = column.ColType;
                newCell.IsEditable = column.IsEditable;
                newCell.ColName = column.Name;

                this.Cells.Add(newCell);
            }
            else
            {
                newCell = cells.First();
            }

            return newCell;
        }

        public int CompareTo(Row? otherRow)
        {
            if (Utils.IsNotNull(otherRow))
            {
                return this.RowNumber.CompareTo(otherRow.RowNumber);
            }
            else
            {
                return 0;
            }
        }
    }
}
