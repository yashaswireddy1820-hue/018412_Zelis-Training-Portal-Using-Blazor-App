using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TraniningPortalBlazorApp.Models;

namespace TraniningPortalBlazorApp.Pages.Trainings
{
    public partial class TraineeDelete
    {
        [Parameter]
        public int TId { get; set; }
        [Parameter]
        public int eid { get; set; }
        public Trainee trainee { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        [Inject]
        public NavigationManager Navigation { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TraineeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainee = await client.GetFromJsonAsync<Trainee>($"{TId}/{eid}");
        }
        protected async Task DeleteTrainee()
        {
            await client.DeleteAsync($"{TId}/{eid}");
            Navigation.NavigateTo($"traineeindex/{TId}");
        }

    }
}
