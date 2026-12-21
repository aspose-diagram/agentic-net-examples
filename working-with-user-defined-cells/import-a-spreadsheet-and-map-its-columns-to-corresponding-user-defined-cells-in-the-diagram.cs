using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Cells;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Input spreadsheet path (Excel file)
        string spreadsheetPath = "data.xlsx";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify spreadsheet exists
        if (!File.Exists(spreadsheetPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {spreadsheetPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load the spreadsheet using Aspose.Cells
                Workbook workbook = new Workbook(spreadsheetPath);
                Worksheet sheet = workbook.Worksheets[0];

                // Determine the range of data (skip header row)
                int firstDataRow = 1; // assuming row 0 contains headers
                int maxRow = sheet.Cells.MaxDataRow;

                // Iterate through each data row
                for (int row = firstDataRow; row <= maxRow; row++)
                {
                    // First column contains the shape name to map
                    string shapeName = sheet.Cells[row, 0].StringValue;
                    if (string.IsNullOrWhiteSpace(shapeName))
                        continue; // skip rows without a shape identifier

                    // Find the shape by its NameU property
                    Shape targetShape = FindShapeByName(diagram, shapeName);
                    if (targetShape == null)
                    {
                        Console.Error.WriteLine($"Shape not found: {shapeName}");
                        continue;
                    }

                    // Iterate through remaining columns: header = user-defined cell name, value = cell value
                    int maxCol = sheet.Cells.MaxDataColumn;
                    for (int col = 1; col <= maxCol; col++)
                    {
                        // Header cell (row 0) provides the user-defined cell name
                        string userCellName = sheet.Cells[0, col].StringValue;
                        if (string.IsNullOrWhiteSpace(userCellName))
                            continue; // skip empty headers

                        // Value cell for this row/column
                        string cellValue = sheet.Cells[row, col].StringValue ?? string.Empty;

                        // Update or add the user-defined cell in the shape
                        User existingUser = FindUserByName(targetShape, userCellName);
                        if (existingUser != null)
                        {
                            // Update existing user-defined cell value
                            existingUser.Value.Val = cellValue;
                        }
                        else
                        {
                            // Create a new user-defined cell
                            User newUser = new User();
                            newUser.Name = userCellName;
                            newUser.NameU = userCellName;
                            newUser.Value.Val = cellValue;
                            newUser.Prompt.Value = string.Empty;
                            targetShape.Users.Add(newUser);
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Helper method to locate a shape by its NameU across all pages
    private static Shape FindShapeByName(Diagram diagram, string nameU)
    {
        foreach (Page page in diagram.Pages)
        {
            foreach (Shape shape in page.Shapes)
            {
                if (string.Equals(shape.NameU, nameU, StringComparison.OrdinalIgnoreCase))
                {
                    return shape;
                }
            }
        }
        return null;
    }

    // Helper method to locate a user-defined cell by its NameU within a shape
    private static User FindUserByName(Shape shape, string userNameU)
    {
        foreach (User user in shape.Users)
        {
            if (string.Equals(user.NameU, userNameU, StringComparison.OrdinalIgnoreCase))
            {
                return user;
            }
        }
        return null;
    }
}