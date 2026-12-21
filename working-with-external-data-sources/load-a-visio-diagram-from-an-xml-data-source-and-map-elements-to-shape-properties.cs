using System;
using System.IO;
using System.Xml;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram (XML VDX format) and XML data source paths
        string inputPath = "input.vdx";
        string xmlDataPath = "data.xml";
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(xmlDataPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {xmlDataPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the XML VDX file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load the XML data that contains shape property mappings
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlDataPath);

                // Select all Shape elements in the XML
                XmlNodeList shapeNodes = xmlDoc.SelectNodes("//Shape");
                if (shapeNodes != null)
                {
                    foreach (XmlNode shapeNode in shapeNodes)
                    {
                        // Retrieve the NameU attribute to identify the target shape
                        string nameU = shapeNode.Attributes?["NameU"]?.Value;
                        if (string.IsNullOrEmpty(nameU))
                            continue;

                        // Find the shape in the diagram by NameU
                        Shape targetShape = null;
                        foreach (Page page in diagram.Pages)
                        {
                            foreach (Shape shape in page.Shapes)
                            {
                                if (shape.NameU == nameU)
                                {
                                    targetShape = shape;
                                    break;
                                }
                            }
                            if (targetShape != null)
                                break;
                        }

                        // If the shape is not found, skip to the next XML entry
                        if (targetShape == null)
                        {
                            Console.WriteLine($"Shape with NameU '{nameU}' not found in diagram.");
                            continue;
                        }

                        // Map FillForegnd property if present
                        XmlNode fillNode = shapeNode.SelectSingleNode("FillForegnd");
                        if (fillNode != null && !string.IsNullOrEmpty(fillNode.InnerText))
                        {
                            // Set the fill foreground color (expects a string like "#FF0000")
                            targetShape.Fill.FillForegnd.Value = fillNode.InnerText.Trim();
                        }

                        // Map Text property if present
                        XmlNode textNode = shapeNode.SelectSingleNode("Text");
                        if (textNode != null && !string.IsNullOrEmpty(textNode.InnerText))
                        {
                            // Clear existing text and add new text run
                            targetShape.Text.Value.Clear();
                            targetShape.Text.Value.Add(new Txt(textNode.InnerText.Trim()));
                        }

                        // Additional property mappings can be added here following the same pattern
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}