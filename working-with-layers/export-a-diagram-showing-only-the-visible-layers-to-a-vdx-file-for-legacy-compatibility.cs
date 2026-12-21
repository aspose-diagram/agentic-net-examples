using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram (VSDX) and output legacy VDX file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vdx";

        // Verify that the input file exists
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
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each layer on the page
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        // Ensure that only layers marked as visible remain visible.
                        // Hidden layers stay hidden (no change needed), but we explicitly set the flag for clarity.
                        if (layer.Visible.Value == BOOL.False)
                        {
                            layer.Visible.Value = BOOL.False;
                        }
                        else
                        {
                            layer.Visible.Value = BOOL.True;
                        }
                    }
                }

                // Save the diagram to VDX format (legacy Visio format)
                diagram.Save(outputPath, SaveFileFormat.Vdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}