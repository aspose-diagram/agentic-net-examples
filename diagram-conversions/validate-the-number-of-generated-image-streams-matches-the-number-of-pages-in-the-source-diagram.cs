using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the total number of pages in the source diagram
                int pageCount = diagram.Pages.Count;

                // List to hold image streams generated for each page
                List<MemoryStream> imageStreams = new List<MemoryStream>();

                // Generate an image stream for each page
                for (int i = 0; i < pageCount; i++)
                {
                    // Configure image save options for a single page
                    ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Png);
                    options.PageIndex = i;   // zero‑based page index
                    options.PageCount = 1;   // export only the current page

                    // Create a memory stream to hold the image data
                    MemoryStream ms = new MemoryStream();

                    // Save the specified page to the memory stream
                    diagram.Save(ms, options);

                    // Reset stream position for potential further use
                    ms.Position = 0;

                    // Store the stream in the collection
                    imageStreams.Add(ms);
                }

                // Validate that the number of generated streams matches the page count
                if (imageStreams.Count == pageCount)
                {
                    Console.WriteLine($"Validation succeeded: {imageStreams.Count} image streams generated for {pageCount} pages.");
                }
                else
                {
                    throw new Exception($"Validation failed: generated {imageStreams.Count} streams but diagram has {pageCount} pages.");
                }

                // Optional: clean up streams (handled by the runtime when the program exits)
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}