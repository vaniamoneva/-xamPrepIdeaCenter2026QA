using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;
using ЕxamPrepIdeaCenter2026.DTO;

namespace IdeaCenterExamPrep2026
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:82";
        private const string Email = "pile123@pile.com";
        private const string Password = "pile123";

        private static RestClient client = null!;
        private static string? lastCreatedIdeaId;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            using var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
                email = Email,
                password = Password
            });

            RestResponse loginResponse = await loginClient.ExecuteAsync(loginRequest);

            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed");
            Assert.That(loginResponse.Content, Is.Not.Null.And.Not.Empty, "Authentication response data is null or empty");

            using JsonDocument document = JsonDocument.Parse(loginResponse.Content!);
            string? token = document.RootElement.GetProperty("accessToken").GetString();

            Assert.That(token, Is.Not.Null.And.Not.Empty, "Access token is null or empty");

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token!)
            });
        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateIdea_WithRequiredFields_ShouldSucceed()
        {
            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Test idea",
                Description = "Idea created by an automated test.",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data!.Msg, Is.EqualTo("Successfully created!"));
        }

        [Test, Order(2)]
        public async Task GetAllIdeas_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Idea/All", Method.Get);

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            using JsonDocument document = JsonDocument.Parse(response.Content!);
            JsonElement ideas = document.RootElement;

            Assert.That(ideas.ValueKind, Is.EqualTo(JsonValueKind.Array));
            Assert.That(ideas.GetArrayLength(), Is.GreaterThan(0));

            lastCreatedIdeaId = ideas[ideas.GetArrayLength() - 1].GetProperty("id").GetString();
            Assert.That(lastCreatedIdeaId, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(3)]
        public async Task EditLastCreatedIdea_ShouldSucceed()
        {
            var request = new RestRequest("/api/Idea/Edit", Method.Put);
            request.AddQueryParameter("ideaId", lastCreatedIdeaId!);
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Edited test idea",
                Description = "Idea edited by an automated test.",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data!.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(4)]
        public async Task DeleteEditedIdea_ShouldSucceed()
        {
            var request = new RestRequest("/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", lastCreatedIdeaId!);

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Content, Does.Contain("The idea is deleted!"));
        }

        [Test, Order(5)]
        public async Task CreateIdea_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(new IdeaDTO
            {
                Title = "",
                Description = "",
                Url = ""
            });

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        }

        [Test, Order(6)]
        public async Task EditNonExistingIdea_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Idea/Edit", Method.Put);
            request.AddQueryParameter("ideaId", "112233");
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Edited non-existing idea",
                Description = "This idea does not exist.",
                Url = ""
            });

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingIdea_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", "112233");

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }
    }
}
