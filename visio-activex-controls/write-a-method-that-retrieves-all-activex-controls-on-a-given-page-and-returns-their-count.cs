using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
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
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Retrieve the first page (index 0)
                Page page = diagram.Pages[0];

                // Get the count of ActiveX controls on the page
                int activeXCount = GetActiveXControlCount(page);

                // Output the result
                Console.WriteLine($"ActiveX controls count on page 1: {activeXCount}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    /// <summary>
    /// Counts all ActiveX controls present on the specified page.
    /// </summary>
    /// <param name="page">The page to inspect.</param>
    /// <returns>The number of shapes that contain an ActiveX control.</returns>
    static int GetActiveXControlCount(Page page)
    {
        int count = 0;

        // Iterate through all shapes on the page
        foreach (Shape shape in page.Shapes)
        {
            // Skip logically deleted shapes
            if (shape.Del == BOOL.True)
                continue;

            // If the shape hosts an ActiveX control, increment the counter
            if (shape.ActiveXControl != null)
                count++;
        }

        return count;
    }
}