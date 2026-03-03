
namespace JSONtoHTML
{
    class Program
    {
        static void Main(string[] args)
        {
            // Example links to the json file:
            // "G:\\Project\\JTH\\examples\\example1.json";
            // "G:\\Project\\JTH\\examples\\example2.json";
            // "G:\\Project\\JTH\\examples\\example3.json";

            string jsonLink = "G:\\Project\\JTH\\examples\\example4.json";

            string outputLink = "G:\\Project\\JTH\\generated";

            HtmlSerializer serial = new HtmlSerializer(jsonLink);
            serial.SerializeToHtml(outputLink);
        }
    }
}
