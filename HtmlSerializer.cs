using Newtonsoft.Json.Linq;
using System.Text;

namespace JSONtoHTML
{
    /// <summary>
    /// Reads the JSON file, transforms it, and stores the 
    /// results into the output file.
    /// </summary>
    public class HtmlSerializer
    {
        string JsonLink { get; }
        DocumentBuilder? DocBuilder { get; set; }

        /// <summary>
        /// Loads and parses the JSON file that will be converted to HTML.
        /// </summary>
        public HtmlSerializer(string jsonLink)
        {
            this.JsonLink = jsonLink;
            try
            {
                string jsonText = File.ReadAllText(jsonLink);
                JObject jsonRoot = JObject.Parse(jsonText);
                DocBuilder = new DocumentBuilder(jsonRoot);
                Console.WriteLine("Json succesfully parsed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        /// <summary>
        /// Converts a JSON document into a HTML document.
        /// </summary>
        public void SerializeToHtml(string htmlLink)
        {
            if (DocBuilder == null)
            {
                Console.WriteLine("Warning: DocBuilder is null. Unable to serialize");
                return;
            }
            DocBuilder.BuildNodeTree();
            StringBuilder sb = new StringBuilder();
            if (DocBuilder.Doctype != null)
            {
                sb.Append($"<!DOCTYPE {DocBuilder.Doctype}>\n");
            }
            if (DocBuilder.Language != null)
            {
                sb.Append($"<html lang=\"{DocBuilder.Language}\">\n");
            }
            else
            {
                sb.Append($"<html>\n");
            }

            sb.Append(SerializeHead());
            sb.Append(SerializeBody());
            sb.Append("</html>");

            string baseName = Path.GetFileNameWithoutExtension(JsonLink);
            string defaultOutput = baseName + ".html";
            string outputFile = htmlLink + "\\" + defaultOutput;

            // File writing
            Console.WriteLine("HTML written to: " + outputFile);
            File.WriteAllText(outputFile, sb.ToString());
        }

        /// <summary>
        /// Finds child with specified tag.
        /// </summary>
        private HtmlNode? FindChild(HtmlNode parent, string tag)
        {
            foreach (HtmlNode child in parent.ChildNodes)
            {
                if (child.TagName == tag)
                    return child;
            }

            Console.WriteLine($"Warning: Unable to find child of \"{tag}\"");
            return null;
        }
        /// <summary>
        /// Serializes the (head) tree.
        /// </summary>
        private string SerializeHead()
        {
            if (DocBuilder == null)
            {
                Console.WriteLine("Warning: DocBuilder is null");
                return "";
            }
            StringBuilder sb = new StringBuilder();
            HtmlNode? headNode = FindChild(DocBuilder.HtmlElement, "head");
            if (headNode == null)
            {
                Console.WriteLine("Warning: HeadNode is null");
                return "";
            }
            sb.Append("\t<head>\n");
            foreach (HtmlNode child in headNode.ChildNodes)
            {
                if (child.TagName == "meta")
                {
                    if (child.Attributes.ContainsKey("charset"))
                    {
                        sb.Append($"\t\t<meta charset=\"{child.Attributes["charset"]}\">\n");
                    }
                    else if (child.Attributes.ContainsKey("name") && child.Attributes.ContainsKey("content"))
                    {
                        sb.Append($"\t\t<meta name=\"{child.Attributes["name"]}\" content=\"{child.Attributes["content"]}\">\n");
                    }
                }
                else if (child.TagName == "link")
                {
                    sb.Append("\t\t<link ");

                    if (child.Attributes.ContainsKey("href"))
                    {
                        sb.Append($"href=\"{child.Attributes["href"]}\" ");
                    }

                    foreach (var attribute in child.Attributes)
                    {
                        if (attribute.Key == "href")
                            continue;
                        sb.Append($"{attribute.Key}=\"{attribute.Value}\" ");
                    }

                    if (sb[sb.Length - 1] == ' ')
                        sb.Length--;

                    sb.Append(">\n");
                }
                else if (child.TagName == "title")
                {
                    sb.Append($"\t\t<title>{child.Content}</title>\n");
                }
                else if (child.TagName == "style")
                {
                    sb.Append("\t\t<style>\n");
                    sb.Append($"\t\t\t{child.Content}\n");
                    sb.Append("\t\t</style>\n");
                }
            }
            sb.Append("\t</head>\n");
            return sb.ToString();
        }
        /// <summary>
        /// Builds the (body) tree.
        /// </summary>
        private string SerializeBody()
        {
            if (DocBuilder == null)
            {
                Console.WriteLine("Warning: DocBuilder is null");
                return "";
            }
            HtmlNode? bodyNode = FindChild(DocBuilder.HtmlElement, "body");

            if (bodyNode == null)
            {
                Console.WriteLine("Warning: BodyNode is null");
                return "";
            }
            StringBuilder sb = new StringBuilder();
            SerializeNode(bodyNode, sb, 1);
            return sb.ToString();
        }

        private void SerializeNode(HtmlNode node, StringBuilder sb, int indentLevel)
        {
            string indent = new string('\t', indentLevel);

            sb.Append(indent);
            sb.Append('<');
            sb.Append(node.TagName);

            foreach (var attribute in node.Attributes)
            {
                sb.Append($" {attribute.Key}=\"{attribute.Value}\"");
            }

            if (node.ChildNodes.Count == 0 && (node.Content == null || node.Content == ""))
            {
                sb.Append(" />\n");
                return;
            }

            sb.Append(">");

            if (node.ChildNodes.Count == 0 && !(node.Content == null || node.Content == ""))
            {
                sb.Append(node.Content);
                sb.Append("</");
                sb.Append(node.TagName);
                sb.Append(">\n");
                return;
            }

            sb.Append("\n");

            foreach (HtmlNode child in node.ChildNodes)
            {
                SerializeNode(child, sb, indentLevel + 1);
            }

            sb.Append(indent);
            sb.Append("</");
            sb.Append(node.TagName);
            sb.Append(">\n");
            return;
        }
    }
}
