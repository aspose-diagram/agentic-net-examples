using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // New hyperlink address to replace the existing one
            string newAddress = "https://newaddress.com";

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Iterate through all hyperlinks of the current shape
                    for (int i = 0; i < shape.Hyperlinks.Count; i++)
                    {
                        Hyperlink link = shape.Hyperlinks[i];

                        // Preserve the existing description
                        string description = link.Description.Value;

                        // Replace the hyperlink address with the new URL
                        link.Address.Value = newAddress;

                        // Reassign the description to ensure it remains unchanged
                        link.Description.Value = description;
                    }
                }
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}