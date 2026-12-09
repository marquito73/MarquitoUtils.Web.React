namespace MarquitoUtils.Web.React.Components
{
    /// <summary>
    /// React main component
    /// </summary>
    public abstract class Component
    {
        #region Components properties

        /// <summary>
        /// The name of the React component, used to identify the component in the DOM
        /// </summary>
        protected string ReactComponentName { get; set; }
        /// <summary>
        /// The component's id, used to identify the component in the DOM
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// The component's name, used to identify the component in the DOM
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// A list of css class of the component
        /// </summary>
        public List<string> CssClass { get; set; } = new List<string>();
        /// <summary>
        /// A dictionary of attributes styles, with attribute's key for Key, attribute'svalue for Value
        /// </summary>
        public Dictionary<string, string> Attributes { get; set; } = new Dictionary<string, string>();

        #endregion Components properties

        /// <summary>
        /// React component base class
        /// </summary>
        /// <param name="id"></param>
        public Component(string id)
        {
            this.Id = id;
            this.Name = id;
            this.ReactComponentName = this.GetType().Name;
        }
    }
}
