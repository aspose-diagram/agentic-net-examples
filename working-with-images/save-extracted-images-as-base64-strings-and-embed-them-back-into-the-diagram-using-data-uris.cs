using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file with embedded data URIs
        string outputPath = "output.vsdx";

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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify image shapes (foreign objects)
                        if (shape.Type == TypeValue.Foreign && shape.ForeignData != null && shape.ForeignData.Value != null)
                        {
                            // Extract the raw image bytes
                            byte[] imageBytes = shape.ForeignData.Value;

                            // Convert image bytes to a Base64 string
                            string base64String = Convert.ToBase64String(imageBytes);

                            // Build a data URI (assuming PNG format)
                            string dataUri = $"data:image/png;base64,{base64String}";

                            // Embed the data URI back into the shape as a comment
                            // (Using the Misc.Comment cell to store the URI)
                            if (shape.Misc != null && shape.Misc.Comment != null)
                            {
                                shape.Misc.Comment.Value = dataUri;
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}