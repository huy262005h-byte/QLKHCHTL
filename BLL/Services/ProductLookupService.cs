using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace BLL.Services
{
    public class ProductLookupInfo
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public bool Found { get; set; }
    }

    public class ProductLookupService
    {
        private const string ApiUrl = "https://world.openfoodfacts.org/api/v2/product/{0}.json";

        public async Task<ProductLookupInfo> LookupBarcodeAsync(string barcode)
        {
            var result = new ProductLookupInfo { Found = false };

            if (string.IsNullOrWhiteSpace(barcode)) return result;

            try
            {
                using (var client = new HttpClient())
                {
                    // User-Agent is required by Open Food Facts
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("QLKH/1.0 (huyle@example.com)");

                    string url = string.Format(ApiUrl, barcode);
                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var data = JObject.Parse(json);

                        if (data["status"]?.Value<int>() == 1)
                        {
                            var product = data["product"];
                            if (product != null)
                            {
                                result.Found = true;
                                result.Name = product["product_name"]?.ToString();
                                result.ImageUrl = product["image_url"]?.ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Log error or ignore
            }

            return result;
        }
    }
}
