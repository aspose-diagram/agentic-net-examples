using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output folders and the target user-defined cell.
        string inputFolder = "input";
        string outputFolder = "output";
        string cellName = "MyCell";
        string cellValue = "123";

        // Verify the input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder.
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string filePath in visioFiles)
        {
            try
            {
                // Load the Visio diagram.
                Diagram diagram = new Diagram(filePath);

                // Iterate through all pages and shapes.
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        // Update the specified user-defined cell if it exists.
                        foreach (User user in shape.Users)
                        {
                            if (user.Name == cellName || user.NameU == cellName)
                            {
                                user.Value.Val = cellValue;
                            }
                        }
                    }
                }

                // Build the output file path.
                string outputPath = Path.Combine(outputFolder, Path.GetFileName(filePath));

                // Save the updated diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                // Log any errors that occur while processing a file.
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}