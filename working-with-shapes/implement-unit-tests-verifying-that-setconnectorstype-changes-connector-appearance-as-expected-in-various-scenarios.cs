using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Create a new empty diagram.
        using (Diagram diagram = new Diagram())
        {
            try
            {
                // Add a single page to the diagram.
                Page page = new Page();
                diagram.Pages.Add(page);

                // Add two rectangle shapes to serve as connector endpoints.
                long rect1Id = page.AddShape(1.0, 1.0, 2.0, 1.0, "Rectangle", false);
                long rect2Id = page.AddShape(5.0, 1.0, 2.0, 1.0, "Rectangle", false);
                Shape rect1 = page.Shapes.GetShape(rect1Id);
                Shape rect2 = page.Shapes.GetShape(rect2Id);

                // Helper method to run a test and report result.
                void RunTest(string testName, Action testAction)
                {
                    try
                    {
                        testAction();
                        Console.WriteLine($"{testName}: Passed");
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"{testName}: Failed - {ex.Message}");
                    }
                }

                // Test 1: Straight line connector appearance.
                RunTest("TestStraightConnector", () =>
                {
                    long connId = page.AddShape(0, 0, 0, 0, "Dynamic connector", false);
                    Shape connector = page.Shapes.GetShape(connId);
                    connector.SetConnectorsType(ConnectorsTypeValue.StraightLines);

                    if (connector.Layout == null ||
                        connector.Layout.ShapeRouteStyle == null ||
                        connector.Layout.ShapeRouteStyle.Value != ShapeRouteStyleValue.Straight)
                    {
                        throw new Exception("Connector routing style is not Straight as expected.");
                    }
                });

                // Test 2: Right-angle connector appearance.
                RunTest("TestRightAngleConnector", () =>
                {
                    long connId = page.AddShape(0, 0, 0, 0, "Dynamic connector", false);
                    Shape connector = page.Shapes.GetShape(connId);
                    connector.SetConnectorsType(ConnectorsTypeValue.RightAngle);

                    if (connector.Layout == null ||
                        connector.Layout.ShapeRouteStyle == null ||
                        connector.Layout.ShapeRouteStyle.Value != ShapeRouteStyleValue.RightAngle)
                    {
                        throw new Exception("Connector routing style is not RightAngle as expected.");
                    }
                });

                // Test 3: Curved connector appearance.
                RunTest("TestCurvedConnector", () =>
                {
                    long connId = page.AddShape(0, 0, 0, 0, "Dynamic connector", false);
                    Shape connector = page.Shapes.GetShape(connId);
                    connector.SetConnectorsType(ConnectorsTypeValue.CurvedLines);

                    // Curved connectors typically have no explicit ShapeRouteStyle set.
                    if (connector.Layout != null && connector.Layout.ShapeRouteStyle != null)
                    {
                        throw new Exception("Curved connector should not have a ShapeRouteStyle defined.");
                    }
                });

                // Test 4: Ensure non-connector shape is unaffected.
                RunTest("TestNonConnectorUnaffected", () =>
                {
                    // Attempt to set connector type on a rectangle shape.
                    rect1.SetConnectorsType(ConnectorsTypeValue.CurvedLines);

                    // Rectangle should not have a Layout or ShapeRouteStyle set.
                    if (rect1.Layout != null && rect1.Layout.ShapeRouteStyle != null)
                    {
                        throw new Exception("Non-connector shape should not have a routing style set.");
                    }
                });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}