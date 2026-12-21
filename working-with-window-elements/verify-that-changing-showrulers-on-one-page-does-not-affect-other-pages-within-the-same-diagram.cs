using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

        // Variables to hold original ShowRulers values for verification later
        BOOL originalWindow0ShowRulers = BOOL.False;
        BOOL originalWindow1ShowRulers = BOOL.False;

        // Load the diagram, modify ShowRulers on the first page's window, and save
        try
        {
            // Load diagram inside a using block (mandatory disposal pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there are at least two pages; add a blank page if needed
                if (diagram.Pages.Count < 2)
                {
                    diagram.Pages.Add(new Page());
                }

                // Ensure there are corresponding windows for each page
                // If windows are missing, create them (one per page)
                while (diagram.Windows.Count < diagram.Pages.Count)
                {
                    Window win = new Window();
                    // No explicit PageID assignment; windows are added in order
                    diagram.Windows.Add(win);
                }

                // Retrieve the windows for the first two pages
                Window window0 = diagram.Windows[0];
                Window window1 = diagram.Windows[1];

                // Store original ShowRulers values
                originalWindow0ShowRulers = window0.ShowRulers;
                originalWindow1ShowRulers = window1.ShowRulers;

                // Toggle ShowRulers on the first window (page 0)
                window0.ShowRulers = (originalWindow0ShowRulers == BOOL.True) ? BOOL.False : BOOL.True;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during modification and saving: {ex.Message}");
            return;
        }

        // Reload the saved diagram and verify the ShowRulers settings
        try
        {
            using (Diagram reloadedDiagram = new Diagram(outputPath))
            {
                // Retrieve the windows for the first two pages again
                Window reloadedWindow0 = reloadedDiagram.Windows[0];
                Window reloadedWindow1 = reloadedDiagram.Windows[1];

                // Expected values: window0 should be opposite of original, window1 unchanged
                BOOL expectedWindow0 = (originalWindow0ShowRulers == BOOL.True) ? BOOL.False : BOOL.True;
                BOOL expectedWindow1 = originalWindow1ShowRulers;

                // Verify that the first window's ShowRulers was toggled
                if (reloadedWindow0.ShowRulers != expectedWindow0)
                {
                    throw new Exception("ShowRulers on the first page's window was not changed as expected.");
                }

                // Verify that the second window's ShowRulers remained unchanged
                if (reloadedWindow1.ShowRulers != expectedWindow1)
                {
                    throw new Exception("ShowRulers on the second page's window was unexpectedly altered.");
                }

                Console.WriteLine("Verification succeeded: ShowRulers change on one page does not affect other pages.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Verification error: {ex.Message}");
        }
    }
}
