using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TraniningPortalBlazorApp.Models;

namespace TraniningPortalBlazorApp.Pages.Trainings
{
    public partial class GetTrainingsByTechnology
    {
        [Parameter]
        public int TId { get; set; }
        List<Training> Trainings;
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainingAPI");
            await GetAllTrainings();
        }
        private async Task GetAllTrainings()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Trainings = await client.GetFromJsonAsync<List<Training>>($"ByTechnology/{TId}");
        }

    }
}
