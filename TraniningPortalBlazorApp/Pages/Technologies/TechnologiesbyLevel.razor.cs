using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TraniningPortalBlazorApp.Models;
namespace TraniningPortalBlazorApp.Pages.Technologies
{
    public partial class TechnologiesbyLevel
    {
        List<Technology> technologies;
        [Parameter]
        public string Level { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TechAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            technologies = await client.GetFromJsonAsync<List<Technology>>($"Bylevel/{Level}");
        }
    }
}
