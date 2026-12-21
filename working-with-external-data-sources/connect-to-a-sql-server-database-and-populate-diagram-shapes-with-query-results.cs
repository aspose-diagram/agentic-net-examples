using System;
using System.IO;
using System.Data;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page (or create one if none exist)
                Page page;
                if (diagram.Pages.Count > 0)
                {
                    page = diagram.Pages[0];
                }
                else
                {
                    // Create a new blank page and add it to the diagram
                    page = new Page();
                    diagram.Pages.Add(page);
                }

                // -----------------------------------------------------------------
                // Simulate retrieving data from a SQL Server database.
                // In a real scenario you would use System.Data.SqlClient like:
                //   using (SqlConnection conn = new SqlConnection(connectionString))
                //   {
                //       conn.Open();
                //       SqlCommand cmd = new SqlCommand(query, conn);
                //       SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //       DataTable dt = new DataTable();
                //       adapter.Fill(dt);
                //   }
                // -----------------------------------------------------------------
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Id", typeof(int));
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("Value", typeof(string));

                // Sample rows
                dataTable.Rows.Add(1, "First Item", "A");
                dataTable.Rows.Add(2, "Second Item", "B");
                dataTable.Rows.Add(3, "Third Item", "C");

                // Starting coordinates for shape placement (in inches)
                double startX = 1.0;
                double startY = 1.0;
                double offsetX = 2.5; // horizontal distance between shapes
                double offsetY = 1.5; // vertical distance between rows

                // Iterate over each data row and create a rectangle shape with the data
                int rowIndex = 0;
                foreach (DataRow row in dataTable.Rows)
                {
                    // Calculate position for the current shape
                    double posX = startX + (rowIndex % 5) * offsetX;
                    double posY = startY + (rowIndex / 5) * offsetY;

                    // Add a rectangle shape using the built‑in master "Rectangle"
                    // The fourth parameter (isCalculate) must be a bool, not an int
                    long shapeId = page.AddShape(posX, posY, "Rectangle", false);
                    Shape shape = page.Shapes.GetShape(shapeId);

                    // Clear any existing text and add the "Name" column value
                    shape.Text.Value.Clear();
                    shape.Text.Value.Add(new Txt(row["Name"].ToString()));

                    // Optionally store the Id in the shape's comment (Misc.Comment)
                    if (shape.Misc != null && shape.Misc.Comment != null)
                    {
                        shape.Misc.Comment.Value = $"RecordId:{row["Id"]}";
                    }

                    rowIndex++;
                }

                // Refresh the diagram to ensure any data‑related changes are applied
                diagram.Refresh();

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}