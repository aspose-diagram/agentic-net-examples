using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // New network share location for OLE object hyperlinks
        string newNetworkPath = @"\\newshare\folder\file";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Identify OLE objects via ForeignData with non‑empty ObjectData
                        if (shape.ForeignData != null &&
                            shape.ForeignData.ObjectData != null &&
                            shape.ForeignData.ObjectData.Length > 0)
                        {
                            // If the shape has hyperlinks, update each hyperlink's address
                            if (shape.Hyperlinks != null)
                            {
                                foreach (Aspose.Diagram.Hyperlink link in shape.Hyperlinks)
                                {
                                    // Set the hyperlink address to the new network share location
                                    link.Address.Value = newNetworkPath;
                                    // Optionally ensure the link opens in the same window
                                    link.NewWindow.Value = BOOL.False;
                                }
                            }
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}