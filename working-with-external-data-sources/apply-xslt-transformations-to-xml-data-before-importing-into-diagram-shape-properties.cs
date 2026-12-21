using System;
using System.IO;
using System.Xml;
using System.Xml.Xsl;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths
        string inputPath = "input.vsdx";
        string xmlPath = "data.xml";
        string xsltPath = "transform.xslt";
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {xmlPath}");
            return;
        }
        if (!File.Exists(xsltPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {xsltPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Perform XSLT transformation on the XML data
                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xsltPath);
                string transformedXml;
                using (StringWriter stringWriter = new StringWriter())
                {
                    xslt.Transform(xmlPath, null, stringWriter);
                    transformedXml = stringWriter.ToString();
                }

                // Add a new rectangle shape to the active page
                long shapeId = diagram.ActivePage.AddShape(2.0, 2.0, "Rectangle", false);
                Shape shape = diagram.ActivePage.Shapes.GetShape(shapeId);

                // Clear existing text and set the transformed XML as shape text
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt(transformedXml));

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}