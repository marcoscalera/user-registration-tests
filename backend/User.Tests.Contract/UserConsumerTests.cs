using PactNet;
using PactNet.Matchers;
using Xunit;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;

namespace User.Tests.Contract;

public class UserConsumerTests
{
    private readonly IPactBuilderV4 _pactBuilder;

    public UserConsumerTests()
    {
        var pact = Pact.V4("FrontendAngular", "BackendUserApi", new PactConfig
        {
            PactDir = "../../../pacts",
            LogLevel = PactLogLevel.Information
        });

        _pactBuilder = pact.WithHttpInteractions();
    }

    [Fact]
    public async Task Deve_Gerar_Pact_Para_Criacao_De_Usuario()
    {
        _pactBuilder
            .UponReceiving("Uma requisicao valida para criar usuario")
                .Given("Nao existe usuario com este email")
                .WithRequest(HttpMethod.Post, "/users")
                .WithHeader("Content-Type", "application/json; charset=utf-8")
                .WithJsonBody(new 
                { 
                    name = "Marcos Pact", 
                    email = "pact@teste.com" 
                })
                
            .WillRespond()
            .WithStatus(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json; charset=utf-8")
                .WithJsonBody(new 
                { 
                    message = Match.Type("Usuário criado com sucesso")
                });

        await _pactBuilder.VerifyAsync(async ctx =>
        {
            using var client = new HttpClient { BaseAddress = ctx.MockServerUri };
            
            var content = new StringContent(
                JsonConvert.SerializeObject(new { name = "Marcos Pact", email = "pact@teste.com" }),
                Encoding.UTF8, 
                "application/json"
            );

            var response = await client.PostAsync("/users", content);
            
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        });
    }
}