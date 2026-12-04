using Microsoft.Extensions.Configuration;
using Puffix.IoC.Configuration;
using Puffix.Rest;
using Tests.Puffix.Rest.Infra;
using Tests.Puffix.Rest.Infra.AzCertificates;
using Tests.Puffix.Rest.Infra.AzCertificates.AzTokens;
using Tests.Puffix.Rest.Infra.AzCertificates.AzTokens.Models;
using Tests.Puffix.Rest.Infra.AzCertificates.Models;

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

            IAzTokensApiToken token = container.Resolve<IAzTokensApiToken>();
            IAzTokensApiHttpRepository azTokensHttpRepository = container.Resolve<IAzTokensApiHttpRepository>();

            IQueryContent azTokensQueryContent = FormQueryContent.CreateNew(new Dictionary<string, string>()
            {
                { "grant_type", "client_credentials" },
                { "client_id",  container.Configuration["azCertficatesApiApplicationId"] ?? string.Empty },
                { "client_secret", container.Configuration["azCertficatesApiSecret"] ?? string.Empty },
                { "resource", RESOURCE_URI }
            });

            IAzTokensApiQueryInformation azTokensQueryInformation = azTokensHttpRepository.BuildQuery(
                    token,
                    HttpMethod.Post,
                    IAzTokensApiQueryInformation.EmptyHeaders,
                    azCertficatesApiGetTokenUri,
                    string.Empty, IAzTokensApiQueryInformation.EmptyQueryParameters,
                    azTokensQueryContent
                );
            AzAccessToken actualResult = await azTokensHttpRepository.HttpJsonAsync<AzAccessToken>(azTokensQueryInformation);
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

            IAzCertificatesApiToken azCertificatesApiToken = container.Resolve<IAzCertificatesApiToken>();
            azCertificatesApiToken.SetToken(actualResult);

            IQueryContent emptyContent = EmptyContent.CreateNew();

            IAzCertificatesApiHttpRepository azCertificatesHttpRepository = container.Resolve<IAzCertificatesApiHttpRepository>();

            const string MANAGEMENT_URI = "https://management.azure.com/subscriptions";
            string azCertficatesApiSubscriptionId = container.Configuration[nameof(azCertficatesApiSubscriptionId)] ?? string.Empty;
            string certificatesQueryPath = $"{azCertficatesApiSubscriptionId}/providers/Microsoft.Web/certificates?api-version=2024-11-01";
            IAzCertificatesApiQueryInformation azCertificatesQueryInformation = azCertificatesHttpRepository.BuildQuery(azCertificatesApiToken, HttpMethod.Get, IAzCertificatesApiQueryInformation.EmptyHeaders, MANAGEMENT_URI, certificatesQueryPath, IAzCertificatesApiQueryInformation.EmptyQueryParameters, emptyContent);

            AzWebSiteCertificateReferenceCollection certificateCollectionResult =
                await azCertificatesHttpRepository.HttpJsonAsync<AzWebSiteCertificateReferenceCollection>(azCertificatesQueryInformation);

            // TODO add tests
            Assert.Multiple(() =>
            {
                Assert.That(certificateCollectionResult, Is.Not.Null);
                Assert.That(certificateCollectionResult.Collection, Is.Not.Null);
                Assert.That(certificateCollectionResult.Collection.Count(), Is.EqualTo(10));

                foreach (AzWebSiteCertificateReference certificateResult in certificateCollectionResult.Collection)
                {
                    Assert.That(certificateResult, Is.Not.Null);

                    Assert.That(certificateResult.Properties, Is.Not.Null);
                }
            });

            // TODO last call
        }
        catch (Exception error)
        {
            Assert.Fail($"Error while testing {nameof(Test)}: {error.Message}");
        }
    }
}
