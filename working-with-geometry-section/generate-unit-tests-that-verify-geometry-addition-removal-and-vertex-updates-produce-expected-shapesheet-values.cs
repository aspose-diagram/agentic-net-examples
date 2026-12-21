using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (mandatory pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the active page
                Page page = diagram.ActivePage;

                // ------------------------------------------------------------
                // Add a rectangle shape to the page
                // ------------------------------------------------------------
                long rectId = page.AddShape(1.0, 1.0, "Rectangle", false);
                Shape rect = page.Shapes.GetShape(rectId);

                // Ensure the shape has at least one geometry section
                if (rect.Geoms == null || rect.Geoms.Count == 0)
                    throw new Exception("Rectangle shape does not contain any geometry sections.");

                // ------------------------------------------------------------
                // Add a new vertex (LineTo) to the first geometry
                // ------------------------------------------------------------
                LineTo newVertex = new LineTo();
                newVertex.X.Value = 2.0;
                newVertex.Y.Value = 2.0;

                int initialVertexCount = rect.Geoms[0].CoordinateCol.Count;
                rect.Geoms[0].CoordinateCol.Add(newVertex);
                int afterAddCount = rect.Geoms[0].CoordinateCol.Count;

                // Verify that the vertex count increased by one
                if (afterAddCount != initialVertexCount + 1)
                    throw new Exception("Vertex addition failed: vertex count did not increase as expected.");

                // Verify that the added vertex has the expected coordinates
                LineTo addedVertex = (LineTo)rect.Geoms[0].CoordinateCol[afterAddCount - 1];
                if (Math.Abs(addedVertex.X.Value - 2.0) > 0.0001 || Math.Abs(addedVertex.Y.Value - 2.0) > 0.0001)
                    throw new Exception("Added vertex coordinates are not as expected.");

                // ------------------------------------------------------------
                // Remove the first vertex from the geometry (if it exists)
                // ------------------------------------------------------------
                if (rect.Geoms[0].CoordinateCol.Count > 0)
                {
                    // Capture the coordinates of the vertex to be removed for later comparison
                    LineTo removedVertex = (LineTo)rect.Geoms[0].CoordinateCol[0];
                    double removedX = removedVertex.X.Value;
                    double removedY = removedVertex.Y.Value;

                    rect.Geoms[0].CoordinateCol.RemoveAt(0);
                    int afterRemoveCount = rect.Geoms[0].CoordinateCol.Count;

                    // Verify that the vertex count decreased by one
                    if (afterRemoveCount != afterAddCount - 1)
                        throw new Exception("Vertex removal failed: vertex count did not decrease as expected.");

                    // Ensure the removed vertex is no longer present
                    foreach (object seg in rect.Geoms[0].CoordinateCol)
                    {
                        LineTo lt = seg as LineTo;
                        if (lt != null && Math.Abs(lt.X.Value - removedX) < 0.0001 && Math.Abs(lt.Y.Value - removedY) < 0.0001)
                            throw new Exception("Removed vertex still present in geometry collection.");
                    }
                }
                else
                {
                    throw new Exception("No vertices available to remove.");
                }

                // ------------------------------------------------------------
                // Update the first remaining vertex's coordinates
                // ------------------------------------------------------------
                if (rect.Geoms[0].CoordinateCol.Count > 0)
                {
                    LineTo vertexToUpdate = (LineTo)rect.Geoms[0].CoordinateCol[0];
                    vertexToUpdate.X.Value = 5.0;
                    vertexToUpdate.Y.Value = 5.0;

                    // Verify the update
                    if (Math.Abs(vertexToUpdate.X.Value - 5.0) > 0.0001 || Math.Abs(vertexToUpdate.Y.Value - 5.0) > 0.0001)
                        throw new Exception("Vertex update failed: coordinates do not match expected values.");
                }
                else
                {
                    throw new Exception("No vertices available to update.");
                }

                // ------------------------------------------------------------
                // Save the modified diagram
                // ------------------------------------------------------------
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Geometry manipulation tests passed and diagram saved successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}