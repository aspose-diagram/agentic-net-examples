using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";
        // Output HTML file path.
        string outputHtmlPath = "output.html";
        // SharePoint site URL.
        string sharepointSiteUrl = "https://example.sharepoint.com/sites/mysite";
        // Server‑relative URL of the SharePoint page to update.
        string pageServerRelativeUrl = "/sites/mysite/SitePages/Page.aspx";
        // OAuth access token for SharePoint REST API.
        string accessToken = "YOUR_ACCESS_TOKEN";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Convert the Visio diagram to a single HTML file.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                // Save as a single HTML file with toolbar disabled.
                htmlOptions.SaveAsSingleFile = true;
                htmlOptions.SaveToolBar = false;
                diagram.Save(outputHtmlPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error converting diagram to HTML: {ex.Message}");
            return;
        }

        // Verify that the HTML file was created.
        if (!File.Exists(outputHtmlPath))
        {
            Console.Error.WriteLine($"Failed to create HTML output: {outputHtmlPath}");
            return;
        }

        // Read the generated HTML content.
        string htmlContent;
        try
        {
            htmlContent = File.ReadAllText(outputHtmlPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading HTML file: {ex.Message}");
            return;
        }

        // Prepare JSON payload for SharePoint REST API.
        string jsonPayload = $"{{\"CanvasContent1\":\"{EscapeJson(htmlContent)}\"}}";

        // Build the request URL for updating the page content.
        string requestUrl = $"{sharepointSiteUrl}/_api/web/GetFileByServerRelativeUrl('{pageServerRelativeUrl}')/ListItemAllFields";

        // Send the PATCH request to SharePoint.
        try
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), requestUrl);
                request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json;odata=verbose");
                request.Headers.Add("IF-MATCH", "*");
                request.Headers.Add("X-HTTP-Method", "MERGE");

                HttpResponseMessage response = client.SendAsync(request).GetAwaiter().GetResult();

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("HTML content successfully embedded into SharePoint page.");
                }
                else
                {
                    Console.Error.WriteLine($"Failed to embed HTML into SharePoint. Status: {response.StatusCode}");
                    string responseBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    Console.Error.WriteLine($"Response: {responseBody}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error communicating with SharePoint REST API: {ex.Message}");
        }
    }

    // Simple JSON string escaper for embedding HTML content.
    static string EscapeJson(string s)
    {
        if (string.IsNullOrEmpty(s))
            return string.Empty;

        return s.Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "")
                .Replace("\n", "\\n");
    }
}