using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file and output XML file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.xml";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the VBA project
            VbaProject vbaProject = diagram.VbaProject;

            // Create the root XML element
            XElement root = new XElement("VbaProject",
                new XElement("Name", vbaProject.Name ?? string.Empty),
                new XElement("IsSigned", vbaProject.IsSigned),
                new XElement("IsProtected", vbaProject.IsProtected)
            );

            // Serialize VBA modules
            XElement modulesElement = new XElement("Modules");
            foreach (VbaModule module in vbaProject.Modules)
            {
                XElement moduleElement = new XElement("Module",
                    new XElement("Name", module.Name ?? string.Empty),
                    new XElement("Codes", module.Codes ?? string.Empty)
                );
                modulesElement.Add(moduleElement);
            }
            root.Add(modulesElement);

            // Serialize VBA references
            XElement referencesElement = new XElement("References");
            for (int i = 0; i < vbaProject.References.Count; i++)
            {
                var reference = vbaProject.References[i];
                XElement referenceElement = new XElement("Reference",
                    new XElement("Name", reference.Name ?? string.Empty),
                    new XElement("Libid", reference.Libid ?? string.Empty),
                    new XElement("Type", reference.Type.ToString())
                );
                referencesElement.Add(referenceElement);
            }
            root.Add(referencesElement);

            // Build the XML document and save it
            XDocument doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}