using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TraniningPortalBlazorApp.Models;

namespace TraniningPortalBlazorApp.Pages.Trainings
{
    public partial class TraineeEdit
    {
        public Trainee trainee { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        [Inject]
        public NavigationManager Navigation { get; set; }
        [Parameter]
        public int TId { get; set; }
        [Parameter]
        public int EId { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TraineeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainee = await client.GetFromJsonAsync<Trainee>($"{TId}/{EId}");
        }
        protected async Task UpdateTrainee()
        {
            await client.PutAsJsonAsync<Trainee>($"{TId}/{EId}", trainee);
            Navigation.NavigateTo($"traineeindex/{TId}");
        }

    }
}
