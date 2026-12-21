using System;
using System.IO;
using System.Text;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        string originalContent = string.Empty;

        // Load the diagram, capture original content, modify print options, and save
        try
        {
            // Load the original diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page (index 0)
                Page page = diagram.Pages[0];

                // Capture the original page content (shape IDs and text)
                originalContent = CapturePageContent(page);

                // Modify print options on the page
                PrintProps printProps = page.PageSheet.PrintProps;
                printProps.ScaleX.Value = 1.2; // horizontal scaling
                printProps.ScaleY.Value = 1.2; // vertical scaling
                printProps.PageLeftMargin.Value = 0.2;
                printProps.PageRightMargin.Value = 0.2;
                printProps.PageTopMargin.Value = 0.2;
                printProps.PageBottomMargin.Value = 0.2;

                // Save the diagram after modifying print options
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during modification and saving: {ex.Message}");
            return;
        }

        // Load the saved diagram and verify that page content is unchanged
        try
        {
            using (Diagram savedDiagram = new Diagram(outputPath))
            {
                Page savedPage = savedDiagram.Pages[0];
                string savedContent = CapturePageContent(savedPage);

                if (originalContent == savedContent)
                {
                    Console.WriteLine("Verification succeeded: Page content unchanged after saving.");
                }
                else
                {
                    Console.Error.WriteLine("Verification failed: Page content differs after saving.");
                    throw new Exception("Page content mismatch.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during verification: {ex.Message}");
        }
    }

    // Helper method to capture a page's shape IDs and plain text into a single string
    private static string CapturePageContent(Page page)
    {
        StringBuilder sb = new StringBuilder();

        foreach (Shape shape in page.Shapes)
        {
            // Retrieve plain text from the shape; if no text, use empty string
            string text = shape.Text?.Value?.ToString() ?? string.Empty;
            sb.AppendLine($"{shape.ID}:{text}");
        }

        return sb.ToString();
    }
}