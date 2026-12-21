using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Name of the page to retrieve
        string pageName = "MyPage";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the page by its name
                Page page = diagram.Pages.GetPage(pageName);

                if (page == null)
                {
                    Console.WriteLine($"Page with name \"{pageName}\" was not found.");
                }
                else
                {
                    // Output basic page information
                    Console.WriteLine($"Page found: Name = {page.NameU}, ID = {page.ID}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}