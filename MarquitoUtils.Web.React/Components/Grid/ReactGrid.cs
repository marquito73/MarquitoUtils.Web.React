using MarquitoUtils.Main.Common.Enums;
using MarquitoUtils.Main.Common.Tools;
using MarquitoUtils.Web.React.Tools;
using System.Text.Json.Serialization;

namespace MarquitoUtils.Web.React.Components.Grid
{
    /// <summary>
    /// A react data grid
    /// </summary>
    /// <typeparam name="Entity">The entity type for load this grid</typeparam>
    public abstract class ReactGrid<Entity> : Component where Entity : class
    {
        /// <summary>
        /// Rows to load each time scroll end
        /// </summary>
        public int RowsToLoadEachTime { get; protected set; } = 20;
        /// <summary>
        /// Use infinite scroll ?
        /// </summary>
        public bool UseInfiniteScroll { get; protected set; } = false;
        /// <summary>
        /// Root url
        /// </summary>
        public string RootUrl { get; private set; }
        /// <summary>
        /// Total of rows
        /// </summary>
        public int TotalOfRows => this.LoadedRows.Count;
        /// <summary>
        /// Entities
        /// </summary>
        [JsonRequired]
        protected ISet<Entity> Entities { get; } = new HashSet<Entity>();
        /// <summary>
        /// Grid columns
        /// </summary>
        [JsonRequired]
        protected ISet<Column> Columns { get; } = new HashSet<Column>();
        /// <summary>
        /// Grid rows
        /// </summary>
        [JsonRequired]
        protected ISet<Row> Rows { get; } = new HashSet<Row>();
        /// <summary>
        /// Grid loaded rows
        /// </summary>
        [JsonRequired]
        protected ISet<Row> LoadedRows { get; } = new HashSet<Row>();
        /// <summary>
        /// Last loaded rows ids
        /// </summary>
        [JsonRequired]
        protected ISet<int> LastLoadedRows { get; } = new HashSet<int>();
        /// <summary>
        /// Columns in display order for JSON serialization.
        /// </summary>
        [JsonPropertyName("Columns")]
        public IEnumerable<Column> SerializedColumns => this.Columns.OrderBy(column => column.ColNumber);
        /// <summary>
        /// Loaded rows in display order for JSON serialization.
        /// </summary>
        [JsonPropertyName("Rows")]
        public IEnumerable<Row> SerializedRows => this.Rows.OrderBy(row => row.RowNumber);
        /// <summary>
        /// Actions displayed on each row, in display order.
        /// </summary>
        public List<GridRowAction> RowActions { get; } = new List<GridRowAction>();
        /// <summary>
        /// Loaded label for the grid, used for display purposes.
        /// </summary>
        [JsonPropertyName("LoadedLabel")]
        public required string LoadedLabel { get; set; }

        /// <summary>
        /// React grid
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="rootUrl">Root url</param>
        public ReactGrid(string id, string rootUrl) : base(id)
        {
            this.ReactComponentName = "Grid";
            this.RootUrl = rootUrl;

            this.RootUrl = WebUtils.GetCorrectFecthRootUrl(rootUrl);

            this.Rows.Clear();
        }

        /// <summary>
        /// Add an entity
        /// </summary>
        /// <param name="newEntity">A new entity</param>
        public void AddEntity(Entity newEntity)
        {
            this.Entities.Add(newEntity);
        }

        /// <summary>
        /// Add entities
        /// </summary>
        /// <param name="newEntities">New entities</param>
        public void AddEntities(IEnumerable<Entity> newEntities)
        {
            foreach (Entity newEntity in newEntities)
            {
                this.AddEntity(newEntity);
            }
        }

        /// <summary>
        /// Load row
        /// </summary>
        /// <param name="entityToLoad">Entity to load</param>
        /// <returns>The row loaded</returns>
        protected abstract Row LoadRow(Entity entityToLoad);

        /// <summary>
        /// Init data loading
        /// </summary>
        public void InitLoading()
        {
            foreach (Entity entity in this.Entities)
            {
                Row rowAdded = this.LoadRow(entity);
            }
            if (this.UseInfiniteScroll)
            {
                this.GetNextRows();
            }
        }

        /// <summary>
        /// Load and return next rows
        /// </summary>
        /// <returns>Next rows</returns>
        public ISet<Row> GetNextRows()
        {
            ISet<Row> rows = this.LoadedRows.Where(row => !this.LastLoadedRows.Contains(row.RowNumber))
                .Take(this.RowsToLoadEachTime)
                .ToHashSet();

            foreach (Row row in rows)
            {
                this.LastLoadedRows.Add(row.RowNumber);
                this.Rows.Add(row);
            }

            return rows;
        }

        /// <summary>
        /// Get (and create if not exist) column
        /// </summary>
        /// <param name="colNumber">Column number</param>
        /// <returns>The column found / created</returns>
        protected Column GetColumn(int colNumber)
        {
            ISet<Column> columns = this.Columns
                .Where(col => col.ColNumber.Equals(colNumber))
                .ToHashSet();

            Column newColumn;
            if (Utils.IsEmpty(columns))
            {
                newColumn = new Column(this.Id + "_col_" + colNumber, "",
                    colNumber, ColumnType.Text);

                this.Columns.Add(newColumn);
            }
            else
            {
                newColumn = columns.First();
            }

            return newColumn;
        }

        /// <summary>
        /// Get new row
        /// </summary>
        /// <returns>New row</returns>
        protected Row GetNewRow()
        {
            return this.GetRow(this.LoadedRows.Count);
        }

        /// <summary>
        /// Get (and create if not exist) row
        /// </summary>
        /// <param name="rowNumber">Row number</param>
        /// <returns>The row found / created</returns>
        protected Row GetRow(int rowNumber)
        {
            ISet<Row> rows = this.LoadedRows
                .Where(row => row.RowNumber.Equals(rowNumber))
                .ToHashSet();

            Row newRow;
            if (Utils.IsEmpty(rows))
            {
                newRow = new Row(this.Id + "_row_" + rowNumber, rowNumber, this.Columns);

                this.LoadedRows.Add(newRow);

                if (!this.UseInfiniteScroll)
                {
                    this.Rows.Add(newRow);
                }
            }
            else
            {
                newRow = rows.First();
            }

            return newRow;
        }
    }
}
