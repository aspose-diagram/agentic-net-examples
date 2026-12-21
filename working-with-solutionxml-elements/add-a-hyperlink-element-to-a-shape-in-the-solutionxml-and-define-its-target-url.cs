using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";
        // Output Visio file path.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page of the diagram.
                Page page = diagram.Pages[0];

                // Add a rectangle shape to the page.
                long shapeId = page.AddShape(2.0, 2.0, "Rectangle", false);

                // Retrieve the newly added shape.
                Shape shape = page.Shapes.GetShape(shapeId);

                // Create a new hyperlink instance.
                Hyperlink link = new Hyperlink();
                link.Name = "MyLink";
                link.Address.Value = "https://example.com";
                // Open the link in the same window.
                link.NewWindow.Value = BOOL.False;

                // Add the hyperlink to the shape's collection.
                shape.Hyperlinks.Add(link);

                // Create a SolutionXML element to store hyperlink information.
                SolutionXML solXml = new SolutionXML();
                solXml.Name = "HyperlinkInfo";
                solXml.XmlValue = $"<HyperlinkInfo><ShapeId>{shapeId}</ShapeId><Url>{link.Address.Value}</Url></HyperlinkInfo>";

                // Add the SolutionXML element to the diagram.
                diagram.SolutionXMLs.Add(solXml);

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}