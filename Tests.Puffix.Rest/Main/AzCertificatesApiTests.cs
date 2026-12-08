using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using Puffix.IoC;
using Puffix.IoC.Configuration;
using Puffix.Rest;
using System.Net;
using System.Text;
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

    //[Test] // > Sample method, only for local use
    public async Task Test()
    {
        // NOTE: To run the update website certificate reference, the Service Principal / User must have the following roles:
        // - **Website Contributor** on the Resource Group containing the Website (it won't work if it is scoped to the WebSite only)
        // - **KeyVault Contributor** on the KeyVault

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
                    HttpMethod.Get,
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
            IAzCertificatesApiQueryInformation azCertificatesQueryInformation = azCertificatesHttpRepository.BuildQuery(
                    azCertificatesApiToken,
                    HttpMethod.Get,
                    IAzCertificatesApiQueryInformation.EmptyHeaders,
                    MANAGEMENT_URI,
                    certificatesQueryPath,
                    IAzCertificatesApiQueryInformation.EmptyQueryParameters,
                    emptyContent
                );
            AzWebSiteCertificateReferenceCollection certificateCollectionResult =
                await azCertificatesHttpRepository.HttpJsonAsync<AzWebSiteCertificateReferenceCollection>(azCertificatesQueryInformation);

            Assert.Multiple(() =>
            {
                Assert.That(certificateCollectionResult, Is.Not.Null);
                Assert.That(certificateCollectionResult.Collection, Is.Not.Null);
                Assert.That(certificateCollectionResult.Collection.Count(), Is.EqualTo(10));

                foreach (AzWebSiteCertificateReference certificateResult in certificateCollectionResult.Collection)
                {
                    Assert.That(certificateResult, Is.Not.Null);
                    Assert.That(certificateResult.Id, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Name, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Type, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Location, Is.Not.Null.And.Not.Empty);

                    Assert.That(certificateResult.Properties, Is.Not.Null);
                    Assert.That(certificateResult.Properties.KeyVaultId, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Properties.KeyVaultSecretName, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Properties.KeyVaultSecretStatus, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Properties.Name, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Properties.ResourceGroup, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Properties.Thumbprint, Is.Not.Null.And.Not.Empty);
                    Assert.That(certificateResult.Properties.WebSpace, Is.Not.Null.And.Not.Empty);
                }
            });

            foreach (AzWebSiteCertificateReference certificateReference in certificateCollectionResult.Collection)
            {
                AzWebSiteCertificateReferenceUpdateQuery azWebSiteCertificateReferenceUpdateQuery = AzWebSiteCertificateReferenceUpdateQuery.CreateNew(certificateReference);

                string updateCertificateReferenceQueryPath = $"{azCertficatesApiSubscriptionId}/resourceGroups/{certificateReference.Properties.ResourceGroup}/providers/Microsoft.Web/certificates/{certificateReference.Name}?api-version=2024-11-01";
                IAzCertificatesApiQueryInformation updateCertificateReferenceQuery = azCertificatesHttpRepository.BuildQuery(
                        azCertificatesApiToken,
                        HttpMethod.Put,
                        IAzCertificatesApiQueryInformation.EmptyHeaders,
                        MANAGEMENT_URI,
                        updateCertificateReferenceQueryPath,
                        IAzCertificatesApiQueryInformation.EmptyQueryParameters,
                        JsonQueryContent.CreateNew(azWebSiteCertificateReferenceUpdateQuery)
                    );

                AzWebSiteCertificateReference updateCertificateReferenceResult = await azCertificatesHttpRepository.HttpJsonAsync<AzWebSiteCertificateReference>(updateCertificateReferenceQuery);
               
                Assert.Multiple(() =>
                {
                    Assert.That(updateCertificateReferenceResult, Is.Not.Null);
                    Assert.That(updateCertificateReferenceResult.Id, Is.Not.Null.And.Not.Empty);
                    Assert.That(updateCertificateReferenceResult.Name, Is.Not.Null.And.Not.Empty);
                    Assert.That(updateCertificateReferenceResult.Type, Is.Not.Null.And.Not.Empty);
                    Assert.That(updateCertificateReferenceResult.Location, Is.Not.Null.And.Not.Empty);

                    Assert.That(updateCertificateReferenceResult.Properties, Is.Not.Null);
                    Assert.That(updateCertificateReferenceResult.Properties.KeyVaultId, Is.Not.Null.And.Not.Empty);
                    Assert.That(updateCertificateReferenceResult.Properties.KeyVaultSecretName, Is.Not.Null.And.Not.Empty);
                    Assert.That(updateCertificateReferenceResult.Properties.KeyVaultSecretStatus, Is.Not.Null);
                    Assert.That(updateCertificateReferenceResult.Properties.Name, Is.Not.Null.And.Not.Empty);
                    Assert.That(updateCertificateReferenceResult.Properties.ResourceGroup, Is.Not.Null.And.Not.Empty);
                    Assert.That(updateCertificateReferenceResult.Properties.Thumbprint, Is.Not.Null.And.Not.Empty);
                    Assert.That(updateCertificateReferenceResult.Properties.WebSpace, Is.Not.Null.And.Not.Empty);
                });
            }
        }
        catch (Exception error)
        {
            Assert.Fail($"Error while testing {nameof(Test)}: {error.Message}");
        }
    }

    [Test] // > Sample method, only for local use
    public async Task UnitTest()
    {
        try
        {
            AzAccessToken actualAzAccessToken = await GetAzTokenUnitTest();

            AzWebSiteCertificateReferenceCollection actualAzWebSiteCertificateReferenceCollection =
                await GetWebSiteCertificateReferenceCollection(actualAzAccessToken);

            foreach (AzWebSiteCertificateReference actualCertificateReference in actualAzWebSiteCertificateReferenceCollection.Collection)
            {
                await UpdateWebSiteCertificateReference(actualAzAccessToken, actualCertificateReference);
            }
        }
        catch (Exception error)
        {
            Assert.Fail($"Error while testing {nameof(Test)}: {error.Message}");
        }
    }

    private async Task<AzAccessToken> GetAzTokenUnitTest()
    {
        const string RESOURCE_URI = "https://management.azure.com";
        string azCertficatesApiGetTokenUri = "https://login.microsoftonline.com/az-tenant-id/oauth2/token";

        BuildGetAzTokenMocks(container, out IAzTokensApiToken token, out Mock<IHttpClientFactory> httpClientFactoryMock, out IAzTokensApiHttpRepository httpRepository);

        // Register HTTP Calls
        using HttpContent expectedHttpContent = new StringContent(azTokensSampleResponse ?? string.Empty, Encoding.UTF8, "application/json");

        Mock<HttpMessageHandler> mockHttpMessageHandlerMock = new Mock<HttpMessageHandler>();
        mockHttpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = expectedHttpContent
            });

        using HttpClient httpClient = new HttpClient(mockHttpMessageHandlerMock.Object);

        httpClientFactoryMock.Setup(httpClientFactory => httpClientFactory.CreateClient(It.IsAny<string>()))
            .Returns(httpClient);


        // Test
        IQueryContent azTokensQueryContent = FormQueryContent.CreateNew(new Dictionary<string, string>()
            {
                { "grant_type", "client_credentials" },
                { "client_id",  "azCertficatesApiApplicationId" },
                { "client_secret", "azCertficatesApiSecret" },
                { "resource", RESOURCE_URI }
            });

        IAzTokensApiQueryInformation azTokensQueryInformation = httpRepository.BuildQuery(
                token,
                HttpMethod.Get,
                IAzTokensApiQueryInformation.EmptyHeaders,
                azCertficatesApiGetTokenUri,
                string.Empty, IAzTokensApiQueryInformation.EmptyQueryParameters,
                azTokensQueryContent
            );

        AzAccessToken actualResult = await httpRepository.HttpJsonAsync<AzAccessToken>(azTokensQueryInformation);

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

        long notBefore = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        actualResult.NotBefore = notBefore.ToString();
        actualResult.ExpiresOn = (notBefore + long.Parse(actualResult.ExpiresIn)).ToString();

        return actualResult;
    }

    private static void BuildGetAzTokenMocks(IIoCContainer container,
        out IAzTokensApiToken token,
        out Mock<IHttpClientFactory> httpClientFactoryMock,
        out IAzTokensApiHttpRepository httpRepository
    )
    {
        // Create authentication token.
        token = container.Resolve<IAzTokensApiToken>();

        // Build HTTP repository and HTTP client factory mock
        httpClientFactoryMock = new Mock<IHttpClientFactory>(MockBehavior.Strict);

        httpRepository = container.Resolve<IAzTokensApiHttpRepository>
        (
            IoCNamedParameter.CreateNew("httpClientFactory", httpClientFactoryMock.Object)
        );
    }

    private async Task<AzWebSiteCertificateReferenceCollection> GetWebSiteCertificateReferenceCollection(AzAccessToken azAccessToken)
    {
        const string MANAGEMENT_URI = "https://management.azure.com/subscriptions";

        BuildtWebSiteCertificateReferenceManagementMocks(container, azAccessToken,
            out IAzCertificatesApiToken token,
            out Mock<IHttpClientFactory> httpClientFactoryMock,
            out IAzCertificatesApiHttpRepository httpRepository
        );

        // Register HTTP Calls
        using HttpContent expectedHttpContent = new StringContent(getWebSiteCertificateReferenceCollectionSampleResponse ?? string.Empty, Encoding.UTF8, "application/json");

        Mock<HttpMessageHandler> mockHttpMessageHandlerMock = new Mock<HttpMessageHandler>();
        mockHttpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = expectedHttpContent
            });

        using HttpClient httpClient = new HttpClient(mockHttpMessageHandlerMock.Object);

        httpClientFactoryMock.Setup(httpClientFactory => httpClientFactory.CreateClient(It.IsAny<string>()))
            .Returns(httpClient);


        // Test
        IQueryContent emptyContent = EmptyContent.CreateNew();

        string certificatesQueryPath = "az-sub-id/providers/Microsoft.Web/certificates?api-version=2024-11-01";
        IAzCertificatesApiQueryInformation azCertificatesQueryInformation = httpRepository.BuildQuery(
                token,
                HttpMethod.Get,
                IAzCertificatesApiQueryInformation.EmptyHeaders,
                MANAGEMENT_URI,
                certificatesQueryPath,
                IAzCertificatesApiQueryInformation.EmptyQueryParameters,
                emptyContent
            );

        AzWebSiteCertificateReferenceCollection certificateCollectionResult =
            await httpRepository.HttpJsonAsync<AzWebSiteCertificateReferenceCollection>(azCertificatesQueryInformation);

        Assert.Multiple(() =>
        {
            Assert.That(certificateCollectionResult, Is.Not.Null);
            Assert.That(certificateCollectionResult.Collection, Is.Not.Null);
            Assert.That(certificateCollectionResult.Collection.Count(), Is.EqualTo(3));

            foreach (AzWebSiteCertificateReference certificateResult in certificateCollectionResult.Collection)
            {
                Assert.That(certificateResult, Is.Not.Null);
                Assert.That(certificateResult.Id, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Name, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Type, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Location, Is.Not.Null.And.Not.Empty);

                Assert.That(certificateResult.Properties, Is.Not.Null);
                Assert.That(certificateResult.Properties.KeyVaultId, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Properties.KeyVaultSecretName, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Properties.KeyVaultSecretStatus, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Properties.Name, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Properties.ResourceGroup, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Properties.Thumbprint, Is.Not.Null.And.Not.Empty);
                Assert.That(certificateResult.Properties.WebSpace, Is.Not.Null.And.Not.Empty);
            }
        });

        return certificateCollectionResult;
    }

    private async Task UpdateWebSiteCertificateReference(AzAccessToken azAccessToken, AzWebSiteCertificateReference certificateReference)
    {
        const string MANAGEMENT_URI = "https://management.azure.com/subscriptions";

        BuildtWebSiteCertificateReferenceManagementMocks(container, azAccessToken,
            out IAzCertificatesApiToken token,
            out Mock<IHttpClientFactory> httpClientFactoryMock,
            out IAzCertificatesApiHttpRepository httpRepository
        );

        // Register HTTP Calls
        using HttpContent expectedHttpContent = new StringContent(updateWebSiteCertificateReferenceSampleResponse ?? string.Empty, Encoding.UTF8, "application/json");

        Mock<HttpMessageHandler> mockHttpMessageHandlerMock = new Mock<HttpMessageHandler>();
        mockHttpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = expectedHttpContent
            });

        using HttpClient httpClient = new HttpClient(mockHttpMessageHandlerMock.Object);

        httpClientFactoryMock.Setup(httpClientFactory => httpClientFactory.CreateClient(It.IsAny<string>()))
            .Returns(httpClient);


        // Test
        AzWebSiteCertificateReferenceUpdateQuery azWebSiteCertificateReferenceUpdateQuery = AzWebSiteCertificateReferenceUpdateQuery.CreateNew(certificateReference);
        IQueryContent emptyContent =                JsonQueryContent.CreateNew(azWebSiteCertificateReferenceUpdateQuery);

        string updateCertificateReferenceQueryPath = $"az-sub-id/resourceGroups/{certificateReference.Properties.ResourceGroup}/providers/Microsoft.Web/certificates/{certificateReference.Name}?api-version=2024-11-01";
        IAzCertificatesApiQueryInformation updateCertificateReferenceQuery = httpRepository.BuildQuery(
                token,
                HttpMethod.Put,
                IAzCertificatesApiQueryInformation.EmptyHeaders,
                MANAGEMENT_URI,
                updateCertificateReferenceQueryPath,
                IAzCertificatesApiQueryInformation.EmptyQueryParameters,
                emptyContent
            );

        AzWebSiteCertificateReference updateCertificateReferenceResult = await httpRepository.HttpJsonAsync<AzWebSiteCertificateReference>(updateCertificateReferenceQuery);

        Assert.Multiple(() =>
        {
            Assert.That(updateCertificateReferenceResult, Is.Not.Null);
            Assert.That(updateCertificateReferenceResult.Id, Is.Not.Null.And.Not.Empty);
            Assert.That(updateCertificateReferenceResult.Name, Is.Not.Null.And.Not.Empty);
            Assert.That(updateCertificateReferenceResult.Type, Is.Not.Null.And.Not.Empty);
            Assert.That(updateCertificateReferenceResult.Location, Is.Not.Null.And.Not.Empty);

            Assert.That(updateCertificateReferenceResult.Properties, Is.Not.Null);
            Assert.That(updateCertificateReferenceResult.Properties.KeyVaultId, Is.Not.Null.And.Not.Empty);
            Assert.That(updateCertificateReferenceResult.Properties.KeyVaultSecretName, Is.Not.Null.And.Not.Empty);
            Assert.That(updateCertificateReferenceResult.Properties.KeyVaultSecretStatus, Is.Not.Null);
            Assert.That(updateCertificateReferenceResult.Properties.Name, Is.Not.Null.And.Not.Empty);
            Assert.That(updateCertificateReferenceResult.Properties.ResourceGroup, Is.Not.Null.And.Not.Empty);
            Assert.That(updateCertificateReferenceResult.Properties.Thumbprint, Is.Not.Null.And.Not.Empty);
            Assert.That(updateCertificateReferenceResult.Properties.WebSpace, Is.Not.Null.And.Not.Empty);
        });
    }

    private static void BuildtWebSiteCertificateReferenceManagementMocks(IIoCContainer container, AzAccessToken azAccessToken,
        out IAzCertificatesApiToken token,
        out Mock<IHttpClientFactory> httpClientFactoryMock,
        out IAzCertificatesApiHttpRepository httpRepository
    )
    {
        // Create authentication token.
        token = container.Resolve<IAzCertificatesApiToken>();
        token.SetToken(azAccessToken);

        // Build HTTP repository and HTTP client factory mock
        httpClientFactoryMock = new Mock<IHttpClientFactory>(MockBehavior.Strict);

        httpRepository = container.Resolve<IAzCertificatesApiHttpRepository>
        (
            IoCNamedParameter.CreateNew("httpClientFactory", httpClientFactoryMock.Object)
        );
    }

    private const string azTokensSampleResponse = """
        {
          "token_type": "Bearer",
          "expires_in": "3599",
          "ext_expires_in": "3599",
          "expires_on": "1796756339",
          "not_before": "1796752439",
          "resource": "https://management.azure.com",
          "access_token": "bearer-token-value"
        }
        """;

    private const string getWebSiteCertificateReferenceCollectionSampleResponse = """
                {
          "value": [
            {
              "id": "/subscriptions/az-sub-id/resourceGroups/az-rg-name/providers/Microsoft.Web/certificates/cert-1-name",
              "name": "cert-1-name",
              "type": "Microsoft.Web/certificates",
              "location": "France Central",
              "properties": {
                "password": null,
                "friendlyName": null,
                "subjectName": null,
                "hostNames": null,
                "pfxBlob": null,
                "siteName": null,
                "selfLink": null,
                "issuer": null,
                "thumbprint": "thumprint-cert-1-name",
                "valid": null,
                "toDelete": null,
                "cerBlob": null,
                "publicKeyHash": null,
                "hostingEnvironment": null,
                "hostingEnvironmentProfile": null,
                "keyVaultId": "/subscriptions/az-sub-id/resourceGroups/az-rg-name/providers/Microsoft.KeyVault/vaults/az-kv-name",
                "keyVaultSecretName": "kv-cert-1-name",
                "keyVaultSecretStatus": "Succeeded",
                "webSpace": "az-rg-name-FranceCentralwebspace-Linux",
                "name": "az-kv-name-kv-cert-1-name",
                "serverFarmId": null,
                "tags": null,
                "resourceGroup": "az-rg-name"
              }
            },
            {
              "id": "/subscriptions/az-sub-id/resourceGroups/az-rg-name/providers/Microsoft.Web/certificates/cert-2-name",
              "name": "cert-2-name",
              "type": "Microsoft.Web/certificates",
              "location": "France Central",
              "properties": {
                "password": null,
                "friendlyName": null,
                "subjectName": null,
                "hostNames": null,
                "pfxBlob": null,
                "siteName": null,
                "selfLink": null,
                "issuer": null,
                "expirationDate": "2026-12-01T00:00:00",
                "thumbprint": "thumprint-cert-2-name",
                "valid": null,
                "toDelete": null,
                "cerBlob": null,
                "publicKeyHash": null,
                "hostingEnvironment": null,
                "hostingEnvironmentProfile": null,
                "keyVaultId": "/subscriptions/az-sub-id/resourcegroups/az-rg-name/providers/microsoft.keyvault/vaults/az-kv-name",
                "keyVaultSecretName": "kv-cert-2-name",
                "keyVaultSecretStatus": "Succeeded",
                "webSpace": "az-rg-name-FranceCentralwebspace-Linux",
                "name": "az-kv-name-kv-cert-2-name",
                "serverFarmId": null,
                "tags": null,
                "resourceGroup": "az-rg-name"
              }
            },
            {
              "id": "/subscriptions/az-sub-id/resourceGroups/az-rg-name/providers/Microsoft.Web/certificates/cert-3-name",
              "name": "cert-3-name",
              "type": "Microsoft.Web/certificates",
              "location": "France Central",
              "properties": {
                "password": null,
                "friendlyName": null,
                "subjectName": null,
                "hostNames": null,
                "pfxBlob": null,
                "siteName": null,
                "selfLink": null,
                "issuer": null,
                "thumbprint": "thumprint-cert-3-name",
                "valid": null,
                "toDelete": null,
                "cerBlob": null,
                "publicKeyHash": null,
                "hostingEnvironment": null,
                "hostingEnvironmentProfile": null,
                "keyVaultId": "/subscriptions/az-sub-id/resourcegroups/az-rg-name/providers/microsoft.keyvault/vaults/az-kv-name",
                "keyVaultSecretName": "kv-cert-3-name",
                "keyVaultSecretStatus": "Succeeded",
                "webSpace": "az-rg-name-FranceCentralwebspace-Linux",
                "name": "az-kv-name-kv-cert-3-name",
                "serverFarmId": null,
                "tags": null,
                "resourceGroup": "az-rg-name"
              }
            }
          ]
        }
        """;

    private const string updateWebSiteCertificateReferenceSampleResponse = """
        {
            "id": "/subscriptions/az-sub-id/resourceGroups/az-rg-name/providers/Microsoft.Web/certificates/cert-N-name",
              "name": "cert-N-name",
              "type": "Microsoft.Web/certificates",
              "location": "France Central",
              "properties": {
                "password": null,
                "friendlyName": "",
                "subjectName": "cert-N-name",
                "hostNames": [
                    "cert-N-name"
                ],
                "pfxBlob": null,
                "siteName": null,
                "selfLink": null,
                "issuer": "ISSUER",
                "issueDate": "2026-12-01T00:00:00+00:00",
                "expirationDate": "2027-12-01T00:00:00+00:00",
                "thumbprint": "thumprint-cert-N-name",
                "valid": null,
                "toDelete": null,
                "cerBlob": null,
                "publicKeyHash": null,
                "hostingEnvironment": null,
                "hostingEnvironmentProfile": null,
                "keyVaultId": "/subscriptions/az-sub-id/resourcegroups/az-rg-name/providers/microsoft.keyvault/vaults/az-kv-name",
                "keyVaultSecretName": "kv-cert-3-name",
                "keyVaultSecretStatus": "Succeeded",
                "webSpace": "az-rg-name-FranceCentralwebspace-Linux",
                "name": "az-kv-name-kv-cert-3-name",
                "serverFarmId": null,
                "tags": null,
                "resourceGroup": "az-rg-name"
            }
        }
        """;
}