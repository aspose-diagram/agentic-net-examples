using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    // Simple point struct for geometry processing
    struct SimplePoint
    {
        public double X;
        public double Y;
        public SimplePoint(double x, double y) { X = x; Y = y; }
    }

    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output folder for SVG files
        string outputFolder = "output";
        // Tolerance for polygon simplification (in inches)
        double tolerance = 0.5;

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                int pageIndex = 0;
                // Iterate through each page (Page has no Index property)
                foreach (Page page in diagram.Pages)
                {
                    pageIndex++;

                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        try
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Process geometry only for shapes that have Geoms
                            if (shape.Geoms == null || shape.Geoms.Count == 0)
                                continue;

                            // Simplify each Geom in the shape
                            for (int g = 0; g < shape.Geoms.Count; g++)
                            {
                                Geom geom = shape.Geoms[g];
                                List<SimplePoint> points = new List<SimplePoint>();

                                // Extract points from MoveTo and LineTo objects
                                foreach (object coord in geom.CoordinateCol)
                                {
                                    if (coord is MoveTo move)
                                    {
                                        points.Add(new SimplePoint(move.X.Value, move.Y.Value));
                                    }
                                    else if (coord is LineTo line)
                                    {
                                        points.Add(new SimplePoint(line.X.Value, line.Y.Value));
                                    }
                                    // Other geometry types are ignored for simplification
                                }

                                // If we have less than 3 points, nothing to simplify
                                if (points.Count < 3)
                                    continue;

                                // Apply Douglas-Peucker simplification
                                List<SimplePoint> simplified = SimplifyDouglasPeucker(points, tolerance);

                                // Rebuild geometry with simplified points
                                Geom newGeom = new Geom();
                                // First point as MoveTo
                                MoveTo mt = new MoveTo();
                                mt.X.Value = simplified[0].X;
                                mt.Y.Value = simplified[0].Y;
                                newGeom.CoordinateCol.Add(mt);
                                // Remaining points as LineTo
                                for (int i = 1; i < simplified.Count; i++)
                                {
                                    LineTo lt = new LineTo();
                                    lt.X.Value = simplified[i].X;
                                    lt.Y.Value = simplified[i].Y;
                                    newGeom.CoordinateCol.Add(lt);
                                }
                                // Ensure polygon is closed by adding a line back to the first point if needed
                                SimplePoint first = simplified[0];
                                SimplePoint last = simplified[simplified.Count - 1];
                                if (Math.Abs(first.X - last.X) > 1e-6 || Math.Abs(first.Y - last.Y) > 1e-6)
                                {
                                    LineTo close = new LineTo();
                                    close.X.Value = first.X;
                                    close.Y.Value = first.Y;
                                    newGeom.CoordinateCol.Add(close);
                                }

                                // Replace the original geometry with the simplified one
                                shape.Geoms[g] = newGeom;
                            }

                            // Export the (now simplified) shape to SVG
                            string svgFileName = $"page{pageIndex}_shape{shape.ID}.svg";
                            string svgPath = Path.Combine(outputFolder, svgFileName);
                            SVGSaveOptions svgOptions = new SVGSaveOptions();
                            shape.ToSvg(svgPath, svgOptions);
                        }
                        catch (Exception exShape)
                        {
                            Console.Error.WriteLine($"Error processing shape ID {shape.ID} on page {pageIndex}: {exShape.Message}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Douglas-Peucker simplification algorithm
    static List<SimplePoint> SimplifyDouglasPeucker(List<SimplePoint> points, double tolerance)
    {
        if (points == null || points.Count < 3)
            return new List<SimplePoint>(points);

        int firstIndex = 0;
        int lastIndex = points.Count - 1;
        List<int> pointIndicesToKeep = new List<int> { firstIndex, lastIndex };

        SimplifySection(points, firstIndex, lastIndex, tolerance, pointIndicesToKeep);

        pointIndicesToKeep.Sort();
        List<SimplePoint> result = new List<SimplePoint>();
        foreach (int index in pointIndicesToKeep)
        {
            result.Add(points[index]);
        }
        return result;
    }

    static void SimplifySection(List<SimplePoint> points, int startIndex, int endIndex, double tolerance, List<int> keep)
    {
        if (endIndex <= startIndex + 1)
            return;

        double maxDistance = -1.0;
        int indexFarthest = -1;

        SimplePoint startPoint = points[startIndex];
        SimplePoint endPoint = points[endIndex];

        for (int i = startIndex + 1; i < endIndex; i++)
        {
            double distance = PerpendicularDistance(points[i], startPoint, endPoint);
            if (distance > maxDistance)
            {
                maxDistance = distance;
                indexFarthest = i;
            }
        }

        if (maxDistance > tolerance)
        {
            // Keep the farthest point
            keep.Add(indexFarthest);
            // Recurse for the two segments
            SimplifySection(points, startIndex, indexFarthest, tolerance, keep);
            SimplifySection(points, indexFarthest, endIndex, tolerance, keep);
        }
    }

    // Compute perpendicular distance from point to line (start-end)
    static double PerpendicularDistance(SimplePoint pt, SimplePoint lineStart, SimplePoint lineEnd)
    {
        double dx = lineEnd.X - lineStart.X;
        double dy = lineEnd.Y - lineStart.Y;

        if (Math.Abs(dx) < 1e-12 && Math.Abs(dy) < 1e-12)
        {
            // Start and end are the same point
            return Math.Sqrt((pt.X - lineStart.X) * (pt.X - lineStart.X) + (pt.Y - lineStart.Y) * (pt.Y - lineStart.Y));
        }

        double numerator = Math.Abs(dy * pt.X - dx * pt.Y + lineEnd.X * lineStart.Y - lineEnd.Y * lineStart.X);
        double denominator = Math.Sqrt(dx * dx + dy * dy);
        return numerator / denominator;
    }
}