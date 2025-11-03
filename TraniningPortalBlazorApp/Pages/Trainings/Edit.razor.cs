using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TraniningPortalBlazorApp.Models;

namespace TraniningPortalBlazorApp.Pages.Trainings
{
    public partial class Edit
    {
        public List<Technology> TechnologyList { get; set; } = new();
        public List<Trainer> TrainerList { get; set; } = new();
        public Training training { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        [Inject]
        public NavigationManager Navigation { get; set; }
        [Parameter]
        public int TId { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainingAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            TechnologyList = await client.GetFromJsonAsync<List<Technology>>("http://localhost:5076/api/technology/");
            TrainerList = await client.GetFromJsonAsync<List<Trainer>>("http://localhost:5225/api/trainer/");
            training = await client.GetFromJsonAsync<Training>($"{TId}");
        }
        protected async Task UpdateTraining()
        {
            await client.PutAsJsonAsync<Training>($"{TId}", training);
            Navigation.NavigateTo("/trainings");
        }

    }
}
