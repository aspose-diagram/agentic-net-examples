using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // New PNG image path (will be loaded into memory)
        string imagePath = "newImage.png";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the new image into a byte array (memory)
            byte[] newImageBytes = File.ReadAllBytes(imagePath);

            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool replaced = false;

                // Iterate through pages and shapes to find the first foreign (image) shape
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify image shapes by Type == Foreign
                        if (shape.Type == TypeValue.Foreign)
                        {
                            // Replace the image data with the new PNG bytes
                            shape.ForeignData.Value = newImageBytes;

                            // Ensure the image stays behind other content
                            shape.SendToBack();

                            replaced = true;
                            break;
                        }
                    }

                    if (replaced)
                        break;
                }

                if (!replaced)
                {
                    Console.Error.WriteLine("No placeholder image shape (Foreign type) was found in the diagram.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}