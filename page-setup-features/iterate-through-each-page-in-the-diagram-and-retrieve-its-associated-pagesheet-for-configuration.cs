using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file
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
                // Iterate through each page in the diagram
                int pageNumber = 0;
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    pageNumber++;

                    // Retrieve the PageSheet for the current page
                    PageSheet pageSheet = page.PageSheet;

                    // Example: output page information and some PageSheet properties
                    Console.WriteLine($"Page {pageNumber}: Name = {page.Name}");

                    // Access page dimensions via PageSheet.PageProps
                    double width = pageSheet.PageProps.PageWidth.Value;
                    double height = pageSheet.PageProps.PageHeight.Value;
                    Console.WriteLine($"  Width = {width}, Height = {height}");

                    // Additional configuration can be performed here using the pageSheet object
                    // For example, you could modify pageSheet properties as needed
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}