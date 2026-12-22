
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace ConsumeRESTAPI
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response =
                    await client.GetAsync(
                    "https://jsonplaceholder.typicode.com/posts/1");

                if (response.IsSuccessStatusCode)
                {
                    string data =
                        await response.Content.ReadAsStringAsync();

                    Console.WriteLine("API Response:");
                    Console.WriteLine(data);
                }
                else
                {
                    Console.WriteLine("API request failed!");
                    Console.WriteLine(response.StatusCode);
                }
            }
        }
    }
}
