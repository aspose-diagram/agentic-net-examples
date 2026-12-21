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

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Use the page name directly (Page.Name is a string, not a cell)
                    string pageName = page.Name ?? "Unnamed";

                    // Attempt to read PageWidth safely
                    try
                    {
                        double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                        Console.WriteLine($"Page \"{pageName}\" Width: {pageWidth}");
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error accessing PageWidth for page \"{pageName}\": {ex.Message}");
                    }

                    // Attempt to read PageHeight safely
                    try
                    {
                        double pageHeight = page.PageSheet.PageProps.PageHeight.Value;
                        Console.WriteLine($"Page \"{pageName}\" Height: {pageHeight}");
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error accessing PageHeight for page \"{pageName}\": {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
        }
    }
}