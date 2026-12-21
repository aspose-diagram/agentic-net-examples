using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify connector shapes (1‑D shapes)
                        if (shape.OneD)
                        {
                            bool hasConnection = false;

                            // Check the page's Connects collection for any connection involving this shape
                            foreach (Connect conn in page.Connects)
                            {
                                if (conn.FromSheet == shape.ID || conn.ToSheet == shape.ID)
                                {
                                    hasConnection = true;
                                    break;
                                }
                            }

                            // Flag connectors without any connections
                            if (!hasConnection)
                            {
                                Console.WriteLine($"Invalid connector shape ID {shape.ID} on page \"{page.NameU}\" has no connections.");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}