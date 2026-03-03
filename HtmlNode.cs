
namespace JSONtoHTML
{
    /// <summary>
    /// Represents each HTML element as a node with a tag name, attributes, 
    /// optional content, and child nodes.
    /// </summary>
    public class HtmlNode
    {
        public string TagName { get; }
        public Dictionary<string, string> Attributes { get; }
        public string? Content { get; private set; }
        public List<HtmlNode> ChildNodes { get; }

        /// <summary>
        /// Defines a node with the tag name.
        /// </summary>
        public HtmlNode(string tagName)
        {
            this.TagName = tagName;
            ChildNodes = new List<HtmlNode>();
            Attributes = new Dictionary<string, string>();
        }
        /// <summary>
        /// Adds an attribute to the node.
        /// </summary>
        public void AddAttribute(string attributeName, string attributeText)
        {
            if (attributeName != null && attributeText != null)
            {
                Attributes[attributeName] = attributeText;
            }
            else
            {
                if (attributeName == null && attributeText == null)
                {
                    Console.WriteLine("Warning: Attribute name and property are both null");
                }
                else if (attributeText == null)
                {
                    Console.WriteLine($"Warning: Attribute property is null (Attribute name: {attributeName})");
                }
                else
                {
                    Console.WriteLine($"Warning: Attribute name is null (Property: {attributeText})");
                }
            }
        }
        /// <summary>
        /// Adds content to node.
        /// </summary>
        public void AddContent(string content)
        {
            this.Content = content;
        }
        /// <summary>
        /// Appends a child node.
        /// </summary>
        public void AddChildNode(HtmlNode node)
        {
            ChildNodes.Add(node);
        }
    }
}
