namespace MarquitoUtils.Web.React.Tools.Attributes
{
    /// <summary>Associates a model property with a WebDataEngine form parameter.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class FormParameterAttribute : Attribute
    {
        public FormParameterAttribute(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            this.Name = name;
        }

        public string Name { get; }
    }
}
