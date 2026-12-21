using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Cells;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Output Excel file path
        string outputPath = "output.xlsx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Create a new Excel workbook and get the first worksheet
            Workbook workbook = new Workbook();
            Worksheet sheet = workbook.Worksheets[0];
            Cells cells = sheet.Cells;

            // Write header row
            cells[0, 0].PutValue("Page Name");
            cells[0, 1].PutValue("Shape ID");
            cells[0, 2].PutValue("Shape NameU");
            cells[0, 3].PutValue("Property Name");
            cells[0, 4].PutValue("Property Value");

            int currentRow = 1;

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Iterate through each custom property (Prop) of the shape
                    foreach (Prop prop in shape.Props)
                    {
                        // Write property details to the Excel sheet
                        cells[currentRow, 0].PutValue(page.NameU);
                        cells[currentRow, 1].PutValue(shape.ID);
                        cells[currentRow, 2].PutValue(shape.NameU);
                        cells[currentRow, 3].PutValue(prop.Name);
                        cells[currentRow, 4].PutValue(prop.Value.Val);
                        currentRow++;
                    }
                }
            }

            // Save the Excel workbook
            workbook.Save(outputPath, SaveFormat.Xlsx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}