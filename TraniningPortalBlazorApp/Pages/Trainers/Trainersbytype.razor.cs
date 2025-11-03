using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TraniningPortalBlazorApp.Models;

namespace TraniningPortalBlazorApp.Pages.Trainers
{
    public partial class Trainersbytype
    {
        List<Trainer> trainers;
        [Parameter]
        public string Type { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrnrAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainers = await client.GetFromJsonAsync<List<Trainer>>($"Bytype/{Type}");
        }
    }
}
