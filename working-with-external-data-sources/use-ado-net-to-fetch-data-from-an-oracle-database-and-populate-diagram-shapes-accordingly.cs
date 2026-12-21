using System;
using System.IO;
using System.Data;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input diagram file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Simulate fetching data from an Oracle database.
        // In a real scenario, replace the following block with actual ADO.NET code,
        // e.g., using Oracle.ManagedDataAccess.Client and a proper connection string.
        DataTable dataTable = new DataTable();
        dataTable.Columns.Add("Title", typeof(string));
        dataTable.Columns.Add("X", typeof(double));
        dataTable.Columns.Add("Y", typeof(double));

        // Sample rows representing data that would come from the database.
        dataTable.Rows.Add("First Item", 2.0, 2.0);
        dataTable.Rows.Add("Second Item", 4.0, 2.0);
        dataTable.Rows.Add("Third Item", 6.0, 2.0);

        // Load the existing diagram inside a using block.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the active page where shapes will be added.
                Page page = diagram.ActivePage;

                // Iterate over each data row and create a rectangle shape with the title as text.
                foreach (DataRow row in dataTable.Rows)
                {
                    // Extract values from the DataRow.
                    string title = row["Title"]?.ToString() ?? string.Empty;
                    double pinX = Convert.ToDouble(row["X"]);
                    double pinY = Convert.ToDouble(row["Y"]);

                    // Add a rectangle shape to the page.
                    // The AddShape method returns the shape ID (long).
                    long shapeId = page.AddShape(pinX, pinY, "Rectangle", false);

                    // Retrieve the actual Shape object using the returned ID.
                    Shape shape = page.Shapes.GetShape(shapeId);

                    // Clear any existing text and add the new title.
                    shape.Text.Value.Clear();
                    shape.Text.Value.Add(new Txt(title));

                    // Optionally, adjust the shape size.
                    shape.XForm.Width.Value = 1.5;   // width in inches
                    shape.XForm.Height.Value = 0.8;  // height in inches
                }

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}