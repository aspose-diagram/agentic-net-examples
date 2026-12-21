using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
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
                // Add a new page to ensure the diagram size increases.
                Page newPage = new Page();
                newPage.Name = "AddedPage";
                // Page IDs must be unique; set to max existing ID + 1.
                int maxId = 0;
                foreach (Page p in diagram.Pages)
                {
                    if (p.ID > maxId)
                        maxId = p.ID;
                }
                newPage.ID = maxId + 1;
                diagram.Pages.Add(newPage);

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            // Compare file sizes to confirm the added content increased the size.
            long originalSize = new FileInfo(inputPath).Length;
            long newSize = new FileInfo(outputPath).Length;

            if (newSize > originalSize)
            {
                Console.WriteLine($"Success: Output file size ({newSize} bytes) is larger than input file size ({originalSize} bytes).");
            }
            else
            {
                Console.WriteLine($"Warning: Output file size ({newSize} bytes) is not larger than input file size ({originalSize} bytes).");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}