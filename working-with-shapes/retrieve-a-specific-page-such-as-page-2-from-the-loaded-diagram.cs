using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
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
                // Retrieve the page named "Page-2"
                Page page = diagram.Pages.GetPage("Page-2");

                // Check if the page was found
                if (page == null)
                {
                    Console.WriteLine("Page named \"Page-2\" was not found in the diagram.");
                }
                else
                {
                    // Output basic page information
                    Console.WriteLine($"Page found: Name = {page.Name}, ID = {page.ID}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}