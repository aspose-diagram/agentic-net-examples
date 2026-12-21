using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output XML file path
        string outputPath = "output.xml";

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
                // Create the root XML element
                XElement root = new XElement("Diagram");

                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Create an XML element for the current page
                    XElement pageElement = new XElement("Page",
                        new XAttribute("id", page.ID),
                        new XAttribute("name", page.Name));

                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Create an XML element for the shape
                        XElement shapeElement = new XElement("Shape",
                            new XAttribute("id", shape.ID),
                            new XAttribute("name", shape.Name));

                        // Iterate through each geometry of the shape
                        for (int geomIdx = 0; geomIdx < shape.Geoms.Count; geomIdx++)
                        {
                            // Cast the geometry object to Geom
                            Geom geometry = (Geom)shape.Geoms[geomIdx];

                            // Create an XML element for the geometry
                            XElement geomElement = new XElement("Geometry",
                                new XAttribute("index", geomIdx));

                            int rowIdx = 0;
                            // Iterate through the coordinate collection of the geometry
                            foreach (Coordinate coord in geometry.CoordinateCol)
                            {
                                double x = 0.0;
                                double y = 0.0;

                                // Extract X and Y values based on the concrete coordinate type
                                if (coord is MoveTo moveTo)
                                {
                                    x = moveTo.X.Value;
                                    y = moveTo.Y.Value;
                                }
                                else if (coord is LineTo lineTo)
                                {
                                    x = lineTo.X.Value;
                                    y = lineTo.Y.Value;
                                }
                                else if (coord is ArcTo arcTo)
                                {
                                    x = arcTo.X.Value;
                                    y = arcTo.Y.Value;
                                }
                                // Other coordinate types can be added here if needed

                                // Create an XML element for the coordinate row
                                XElement rowElement = new XElement("Row",
                                    new XAttribute("index", rowIdx),
                                    new XAttribute("X", x),
                                    new XAttribute("Y", y));

                                geomElement.Add(rowElement);
                                rowIdx++;
                            }

                            shapeElement.Add(geomElement);
                        }

                        pageElement.Add(shapeElement);
                    }

                    root.Add(pageElement);
                }

                // Build the XML document and save it
                XDocument doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
                doc.Save(outputPath);
                Console.WriteLine($"Geometry data has been exported to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}