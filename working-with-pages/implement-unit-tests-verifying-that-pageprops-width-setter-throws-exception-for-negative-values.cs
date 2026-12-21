using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Create a new empty diagram.
        try
        {
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page to work with.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram does not contain any pages.");
                    return;
                }

                // Access the first page.
                Page page = diagram.Pages[0];

                // Test 1: Setting a negative width should throw an exception.
                bool negativeWidthExceptionThrown = false;
                try
                {
                    // Attempt to set an invalid negative width.
                    page.PageSheet.PageProps.PageWidth.Value = -5.0;
                }
                catch (Exception)
                {
                    // Expected path: an exception is thrown.
                    negativeWidthExceptionThrown = true;
                }

                if (!negativeWidthExceptionThrown)
                {
                    throw new Exception("Test failed: Setting a negative PageWidth did not throw an exception.");
                }
                else
                {
                    Console.WriteLine("Test passed: Negative PageWidth correctly threw an exception.");
                }

                // Test 2: Setting a valid positive width should succeed without exception.
                try
                {
                    page.PageSheet.PageProps.PageWidth.Value = 8.5;
                    Console.WriteLine("Test passed: Positive PageWidth set successfully.");
                }
                catch (Exception ex)
                {
                    throw new Exception("Test failed: Setting a positive PageWidth threw an exception.", ex);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}