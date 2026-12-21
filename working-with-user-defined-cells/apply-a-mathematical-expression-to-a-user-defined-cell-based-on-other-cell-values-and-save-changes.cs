using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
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
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Find user-defined cells "Length" and "Width"
                        User? lengthUser = null;
                        User? widthUser = null;

                        foreach (User user in shape.Users)
                        {
                            if (user.NameU.Equals("Length", StringComparison.OrdinalIgnoreCase))
                                lengthUser = user;
                            else if (user.NameU.Equals("Width", StringComparison.OrdinalIgnoreCase))
                                widthUser = user;
                        }

                        // Proceed only if both cells are present
                        if (lengthUser != null && widthUser != null)
                        {
                            // Parse numeric values safely
                            if (double.TryParse(lengthUser.Value.Val, out double length) &&
                                double.TryParse(widthUser.Value.Val, out double width))
                            {
                                double area = length * width;

                                // Look for existing "Area" cell
                                User? areaUser = null;
                                foreach (User user in shape.Users)
                                {
                                    if (user.NameU.Equals("Area", StringComparison.OrdinalIgnoreCase))
                                    {
                                        areaUser = user;
                                        break;
                                    }
                                }

                                // If "Area" cell exists, update it; otherwise create a new one
                                if (areaUser != null)
                                {
                                    areaUser.Value.Val = area.ToString();
                                }
                                else
                                {
                                    User newUser = new User();
                                    newUser.Name = "Area";
                                    newUser.NameU = "Area";
                                    newUser.Value.Val = area.ToString();
                                    // Optional: set a prompt/description
                                    newUser.Prompt.Value = "Calculated area (Length * Width)";
                                    shape.Users.Add(newUser);
                                }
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