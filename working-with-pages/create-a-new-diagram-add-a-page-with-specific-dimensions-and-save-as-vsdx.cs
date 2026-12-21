using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the generated Visio diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram (contains a default page)
            using (Diagram diagram = new Diagram())
            {
                // Access the first (default) page
                Page page = diagram.Pages[0];

                // Set a custom name for the page (optional)
                page.Name = "CustomPage";

                // Define custom page dimensions (in inches)
                double pageWidthInches = 11.0;
                double pageHeightInches = 8.5;

                // Apply the dimensions to the page's PageSheet
                page.PageSheet.PageProps.PageWidth.Value = pageWidthInches;
                page.PageSheet.PageProps.PageHeight.Value = pageHeightInches;

                // Save the diagram as VSDX
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}