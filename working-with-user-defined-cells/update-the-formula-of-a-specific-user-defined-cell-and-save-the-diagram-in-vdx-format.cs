using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output diagram path in VDX format
        string outputPath = "output.vdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Name of the user-defined cell to update
        string targetCellName = "MyUserCell";
        // New formula/value for the user-defined cell
        string newFormula = "\"Updated Value\"";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool cellUpdated = false;

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Iterate through user-defined cells of the shape
                        foreach (User user in shape.Users)
                        {
                            // Check for matching cell name (Name or NameU)
                            if (user.Name == targetCellName || user.NameU == targetCellName)
                            {
                                // Update the formula/value of the user-defined cell
                                user.Value.Val = newFormula;
                                cellUpdated = true;
                                break;
                            }
                        }

                        if (cellUpdated)
                            break;
                    }

                    if (cellUpdated)
                        break;
                }

                if (!cellUpdated)
                {
                    Console.WriteLine($"User-defined cell '{targetCellName}' not found in the diagram.");
                }

                // Save the updated diagram in VDX format
                diagram.Save(outputPath, SaveFileFormat.Vdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}