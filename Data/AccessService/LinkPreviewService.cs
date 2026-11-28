using BW_Web_Portal.Data.Models;
using HtmlAgilityPack;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using Microsoft.Identity.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;


namespace BW_Web_Portal.Data.AccessService
{
    public class LinkPreviewService
    {
        private readonly HttpClient _httpClient;
        private readonly ITokenAcquisition _tokenAcquisition;

        /*public LinkPreviewService(HttpClient httpClient, ITokenAcquisition tokenAcquisition)
        {
            _httpClient = httpClient;
            _tokenAcquisition = tokenAcquisition;
        }*/

        public LinkPreviewService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<LinkMetadata> GetLinkMetadataAsync(string url)
        {
            var metadata = new LinkMetadata { Url = url };

            try
            {
                //string[] graphScopes = new[] {"Sites.Read.All"};

                // Asynchronously acquire the access token on behalf of the logged-in user
                //string accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(graphScopes);

                // Configure request to mimic a browser, preventing some bots blocks
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode) return metadata;

                var html = await response.Content.ReadAsStringAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                // Extract Open Graph Data
                metadata.Title = GetMetaTagContent(doc, "og:title")
                                 ?? doc.DocumentNode.SelectSingleNode("//head/title")?.InnerText
                                 ?? url;

                metadata.Description = GetMetaTagContent(doc, "og:description")
                                       ?? GetMetaTagContent(doc, "description")
                                       ?? "No description available.";

                metadata.ImageUrl = GetMetaTagContent(doc, "og:image") ?? string.Empty;
                metadata.SiteName = GetMetaTagContent(doc, "og:site_name") ?? new Uri(url).Host;
            }
            catch
            {
                // Fallback for failed requests or invalid URLs
                metadata.Title = "Link Preview Unavailable";
                metadata.Description = url;
            }

            return metadata;
        }

        private string? GetMetaTagContent(HtmlDocument doc, string propertyOrName)
        {
            // Open Graph typically uses 'property', standard tags use 'name'
            var node = doc.DocumentNode.SelectSingleNode($"//head/meta[@property='{propertyOrName}']")
                       ?? doc.DocumentNode.SelectSingleNode($"//head/meta[@name='{propertyOrName}']");

            return node?.GetAttributeValue("content", null);
        }
    }
}
