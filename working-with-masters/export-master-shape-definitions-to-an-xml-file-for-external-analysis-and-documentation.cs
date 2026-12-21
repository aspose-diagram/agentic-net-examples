using System;
using System.IO;
using Aspose.Diagram;
using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing masters.
        string inputPath = "input.vsdx";
        // Output XML file that will hold master definitions.
        string outputPath = "output.xml";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Create an XML document with a root element.
            XDocument xmlDoc = new XDocument(new XElement("Masters"));

            // Iterate over each master in the diagram.
            foreach (Master master in diagram.Masters)
            {
                // Build an XML element for the current master.
                XElement masterElement = new XElement("Master",
                    new XAttribute("Name", master.Name),
                    new XAttribute("ID", master.ID),
                    new XAttribute("Hidden", master.Hidden == BOOL.True ? "True" : "False"),
                    new XAttribute("UniqueID", master.UniqueID.ToString())
                );

                // Add the master element to the root.
                xmlDoc.Root.Add(masterElement);
            }

            // Save the XML document to the specified output path.
            xmlDoc.Save(outputPath);
            Console.WriteLine($"Master definitions exported to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}