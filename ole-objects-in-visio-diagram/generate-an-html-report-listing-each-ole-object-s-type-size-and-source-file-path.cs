using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output HTML report path
        string outputReportPath = "outputReport.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare HTML content using StringBuilder
                StringBuilder htmlBuilder = new StringBuilder();

                // HTML header and table start
                htmlBuilder.AppendLine("<!DOCTYPE html>");
                htmlBuilder.AppendLine("<html lang=\"en\">");
                htmlBuilder.AppendLine("<head><meta charset=\"UTF-8\"><title>OLE Objects Report</title></head>");
                htmlBuilder.AppendLine("<body>");
                htmlBuilder.AppendLine("<h1>OLE Objects Report</h1>");
                htmlBuilder.AppendLine("<table border=\"1\" cellpadding=\"5\" cellspacing=\"0\">");
                htmlBuilder.AppendLine("<tr><th>Page Number</th><th>Shape ID</th><th>OLE Type</th><th>Width</th><th>Height</th><th>Source Path</th></tr>");

                int pageNumber = 0;
                // Iterate through each page
                foreach (Page page in diagram.Pages)
                {
                    pageNumber++;

                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Verify the shape is a foreign OLE object
                        if (shape.Type == TypeValue.Foreign &&
                            shape.ForeignData != null &&
                            shape.ForeignData.ForeignType == ForeignType.Object &&
                            shape.ForeignData.ObjectData != null &&
                            shape.ForeignData.ObjectData.Length > 0)
                        {
                            // Retrieve OLE type as string
                            string oleType = shape.ForeignData.ObjectType.ToString();

                            // Retrieve size (width and height) – values are in inches
                            double width = shape.XForm.Width.Value;
                            double height = shape.XForm.Height.Value;

                            // Retrieve source file path if available
                            string sourcePath = shape.ForeignData.ObjectSourceFullName ?? string.Empty;

                            // Append a row to the HTML table
                            htmlBuilder.AppendLine("<tr>");
                            htmlBuilder.AppendLine($"<td>{pageNumber}</td>");
                            htmlBuilder.AppendLine($"<td>{shape.ID}</td>");
                            htmlBuilder.AppendLine($"<td>{oleType}</td>");
                            htmlBuilder.AppendLine($"<td>{width:F2}</td>");
                            htmlBuilder.AppendLine($"<td>{height:F2}</td>");
                            htmlBuilder.AppendLine($"<td>{System.Web.HttpUtility.HtmlEncode(sourcePath)}</td>");
                            htmlBuilder.AppendLine("</tr>");
                        }
                    }
                }

                // Close table and HTML tags
                htmlBuilder.AppendLine("</table>");
                htmlBuilder.AppendLine("</body>");
                htmlBuilder.AppendLine("</html>");

                // Write the HTML report to the output file
                File.WriteAllText(outputReportPath, htmlBuilder.ToString());
                Console.WriteLine($"Report generated successfully: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}