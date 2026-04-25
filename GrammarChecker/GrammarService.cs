using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting;

namespace GrammarChecker
{
    internal class GrammarService
    {
        internal static async Task<List<GrammarError>> Check(string originalText)
        {
            using (var client = new HttpClient())
            {
                var payload = new { text = originalText };
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var errors = new List<GrammarError>();

                var response = await client.PostAsync("http://localhost:5000/check", content);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    dynamic data = JsonConvert.DeserializeObject(result);
                    foreach (var error in data.errors)
                    {
                        errors.Add(JsonConvert.DeserializeObject<GrammarError>(error.ToString()));
                    }
                    return errors;
                }
            }
            return new List<GrammarError>();
        }
    }
}