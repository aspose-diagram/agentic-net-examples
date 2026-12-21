using System;
using System.IO;
using System.Xml;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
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
                // Target shape name (replace with the actual shape name as needed)
                string targetShapeName = "MyShape";

                // Locate the shape by NameU
                Shape targetShape = null;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.NameU == targetShapeName)
                        {
                            targetShape = shape;
                            break;
                        }
                    }
                    if (targetShape != null) break;
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine($"Shape with name '{targetShapeName}' not found.");
                    return;
                }

                // Prepare XML that will be stored in SolutionXML
                XmlDocument xmlDoc = new XmlDocument();

                // Create root element <SolutionXML>
                XmlElement root = xmlDoc.CreateElement("SolutionXML");
                xmlDoc.AppendChild(root);

                // Create <Shape> element with the shape's ID
                XmlElement shapeNode = xmlDoc.CreateElement("Shape");
                shapeNode.SetAttribute("ID", targetShape.ID.ToString());
                root.AppendChild(shapeNode);

                // Add a custom data row under the shape node
                XmlElement dataRow = xmlDoc.CreateElement("DataRow");
                dataRow.SetAttribute("Name", "CustomRow");
                dataRow.InnerText = "CustomValue";
                shapeNode.AppendChild(dataRow);

                // Determine if a SolutionXML with a specific name already exists
                string solutionXmlName = "CustomData";
                SolutionXML existing = null;
                foreach (SolutionXML sxml in diagram.SolutionXMLs)
                {
                    if (sxml.Name == solutionXmlName)
                    {
                        existing = sxml;
                        break;
                    }
                }

                if (existing != null)
                {
                    // Append new XML to the existing SolutionXML's XmlValue
                    XmlDocument existingDoc = new XmlDocument();
                    existingDoc.LoadXml(existing.XmlValue);

                    // Import the new shape node into the existing document
                    XmlNode importedNode = existingDoc.ImportNode(shapeNode, true);
                    existingDoc.DocumentElement?.AppendChild(importedNode);

                    // Update the XmlValue
                    existing.XmlValue = existingDoc.OuterXml;
                }
                else
                {
                    // Create a new SolutionXML element and add it to the collection
                    SolutionXML newSolutionXml = new SolutionXML();
                    newSolutionXml.Name = solutionXmlName;
                    newSolutionXml.XmlValue = xmlDoc.OuterXml;
                    diagram.SolutionXMLs.Add(newSolutionXml);
                }

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}