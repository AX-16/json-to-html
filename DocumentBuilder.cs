using Newtonsoft.Json.Linq;
using System.Text;

namespace JSONtoHTML
{
    /// <summary>
    /// Transforms a JSON file into a tree of nodes
    /// </summary>
    public class DocumentBuilder
    {
        public string? Doctype { get; private set; }
        public string? Language { get; private set; }
        public HtmlNode HtmlElement { get; private set; }
        public JObject JsonRoot { get; }

        /// <summary>
        /// Stores a JObject file as the root JSON object.
        /// </summary>
        public DocumentBuilder(JObject root)
        {
            this.JsonRoot = root;
            HtmlElement = new HtmlNode("html");
        }

        /// <summary>
        /// Builds the HTML node tree (doctype, language, head, body) from the JSON structure.
        /// </summary>
        public void BuildNodeTree()
        {
            Doctype = JsonRoot["doctype"]?.ToString();
            Language = JsonRoot["language"]?.ToString();

            if (Language != null)
            {
                HtmlElement.AddAttribute("language", Language);
            }
            JToken? headToken = JsonRoot["head"];
            if (headToken != null)
            {
                HtmlNode headNode = BuildNode("head", headToken);
                HtmlElement.AddChildNode(headNode);
            }
            else
            {
                Console.WriteLine("Warning: No head element found in JSON");
            }
            JToken? bodyToken = JsonRoot["body"];
            if (bodyToken != null)
            {
                HtmlNode bodyNode = BuildNode("body", bodyToken);
                HtmlElement.AddChildNode(bodyNode);
            }
            else
            {
                Console.WriteLine("Warning: No body element found in JSON");
            }
        }
        /// <summary>
        /// Checks if token is a primitive type.
        /// </summary>
        private bool IsPrimitive(JToken token)
        {
            return token.Type == JTokenType.String ||
                   token.Type == JTokenType.Integer ||
                   token.Type == JTokenType.Float ||
                   token.Type == JTokenType.Boolean;
        }
        /// 
        /// <summary>Builds the (body) node tree.
        /// </summary>
        private HtmlNode BuildNode(string nodeName, JToken token)
        {
            HtmlNode node = new HtmlNode(nodeName);

            if (IsPrimitive(token))
            {
                node.AddContent(token.ToString());
                return node;
            }

            foreach (JProperty property in token.Children<JProperty>())
            {
                if (property.Name == "attributes")
                {
                    foreach (JProperty attr in property.Value.Children<JProperty>())
                    {
                        if (attr.Value.Type == JTokenType.Object)
                        {
                            // flatten in case of style
                            var parts = new List<string>();

                            foreach (JProperty styleProp in attr.Value.Children<JProperty>())
                            {
                                parts.Add($"{styleProp.Name}: {styleProp.Value}");
                            }

                            string flattened = string.Join("; ", parts);
                            node.AddAttribute(attr.Name, flattened);
                        }
                        else
                        {
                            node.AddAttribute(attr.Name, attr.Value.ToString());
                        }
                    }
                    continue;
                }

                if (IsPrimitive(property.Value))
                {
                    HtmlNode child = new HtmlNode(property.Name);
                    child.AddContent(property.Value.ToString());
                    node.AddChildNode(child);
                }
                else if (property.Value.Type == JTokenType.Object)
                {
                    HtmlNode child = BuildNode(property.Name, property.Value);
                    node.AddChildNode(child);
                }
                else if (property.Value.Type == JTokenType.Array)
                {
                    foreach (JToken element in property.Value)
                    {
                        HtmlNode child = BuildNode(property.Name, element);
                        node.AddChildNode(child);
                    }
                }
            }

            return node;
        }
    }
}
