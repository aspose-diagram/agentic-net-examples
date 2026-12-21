using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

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

        try
        {
            // Read the file into a memory stream
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream memoryStream = new MemoryStream(fileBytes))
            {
                // Load the diagram from the memory stream
                using (Diagram diagram = new Diagram(memoryStream))
                {
                    // Extract the document title property
                    string title = diagram.DocumentProps.Title;

                    // Output the title (or indicate if it's missing)
                    if (string.IsNullOrEmpty(title))
                    {
                        Console.WriteLine("Document Title: (none)");
                    }
                    else
                    {
                        Console.WriteLine($"Document Title: {title}");
                    }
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