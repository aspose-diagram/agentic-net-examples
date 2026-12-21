using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Process each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve the page width in inches
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;

                    // Configure layout options based on the page width
                    LayoutOptions layoutOptions = new LayoutOptions();

                    if (pageWidth > 11.0)
                    {
                        // For pages wider than 11 inches, use CompactTree layout without enlarging the page
                        layoutOptions.LayoutStyle = LayoutStyle.CompactTree;
                        layoutOptions.Direction = LayoutDirection.DownThenRight;
                        layoutOptions.EnlargePage = false; // EnlargePage is a bool property
                    }
                    else
                    {
                        // For pages 11 inches or narrower, use FlowChart layout and allow page enlargement
                        layoutOptions.LayoutStyle = LayoutStyle.FlowChart;
                        layoutOptions.Direction = LayoutDirection.TopToBottom;
                        layoutOptions.EnlargePage = true;
                    }

                    // Apply the selected layout to the current page
                    page.Layout(layoutOptions);
                }

                // Save the modified diagram back to a VSDX file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}