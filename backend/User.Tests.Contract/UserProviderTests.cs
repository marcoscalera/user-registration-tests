using Xunit;
using Xunit.Abstractions;
using PactNet.Infrastructure.Outputters;
using PactNet.Verifier; 

namespace User.Tests.Contract;

public class UserProviderTests
{
    private readonly ITestOutputHelper _output;

    public UserProviderTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Deve_Honrar_O_Contrato_Com_Frontend()
    {
        var config = new PactVerifierConfig
        {
            Outputters = new List<IOutput>
            {
                new XUnitOutput(_output)
            }
        };

        string pactPath = Path.Combine(Directory.GetCurrentDirectory(), "../../../pacts/FrontendAngular-BackendUserApi.json");

        IPactVerifier pactVerifier = new PactVerifier("BackendUserApi", config);

        pactVerifier
            .WithHttpEndpoint(new Uri("http://localhost:5085")) 
            .WithFileSource(new FileInfo(pactPath))
            .Verify();
    }
}

public class XUnitOutput : IOutput
{
    private readonly ITestOutputHelper _output;
    public XUnitOutput(ITestOutputHelper output) { _output = output; }
    public void WriteLine(string line) { _output.WriteLine(line); }
}