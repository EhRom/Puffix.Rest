using Microsoft.Extensions.Configuration;
using Puffix.IoC.Configuration;
using Puffix.Rest;
using System.Reflection.PortableExecutable;
using Tests.Puffix.Rest.Infra;
using Tests.Puffix.Rest.Infra.AzCertificates.AzToken;
using Tests.Puffix.Rest.Infra.AzMaps;
using static System.Net.WebRequestMethods;

namespace Tests.Puffix.Rest.Main;

public class AzCertificatesApiTests
{
    private IIoCContainerWithConfiguration container;

    [SetUp]
    public void Setup()
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appSettings.local.json", optional: true, reloadOnChange: true)
            .Build();

        container = IoCContainer.CreateNew(configuration);
    }

    [Test] // > Sample method, only for local use
    public async Task Test()
    {
        try
        {
            const string RESOURCE_URI = "https://management.azure.com";
            string azCertficatesApiGetTokenUri = container.Configuration[nameof(azCertficatesApiGetTokenUri)] ?? string.Empty;

            IAzTokenApiToken token = container.Resolve<IAzTokenApiToken>();
            IAzTokenApiHttpRepository httpRepository = container.Resolve<IAzTokenApiHttpRepository>();

            IQueryContent queryContent = FormQueryContent.CreateNew(new Dictionary<string, string>()
            {
                { "grant_type", "client_credentials" },
                { "client_id",  container.Configuration["azCertficatesApiApplicationId"] ?? string.Empty },
                { "client_secret", container.Configuration["azCertficatesApiSecret"] ?? string.Empty },
                { "resource", RESOURCE_URI }
            });

            IAzTokenApiQueryInformation queryInformation = httpRepository.BuildQuery(token, HttpMethod.Get, IAzTokenApiQueryInformation.EmptyHeaders, azCertficatesApiGetTokenUri, string.Empty, IAzTokenApiQueryInformation.EmptyQueryParameters, queryContent);
            AzAccessToken actualResult = await httpRepository.HttpJsonAsync<AzAccessToken>(queryInformation);
            Assert.Multiple(() =>
            {
                Assert.That(actualResult, Is.Not.Null);
                Assert.That(actualResult.TokenType, Is.Not.Null.And.Not.Empty);
                Assert.That(actualResult.ExpiresIn, Is.Not.Null.And.Not.Empty);
                Assert.That(actualResult.ExpiresOn, Is.Not.Null.And.Not.Empty);
                Assert.That(actualResult.NotBefore, Is.Not.Null.And.Not.Empty);
                Assert.That(actualResult.Resource, Is.EqualTo(RESOURCE_URI));

                Assert.That(actualResult.AccessToken, Is.Not.Null.And.Not.Empty);
            });

            // TODO call management API

        }
        catch (Exception error)
        {
            Assert.Fail($"Error while testing {nameof(Test)}: {error.Message}");
        }
    }
}
