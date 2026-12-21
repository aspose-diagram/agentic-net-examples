using System;
using System.IO;
using System.Xml;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output report file path
        string outputReportPath = "outputReport.txt";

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
                bool hasSolutionXml = false;
                XmlDocument solutionXmlDoc = new XmlDocument();

                // Attempt to read SolutionXML elements from the diagram
                try
                {
                    foreach (SolutionXML solXml in diagram.SolutionXMLs)
                    {
                        if (!string.IsNullOrEmpty(solXml.XmlValue))
                        {
                            // Load the first non‑empty SolutionXML content
                            solutionXmlDoc.LoadXml(solXml.XmlValue);
                            hasSolutionXml = true;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error while processing SolutionXML: {ex.Message}");
                }

                // Build the report
                using (StringWriter reportWriter = new StringWriter())
                {
                    reportWriter.WriteLine("Shape Count Summary Report");
                    reportWriter.WriteLine($"Generated on: {DateTime.Now}");
                    reportWriter.WriteLine();

                    if (hasSolutionXml)
                    {
                        // Analyze the SolutionXML hierarchy to count shapes per page
                        XmlNodeList pageNodes = solutionXmlDoc.SelectNodes("//Pages/Page");
                        if (pageNodes != null && pageNodes.Count > 0)
                        {
                            foreach (XmlNode pageNode in pageNodes)
                            {
                                string pageId = pageNode.Attributes["id"]?.Value ?? "Unknown";
                                XmlNodeList shapeNodes = pageNode.SelectNodes("./Shapes/Shape");
                                int shapeCount = shapeNodes?.Count ?? 0;
                                reportWriter.WriteLine($"Page ID {pageId}: {shapeCount} shape(s) (derived from SolutionXML)");
                            }
                        }
                        else
                        {
                            reportWriter.WriteLine("No page information found in SolutionXML.");
                        }
                    }
                    else
                    {
                        // Fallback: count shapes directly from the diagram pages
                        int pageIndex = 0;
                        foreach (Page page in diagram.Pages)
                        {
                            pageIndex++;
                            int shapeCount = 0;
                            foreach (Shape shape in page.Shapes)
                            {
                                // Exclude logically deleted shapes
                                if (shape.Del == BOOL.True)
                                    continue;
                                shapeCount++;
                            }
                            reportWriter.WriteLine($"Page {pageIndex}: {shapeCount} shape(s)");
                        }
                    }

                    // Write the report to the output file
                    File.WriteAllText(outputReportPath, reportWriter.ToString());
                    Console.WriteLine($"Report generated successfully: {outputReportPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}