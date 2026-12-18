using MarquitoUtils.Web.React.Enums.Components;

namespace MarquitoUtils.Web.React.Components.Grid
{
    /// <summary>
    /// Describes an action displayed on every grid row. The client binds the action's id to its handler.
    /// </summary>
    public class GridRowAction : Component
    {
        /// <summary>
        /// The action caption.
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// An optional icon class.
        /// </summary>
        public string? IconClass { get; set; }

        /// <summary>
        /// Whether the action is disabled.
        /// </summary>
        public bool Disabled { get; set; }

        public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

        public string BackgroundColor { get; set; } = string.Empty;

        /// <summary>
        /// Creates a row action with the specified identifier and caption.
        /// </summary>
        public GridRowAction(string id, string caption) : base(id)
        {
            this.Caption = caption;
        }
    }
}
