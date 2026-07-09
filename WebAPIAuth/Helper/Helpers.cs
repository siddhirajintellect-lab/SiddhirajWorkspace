using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace WebAPIAuth.Helper
{
    public class Helpers
    {
        public static async Task<string> ReadRequestBody(HttpRequest request)
        {
            request.EnableBuffering();

            request.Body.Position = 0;

            using var reader = new StreamReader(
                request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();

            request.Body.Position = 0;

            return body;
        }

        public static async Task<string> ReadResponseBody(HttpResponse response)
        {
            response.Body.Position = 0;

            using var reader = new StreamReader(
                response.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true);

            var text = await reader.ReadToEndAsync();

            response.Body.Position = 0;

            return text;
        }

        public static string FormatJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return string.Empty;

            try
            {
                using var document = JsonDocument.Parse(json);

                return JsonSerializer.Serialize(
                    document.RootElement,
                    new JsonSerializerOptions
                    {
                        WriteIndented = false
                    });
            }
            catch
            {
                return json;
            }
        }



        public static string MaskSensitiveData(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return json;

            try
            {
                JsonNode? node = JsonNode.Parse(json);

                if (node != null)
                    MaskNode(node);

                return node?.ToJsonString() ?? json;
            }
            catch
            {
                return json;
            }
        }

    private static void MaskNode(JsonNode node)
    {
        if (node is JsonObject obj)
        {
            foreach (var property in obj.ToList())
            {
                if (property.Value == null)
                    continue;

                switch (property.Key.ToLower())
                {
                    case "password":
                    case "confirmpassword":
                    case "token":
                    case "accesstoken":
                    case "refreshtoken":
                    case "authorization":
                    case "otp":
                    case "secret":
                    case "apikey":
                    case "cvv":
                    case "cardnumber":
                        obj[property.Key] = "********";
                        break;

                    default:
                        MaskNode(property.Value);
                        break;
                }
            }
        }
        else if (node is JsonArray array)
        {
            foreach (var item in array)
            {
                if (item != null)
                    MaskNode(item);
            }
        }
    }

}
}
