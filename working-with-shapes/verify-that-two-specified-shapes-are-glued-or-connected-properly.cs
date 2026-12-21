using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // IDs of the two shapes to verify
        long shapeIdOne = 15;
        long shapeIdTwo = 16;

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Get the first page (adjust if a specific page is required)
            Page page = diagram.Pages[0];

            // Retrieve the shapes by their IDs
            Shape shapeOne = page.Shapes.GetShape(shapeIdOne);
            Shape shapeTwo = page.Shapes.GetShape(shapeIdTwo);

            // Verify that both shapes were retrieved
            if (shapeOne == null || shapeTwo == null)
            {
                Console.Error.WriteLine("One or both shapes could not be found in the diagram.");
                return;
            }

            // Check if the shapes are glued
            bool areGlued = shapeOne.IsGlued(shapeTwo);

            // Check if the shapes are connected
            bool areConnected = shapeOne.IsConnected(shapeTwo);

            // Output the verification results
            Console.WriteLine($"Shape {shapeIdOne} and Shape {shapeIdTwo} glued: {areGlued}");
            Console.WriteLine($"Shape {shapeIdOne} and Shape {shapeIdTwo} connected: {areConnected}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}