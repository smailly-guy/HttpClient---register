using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        var user = new
        {
            email = "itstep@reqres.in",
            password = "student"
        };

        await RegisterUserAsync("https://reqres.in/api/register", user);// замініть на свій URL реєстрації API
    }

    static async Task RegisterUserAsync(string url, object user)
    {
        using var client = new HttpClient();

        try
        {
            string json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);

            string body = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine(" Реєстрація успішна!");
                Console.WriteLine($"Відповідь: {body}");
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                Console.WriteLine($" Помилка реєстрації (400): {body}");
            }
            else
            {
                Console.WriteLine($" Отримано код {(int)response.StatusCode} ({response.StatusCode})");
                Console.WriteLine($"Відповідь: {body}");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"HTTP-помилка: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Несподівана помилка: {ex.Message}");
        }
    }
}

