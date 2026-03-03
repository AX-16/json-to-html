# JSON to HTML converter
This program converts a JSON file into a valid HTML file.
It does so by reading the JSON file, converting it into an internal node tree, and then serializing that node tree into HTML.

## Dependency
- the program is dependent on **Newtonsoft.Json**, so please install it via NuGet.

## Architecture
The program is organized into 3 main classes. 
1. **HtmlNode**

Represents a single HTML element and contains:
- **TagName:** The HTML element tag name (ex: *body*, *head*, *div*, *p*) 
- **Attributes:** a dictionary of HTML attributes (ex: *name="author"*)
- **Content:** optional text contents (ex: *{p} content in p {/p}*)
- **ChildNodes:** a list of nested child nodes (ex: any nested elements, like elements under {div})

All HTML elements in the document are represented using **HtmlNode**. 

2. **DocumentBuilder**

Converts a JSON tree into a tree of **HtmlNode** objects.

- **BuildNodeTree():** starts the process and creates the root {html} node.
- **BuildHead():** creates the {head} node and it's children (non recursive, since the head is usually shallow)
- **BuildNode(string nodeName, JToken token):** a recursive function that traverses the JSON tree and converts it into **HtmlNode** objects, building the {body} structure

The end result is a complete HTML tree that is identical in structure to the JSON tree.

3. **HtmlSerializer**

Handles reading the JSON file, calling *DocumentBuilder* to generate the HtmlNode tree, and serializing it to a formatted HTML file.
- **SerializeToHtml(string htmlLink):** begins the whole operation, from reading the JSON to writing it into HTML.
- **SerializeHead():** serializes the {head} node and it's children.
- **SerializeBody():** serializes the {body} node using **SerializeNode(HtmlNode node, StringBuilder sb, int indentLevel)**, which recursively traverses the tree and handles each node.

The output HTML file will have the same base name as the JSON file, and will be written into the folder specified with HtmlLink.

## Running the Program
In the main function you will find two variables, a *jsonLink* and a *outputLink*. Here you specify the folder in which the JSON file is stored in, and the output folder in which the HTML file should be written in.
```csharp
string jsonLink = "path/to/input.json";
string outputLink = "path/to/output/folder";
```
in order to serialize, you will have to create a **HtmlSerializer** object, and run **SerializedToHtml(outputLink)**.
```csharp
HtmlSerializer serializer = new HtmlSerializer(jsonLink);
serializer.SerializeToHtml(outputLink);
```
The HTML file will be written in the specified folder.
