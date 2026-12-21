using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Xsl;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing SolutionXML elements
        string inputPath = "input.vsdx";
        // XSLT file that defines the transformation
        string xsltPath = "transform.xslt";
        // Output report generated after applying the XSLT
        string outputReportPath = "report.xml";

        // Verify that the input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify that the XSLT file exists
        if (!File.Exists(xsltPath))
        {
            Console.Error.WriteLine($"XSLT file does not exist: {xsltPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect all SolutionXML XML fragments into a single XML string
                StringBuilder xmlBuilder = new StringBuilder();
                foreach (SolutionXML sol in diagram.SolutionXMLs)
                {
                    xmlBuilder.Append(sol.XmlValue);
                }

                // If no SolutionXML elements were found, exit gracefully
                if (xmlBuilder.Length == 0)
                {
                    Console.Error.WriteLine("No SolutionXML elements found in the diagram.");
                    return;
                }

                // Wrap fragments in a root element to form well‑formed XML
                string combinedXml = $"<Root>{xmlBuilder}</Root>";

                // Load the combined XML into an XmlDocument
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(combinedXml);

                // Load the XSLT transformation
                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xsltPath);

                // Perform the transformation and write the result to the output file
                using (MemoryStream ms = new MemoryStream())
                {
                    xslt.Transform(xmlDoc, null, ms);
                    File.WriteAllBytes(outputReportPath, ms.ToArray());
                }

                Console.WriteLine($"Report generated successfully: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}