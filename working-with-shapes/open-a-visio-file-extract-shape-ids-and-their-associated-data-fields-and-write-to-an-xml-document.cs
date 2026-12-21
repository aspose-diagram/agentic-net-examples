using System;
using System.IO;
using Aspose.Diagram;
using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output XML file path
        string outputPath = "output.xml";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create the root XML element
                XElement root = new XElement("Diagram");

                int pageIndex = 0;
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Create an XML element for the page with its index
                    XElement pageElement = new XElement("Page",
                        new XAttribute("Index", pageIndex));

                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Create an XML element for the shape with its ID
                        XElement shapeElement = new XElement("Shape",
                            new XAttribute("Id", shape.ID));

                        // Iterate through each custom property (Prop) of the shape
                        foreach (Prop prop in shape.Props)
                        {
                            // Create an XML element for the property with name and value
                            XElement propElement = new XElement("Prop",
                                new XAttribute("Name", prop.Name),
                                new XAttribute("Value", prop.Value.Val));

                            shapeElement.Add(propElement);
                        }

                        pageElement.Add(shapeElement);
                    }

                    root.Add(pageElement);
                    pageIndex++;
                }

                // Save the XML document to the output file
                XDocument doc = new XDocument(root);
                doc.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}