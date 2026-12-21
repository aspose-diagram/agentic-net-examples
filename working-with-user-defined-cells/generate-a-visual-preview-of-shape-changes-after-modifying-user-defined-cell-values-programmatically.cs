using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output modified Visio file path
        string outputDiagramPath = "output_modified.vsdx";
        // Output preview image path
        string outputPath = "output.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    if (shape == null) continue;

                    bool found = false;

                    // Search for an existing user-defined cell named "MyCustomCell"
                    for (int i = 0; i < shape.Users.Count; i++)
                    {
                        User user = shape.Users[i];
                        if (user != null && user.Name == "MyCustomCell")
                        {
                            // Modify the cell value
                            user.Value.Val = "ModifiedValue";
                            found = true;
                            break;
                        }
                    }

                    // If the cell does not exist, add a new one
                    if (!found)
                    {
                        User newUser = new User();
                        newUser.Name = "MyCustomCell";
                        newUser.Value.Val = "NewValue";
                        shape.Users.Add(newUser);
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputDiagramPath, SaveFileFormat.Vsdx);

            // Generate a visual preview (PNG image) of the modified diagram
            ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
            diagram.Save(outputPath, imgOptions);

            Console.WriteLine("Diagram modified and preview image generated successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}