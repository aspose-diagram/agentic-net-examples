using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Cells;
using Aspose.Cells.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing embedded OLE Excel worksheets
        string inputPath = "input.vsdx";

        // Output folder where extracted CSV files will be saved
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Verify the shape is a foreign (OLE) shape and contains object data
                    if (shape.Type == TypeValue.Foreign &&
                        shape.ForeignData != null &&
                        shape.ForeignData.ForeignType == ForeignType.Object &&
                        shape.ForeignData.ObjectData != null &&
                        shape.ForeignData.ObjectData.Length > 0)
                    {
                        // Identify Excel OLE objects by file extension in the source name
                        string sourceName = shape.ForeignData.ObjectSourceFullName ?? string.Empty;
                        if (sourceName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase) ||
                            sourceName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            // Load the embedded Excel workbook from the OLE binary data
                            using (MemoryStream oleStream = new MemoryStream(shape.ForeignData.ObjectData))
                            {
                                Workbook workbook = new Workbook(oleStream);

                                // Export each worksheet to a separate CSV file
                                for (int i = 0; i < workbook.Worksheets.Count; i++)
                                {
                                    // Set the active worksheet index
                                    workbook.Worksheets.ActiveSheetIndex = i;

                                    // Prepare a safe file name for the CSV output
                                    string sheetName = workbook.Worksheets[i].Name;
                                    if (string.IsNullOrWhiteSpace(sheetName))
                                    {
                                        sheetName = $"Sheet{i + 1}";
                                    }
                                    // Replace any invalid filename characters
                                    foreach (char c in Path.GetInvalidFileNameChars())
                                    {
                                        sheetName = sheetName.Replace(c, '_');
                                    }

                                    string csvFileName = $"shape_{shape.ID}_sheet_{sheetName}.csv";
                                    string csvPath = Path.Combine(outputFolder, csvFileName);

                                    // Configure CSV (Txt) save options
                                    TxtSaveOptions csvOptions = new TxtSaveOptions(SaveFormat.CSV);
                                    csvOptions.Separator = ',';
                                    // Note: Aspose.Cells does not provide an option to include cell formatting in CSV.
                                    // The CSV will contain raw values only.

                                    // Save the worksheet as CSV
                                    workbook.Save(csvPath, csvOptions);
                                    Console.WriteLine($"Exported OLE Excel worksheet to CSV: {csvPath}");
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
