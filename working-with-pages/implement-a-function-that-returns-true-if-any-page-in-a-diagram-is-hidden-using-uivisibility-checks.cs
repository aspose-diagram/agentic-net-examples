using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";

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
                // Determine if any page is hidden.
                bool hasHidden = AnyPageHidden(diagram);

                // Output the result.
                Console.WriteLine($"Any hidden page: {hasHidden}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Returns true if any page in the diagram has UIVisibility set to Hidden.
    /// </summary>
    /// <param name="diagram">The loaded Diagram instance.</param>
    /// <returns>True if at least one page is hidden; otherwise, false.</returns>
    static bool AnyPageHidden(Diagram diagram)
    {
        try
        {
            // Iterate through all pages in the diagram.
            foreach (Page page in diagram.Pages)
            {
                // Check the UIVisibility property; Hidden indicates the page is hidden.
                if (page.PageSheet.PageProps.UIVisibility.Value == UIVisibilityValue.Hidden)
                    return true;
            }

            // No hidden pages were found.
            return false;
        }
        catch (Exception ex)
        {
            // Report any errors encountered while checking pages.
            Console.Error.WriteLine($"Error checking hidden pages: {ex.Message}");
            return false;
        }
    }
}
