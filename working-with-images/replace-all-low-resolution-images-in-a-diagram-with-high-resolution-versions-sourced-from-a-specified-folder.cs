using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output Visio diagram path
        string outputPath = "output.vsdx";
        // Folder containing high‑resolution replacement images
        string imageFolder = "highres_images";

        // Validate input diagram file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Validate image folder
        if (!Directory.Exists(imageFolder))
        {
            Console.Error.WriteLine($"Image folder does not exist: {imageFolder}");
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
                        if (shape.Type == TypeValue.Foreign)
                        {
                            // Attempt to locate a high‑resolution image with the same name
                            string baseName = shape.NameU;
                            string[] extensions = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tiff" };
                            string replacementPath = null;

                            foreach (string ext in extensions)
                            {
                                string candidate = Path.Combine(imageFolder, baseName + ext);
                                if (File.Exists(candidate))
                                {
                                    replacementPath = candidate;
                                    break;
                                }
                            }

                            // If a matching high‑resolution image is found, replace the shape's data
                            if (replacementPath != null)
                            {
                                byte[] imageData = File.ReadAllBytes(replacementPath);
                                shape.ForeignData.Value = imageData;

                                // Ensure the image stays behind other content
                                shape.SendToBack();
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