using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Find the first hidden page.
                Page hiddenPage = null;
                foreach (Page page in diagram.Pages)
                {
                    if (page.PageSheet.PageProps.UIVisibility.Value == UIVisibilityValue.Hidden)
                    {
                        hiddenPage = page;
                        break;
                    }
                }

                if (hiddenPage == null)
                {
                    Console.WriteLine("No hidden page found in the diagram.");
                    return;
                }

                // Determine the target index (end of collection).
                int targetIndex = diagram.Pages.Count - 1;

                // Move the hidden page to the end.
                hiddenPage.MoveTo(targetIndex);

                // Verify that UIVisibility is still Hidden after moving.
                if (hiddenPage.PageSheet.PageProps.UIVisibility.Value != UIVisibilityValue.Hidden)
                {
                    throw new Exception("UIVisibility was altered after moving the page.");
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Hidden page moved to the end and saved to {outputPath}.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}