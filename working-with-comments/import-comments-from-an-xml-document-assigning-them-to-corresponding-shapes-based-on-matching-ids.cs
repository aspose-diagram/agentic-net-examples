using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file, XML comments file, and output Visio file.
        string inputPath = "input.vsdx";
        string xmlPath = "comments.xml";
        string outputPath = "output.vsdx";

        // Verify input files exist.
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

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load the XML document containing comments.
                XDocument xDoc = XDocument.Load(xmlPath);
                // Expected XML format:
                // <Comments>
                //   <Comment>
                //     <ShapeId>123</ShapeId>
                //     <Text>Sample comment</Text>
                //     <X>1.0</X>   <!-- optional -->
                //     <Y>2.0</Y>   <!-- optional -->
                //   </Comment>
                //   ...
                // </Comments>

                foreach (XElement commentElem in xDoc.Root.Elements("Comment"))
                {
                    // Parse required fields.
                    long shapeId = 0;
                    string text = commentElem.Element("Text")?.Value ?? string.Empty;
                    double x = 0.0;
                    double y = 0.0;

                    // ShapeId is mandatory for associating the comment.
                    XElement idElem = commentElem.Element("ShapeId");
                    if (idElem != null && long.TryParse(idElem.Value, out long parsedId))
                    {
                        shapeId = parsedId;
                    }
                    else
                    {
                        // If no ShapeId, skip this comment.
                        Console.Error.WriteLine("Comment element missing valid ShapeId; skipping.");
                        continue;
                    }

                    // Optional coordinates.
                    XElement xElem = commentElem.Element("X");
                    if (xElem != null && double.TryParse(xElem.Value, out double parsedX))
                        x = parsedX;
                    XElement yElem = commentElem.Element("Y");
                    if (yElem != null && double.TryParse(yElem.Value, out double parsedY))
                        y = parsedY;

                    // Locate the shape on any page.
                    Shape? targetShape = null;
                    Page? targetPage = null;
                    foreach (Page page in diagram.Pages)
                    {
                        try
                        {
                            Shape shape = page.Shapes.GetShape(shapeId);
                            // If GetShape succeeds, we have the shape.
                            targetShape = shape;
                            targetPage = page;
                            break;
                        }
                        catch
                        {
                            // Shape not found on this page; continue searching.
                        }
                    }

                    if (targetShape != null && targetPage != null)
                    {
                        // Add a comment associated with the shape.
                        // The AddComment method links the comment to the shape.
                        targetPage.AddComment(targetShape, text);
                    }
                    else
                    {
                        // Shape not found; add a page-level comment at given coordinates.
                        // Use the first page as a fallback.
                        Page fallbackPage = diagram.Pages[0];
                        fallbackPage.AddComment(x, y, text);
                    }
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}