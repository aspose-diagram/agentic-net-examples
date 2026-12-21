using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Numeric ID of the page to retrieve
        int pageId = 1;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the page by its numeric ID
                Page page = diagram.Pages.GetPage(pageId);

                // Store the reference for later modifications (example: change the page name)
                page.Name = "ModifiedPageName";

                // Output some information about the retrieved page
                Console.WriteLine($"Retrieved page ID: {page.ID}, Name: {page.Name}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}