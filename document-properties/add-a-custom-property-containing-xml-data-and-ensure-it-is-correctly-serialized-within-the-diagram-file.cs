using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new custom document property to hold XML data.
                CustomProp xmlProp = new CustomProp();
                xmlProp.Name = "XmlData";
                xmlProp.PropType = PropType.String;

                // Example XML content to store.
                string xmlContent = "<root><item id=\"1\">Value</item></root>";
                xmlProp.CustomValue.ValueString = xmlContent;

                // Add the custom property to the document's custom properties collection.
                diagram.DocumentProps.CustomProps.Add(xmlProp);

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}