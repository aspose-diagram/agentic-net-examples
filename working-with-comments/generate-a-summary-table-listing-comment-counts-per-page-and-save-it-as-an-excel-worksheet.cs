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
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new Excel workbook
                Workbook workbook = new Workbook();
                Worksheet sheet = workbook.Worksheets[0];

                // Write table headers
                sheet.Cells[0, 0].PutValue("Page Name");
                sheet.Cells[0, 1].PutValue("Comment Count");

                int rowIndex = 1;

                // Iterate through each page and count comments
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page name (fallback to "Unnamed" if null)
                    string pageName = page.Name ?? "Unnamed";

                    // Count annotations (comments) on the page
                    int commentCount = page.PageSheet.Annotations.Count;

                    // Write data to Excel cells
                    sheet.Cells[rowIndex, 0].PutValue(pageName);
                    sheet.Cells[rowIndex, 1].PutValue(commentCount);

                    rowIndex++;
                }

                // Save the workbook as an Excel file
                workbook.Save(outputPath, SaveFormat.Xlsx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}