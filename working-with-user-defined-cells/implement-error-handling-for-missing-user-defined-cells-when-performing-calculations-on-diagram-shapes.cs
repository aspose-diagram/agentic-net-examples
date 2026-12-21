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

        // Load the diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Name of the required user-defined cell
                const string requiredCellName = "Value";

                // Accumulator for a sample calculation (sum of numeric values)
                double total = 0.0;

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Try to find the required user-defined cell
                        User? requiredUser = null;
                        foreach (User user in shape.Users)
                        {
                            if (user.Name == requiredCellName || user.NameU == requiredCellName)
                            {
                                requiredUser = user;
                                break;
                            }
                        }

                        // If the cell is missing, report the error and continue with the next shape
                        if (requiredUser == null)
                        {
                            Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} is missing required user-defined cell '{requiredCellName}'.");
                            continue;
                        }

                        // Attempt to parse the cell value as a double
                        if (!double.TryParse(requiredUser.Value.Val, out double numericValue))
                        {
                            Console.Error.WriteLine($"Shape ID {shape.ID} has non-numeric value '{requiredUser.Value.Val}' in cell '{requiredCellName}'.");
                            continue;
                        }

                        // Add the numeric value to the total
                        total += numericValue;
                    }
                }

                // Output the calculation result
                Console.WriteLine($"Total sum of '{requiredCellName}' cells: {total}");

                // OPTIONAL: Store the result in a new shape on the first page
                if (diagram.Pages.Count > 0)
                {
                    Page firstPage = diagram.Pages[0];
                    // Add a rectangle shape to display the total
                    long newShapeId = diagram.AddShape(1, 1, "Rectangle", 0);
                    Shape totalShape = firstPage.Shapes.GetShape(newShapeId);
                    // Clear any existing text and set the new text
                    totalShape.Text.Value.Clear();
                    totalShape.Text.Value.Add(new Txt($"Total: {total}"));
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
                return;
            }

            try
            {
                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
            }
        }
    }
}