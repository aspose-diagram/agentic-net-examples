using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (will be loaded into a memory stream)
        string inputPath = "input.vsdx";
        // Output Visio file (result of the modified diagram)
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the file bytes into a memory stream
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream inputStream = new MemoryStream(fileBytes))
            {
                // Load the diagram from the memory stream
                using (Diagram diagram = new Diagram(inputStream))
                {
                    // Iterate over all pages in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate over all shapes on the current page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Ensure the shape has a Hyperlinks collection before iterating
                            if (shape.Hyperlinks != null)
                            {
                                // Iterate over each hyperlink attached to the shape
                                foreach (Hyperlink link in shape.Hyperlinks)
                                {
                                    // Modify the hyperlink target address
                                    link.Address.Value = "https://example.com/updated";

                                    // Optionally modify description and sub-address
                                    link.Description.Value = "Updated hyperlink";
                                    link.SubAddress.Value = "";

                                    // Set the hyperlink to open in the same window
                                    link.NewWindow.Value = BOOL.False;
                                }
                            }
                        }
                    }

                    // Save the modified diagram back to a new memory stream
                    using (MemoryStream outputStream = new MemoryStream())
                    {
                        diagram.Save(outputStream, SaveFileFormat.Vsdx);

                        // Write the updated diagram bytes to the output file
                        File.WriteAllBytes(outputPath, outputStream.ToArray());
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}