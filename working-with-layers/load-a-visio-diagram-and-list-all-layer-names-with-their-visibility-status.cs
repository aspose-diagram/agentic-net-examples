using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate over each layer on the page
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        // Determine visibility status using BOOL enum
                        string visibility = layer.Visible.Value == BOOL.True ? "True" : "False";

                        // Output page name, layer name, and visibility
                        Console.WriteLine($"Page: {page.Name}, Layer: {layer.Name.Value}, Visible: {visibility}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}