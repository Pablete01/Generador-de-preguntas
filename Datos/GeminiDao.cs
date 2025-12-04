using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Instrumentation;
using System.Net.Http;
using System.Net.Mime;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Entidades;


namespace Datos
{
    public class GeminiApi
    {
        private readonly string apiKey = "TU_API";
        private readonly HttpClient client;

        public GeminiApi()
        {
            client = new HttpClient();
        }

        public async Task<string> SubirArchivoAsync(byte[] archivoButes, string nombreArchivo)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/files:upload?key={apiKey}";
            var content = new MultipartFormDataContent(); 
            var fileContent = new ByteArrayContent(archivoButes);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");

            content.Add(fileContent, "file", nombreArchivo);

            var response = await client.PostAsync(url, content);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GenerarContenidoAsync(string fileUri, string instrucciones)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-turbo:generateContent?key={apiKey}";
            var body = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new {fileData = new { fileUri = fileUri, mimeType = "application/pdf" } },
                            new {text = instrucciones }
                        }
                    }
                }
            };
            return await HttpPostJson(url, body);
        }

        private async Task<string> HttpPostJson(string url, object body)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            return await response.Content.ReadAsStringAsync();
        }

    }
}
