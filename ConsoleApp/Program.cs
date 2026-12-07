using System.Net.Http.Json;

// Пример консольного клиента, который обращается к WebAPI по HTTP
using var client = new HttpClient { BaseAddress = new Uri("http://localhost:5293/") };

Console.WriteLine("Запрос списка авторов через Web API...");
var authors = await client.GetFromJsonAsync<List<AuthorDto>>("api/authors");

if (authors is not null)
{
    foreach (var a in authors)
        Console.WriteLine($"{a.Id}: {a.Name} ({a.Country})");
}

record AuthorDto(int Id, string Name, string Country);
