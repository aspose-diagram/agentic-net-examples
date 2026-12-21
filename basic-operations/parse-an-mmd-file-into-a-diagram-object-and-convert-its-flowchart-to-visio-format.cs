using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Input Mermaid (MMD) file containing the flowchart
        string inputPath = "input.mmd";
        // Output Visio file (VSDX format)
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the MMD file into a Diagram object
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure layout options for a flowchart style
                LayoutOptions layoutOptions = new LayoutOptions();
                layoutOptions.LayoutStyle = LayoutStyle.FlowChart;
                layoutOptions.Direction = LayoutDirection.TopToBottom;
                layoutOptions.EnlargePage = true; // BOOL enum is not valid here; use native bool

                // Apply the layout to each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    page.Layout(layoutOptions);
                }

                // Save the diagram as a Visio VSDX file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram successfully converted and saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
