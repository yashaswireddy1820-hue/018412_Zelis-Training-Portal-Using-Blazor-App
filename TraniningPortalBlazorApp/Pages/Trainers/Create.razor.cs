using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using TraniningPortalBlazorApp.Models;

namespace TraniningPortalBlazorApp.Pages.Trainers
{
    [Authorize]
    public partial class Create
    {
        public Trainer trainer { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public NavigationManager NavManager { get; set; }
        [Inject]
        public ISession Session { get; set; }
        [Inject]
        public IJSRuntime JSRuntime { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrnrAPI");
            trainer = new Trainer();
        }
        private async Task SaveTrainer()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            await client.PostAsJsonAsync<Trainer>("", trainer);
            NavManager.NavigateTo("/trainers");

        }
    }
}
