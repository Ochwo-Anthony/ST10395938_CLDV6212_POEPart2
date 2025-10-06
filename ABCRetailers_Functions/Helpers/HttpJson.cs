using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker.Http;

namespace ABCRetailers_Functions.Helpers
{
    public static class HttpJson
    {
        private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        };

        // === READ BODY AS JSON ===
        public static async Task<T?> ReadAsync<T>(HttpRequestData req)
        {
            using var s = req.Body;
            return await JsonSerializer.DeserializeAsync<T>(s, _jsonOptions);
        }

        // === COMMON RESPONSES ===
        public static Task<HttpResponseData> Ok<T>(HttpRequestData req, T body)
            => WriteAsync(req, HttpStatusCode.OK, body);

        public static Task<HttpResponseData> Created<T>(HttpRequestData req, T body)
            => WriteAsync(req, HttpStatusCode.Created, body);

        public static Task<HttpResponseData> Bad(HttpRequestData req, string message)
            => TextAsync(req, HttpStatusCode.BadRequest, message);

        public static Task<HttpResponseData> NotFound(HttpRequestData req, string message = "Not Found")
            => TextAsync(req, HttpStatusCode.NotFound, message);

        public static Task<HttpResponseData> NoContent(HttpRequestData req)
        {
            var res = req.CreateResponse(HttpStatusCode.NoContent);
            return Task.FromResult(res);
        }

        // === TEXT RESPONSES ===
        public static async Task<HttpResponseData> TextAsync(HttpRequestData req, HttpStatusCode code, string message)
        {
            var res = req.CreateResponse(code);
            res.Headers.Add("Content-Type", "text/plain; charset=utf-8");
            await res.WriteStringAsync(message, Encoding.UTF8); // ✅ Async version
            return res;
        }

        // === JSON RESPONSES ===
        private static async Task<HttpResponseData> WriteAsync<T>(HttpRequestData req, HttpStatusCode code, T body)
        {
            var res = req.CreateResponse(code);
            res.Headers.Add("Content-Type", "application/json; charset=utf-8");
            var json = JsonSerializer.Serialize(body, _jsonOptions);
            await res.WriteStringAsync(json, Encoding.UTF8); // ✅ Async version
            return res;
        }
    }
}
