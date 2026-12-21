using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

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
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Access the first page and the first shape on that page.
            Page firstPage = (Page)diagram.Pages[0];
            Shape shape = (Shape)firstPage.Shapes[0];

            // Capture the vertex list before modification.
            List<string> beforeVertices = new List<string>();
            foreach (Geom geom in shape.Geoms)
            {
                foreach (object segmentObj in geom.CoordinateCol)
                {
                    if (segmentObj is MoveTo)
                    {
                        MoveTo move = (MoveTo)segmentObj;
                        double x = move.X.Value;
                        double y = move.Y.Value;
                        beforeVertices.Add($"MoveTo:{x},{y}");
                    }
                    else if (segmentObj is LineTo)
                    {
                        LineTo line = (LineTo)segmentObj;
                        double x = line.X.Value;
                        double y = line.Y.Value;
                        beforeVertices.Add($"LineTo:{x},{y}");
                    }
                }
            }

            // Modify the geometry: add a new LineTo vertex to the first geometry.
            if (shape.Geoms.Count > 0)
            {
                Geom targetGeom = (Geom)shape.Geoms[0];
                LineTo newSegment = new LineTo();
                newSegment.X.Value = 5.0;
                newSegment.Y.Value = 5.0;
                targetGeom.CoordinateCol.Add(newSegment);
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            // Capture the vertex list after modification.
            List<string> afterVertices = new List<string>();
            foreach (Geom geom in shape.Geoms)
            {
                foreach (object segmentObj in geom.CoordinateCol)
                {
                    if (segmentObj is MoveTo)
                    {
                        MoveTo move = (MoveTo)segmentObj;
                        double x = move.X.Value;
                        double y = move.Y.Value;
                        afterVertices.Add($"MoveTo:{x},{y}");
                    }
                    else if (segmentObj is LineTo)
                    {
                        LineTo line = (LineTo)segmentObj;
                        double x = line.X.Value;
                        double y = line.Y.Value;
                        afterVertices.Add($"LineTo:{x},{y}");
                    }
                }
            }

            // Compare the before and after vertex lists.
            bool listsAreEqual = true;
            if (beforeVertices.Count != afterVertices.Count)
            {
                listsAreEqual = false;
            }
            else
            {
                for (int i = 0; i < beforeVertices.Count; i++)
                {
                    if (!beforeVertices[i].Equals(afterVertices[i]))
                    {
                        listsAreEqual = false;
                        break;
                    }
                }
            }

            // Output the comparison result.
            if (listsAreEqual)
            {
                Console.WriteLine("Vertex lists are identical. No changes detected.");
            }
            else
            {
                Console.WriteLine("Vertex lists differ after modification.");
                Console.WriteLine("Before vertices:");
                foreach (string v in beforeVertices)
                {
                    Console.WriteLine(v);
                }
                Console.WriteLine("After vertices:");
                foreach (string v in afterVertices)
                {
                    Console.WriteLine(v);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}