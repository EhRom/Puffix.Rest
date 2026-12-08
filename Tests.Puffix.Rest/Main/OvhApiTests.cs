using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using Puffix.IoC;
using Puffix.IoC.Configuration;
using Puffix.Rest;
using System.Net;
using System.Text;
using Tests.Puffix.Rest.Infra;
using Tests.Puffix.Rest.Infra.Ovh;

namespace Tests.Puffix.Rest.Main;

public class OvhApiTests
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
    public async Task GetPrfileTest()
    {
        const string baseUri = "https://eu.api.ovh.com/1.0";
        const string authenticationUriPath = "auth/time";
        const string accountUriPath = "me";
        const string logsUriPath = "me/api/logs/self";

        try
        {
            IOvhApiToken token = container.Resolve<IOvhApiToken>();
            IOvhApiHttpRepository httpRepository = container.Resolve<IOvhApiHttpRepository>();

            IQueryContent queryContent = EmptyContent.CreateNew();
            
            IOvhApiQueryInformation authQueryInformation = httpRepository.BuildQuery(HttpMethod.Get, IOvhApiQueryInformation.EmptyHeaders, baseUri, authenticationUriPath, IOvhApiQueryInformation.EmptyQueryParameters, queryContent);
            string referenceUnixTime = await httpRepository.HttpAsync(authQueryInformation);
            token.SetReferenceUnixTime(referenceUnixTime);

            IOvhApiQueryInformation queryInformation = httpRepository.BuildQuery(token, HttpMethod.Get, IOvhApiQueryInformation.EmptyHeaders, baseUri, accountUriPath, IOvhApiQueryInformation.EmptyQueryParameters, queryContent);
            string result = await httpRepository.HttpAsync(queryInformation);

            IOvhApiQueryInformation queryInformationBis = httpRepository.BuildQuery(token, HttpMethod.Get, IOvhApiQueryInformation.EmptyHeaders, baseUri, logsUriPath, IOvhApiQueryInformation.EmptyQueryParameters, queryContent);
            long[] resultBis = await httpRepository.HttpJsonAsync<long[]>(queryInformationBis);

            string logUriPath = resultBis.Any() ? $"{logsUriPath}/{resultBis.First()}" : logsUriPath;
            IOvhApiQueryInformation queryInformationTer = httpRepository.BuildQuery(token, HttpMethod.Get, IOvhApiQueryInformation.EmptyHeaders, baseUri, logUriPath, IOvhApiQueryInformation.EmptyQueryParameters, queryContent);
            string resultTer = await httpRepository.HttpAsync(queryInformationTer);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result, Is.Not.Empty);

                Assert.That(resultBis, Is.Not.Null);
                Assert.That(resultBis.Count(), Is.GreaterThan(0));

                Assert.That(resultTer, Is.Not.Null);
                Assert.That(resultTer, Is.Not.Empty);
            });
        }
        catch (Exception error)
        {
            Assert.Fail(error.Message);
        }
    }

    [Test]
    public async Task UnitTest()
    {
        const string baseUri = "https://eu.api.ovh.com/1.0";
        const string logsUriPath = "me/api/logs/self";
        try
        {
            BuildMocks(container, out IOvhApiToken token, out Mock<IHttpClientFactory> httpClientFactoryMock, out IOvhApiHttpRepository httpRepository);

            // Register HTTP Calls
            using HttpContent expectedHttpContent = new StringContent(sampleResponse ?? string.Empty, Encoding.UTF8, "application/json");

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
            IQueryContent queryContent = EmptyContent.CreateNew();
            IOvhApiQueryInformation queryInformation = httpRepository.BuildQuery(token, HttpMethod.Get, IOvhApiQueryInformation.EmptyHeaders, baseUri, logsUriPath, IOvhApiQueryInformation.EmptyQueryParameters, queryContent);

            long[] actualResult = await httpRepository.HttpJsonAsync<long[]>(queryInformation);

            // Check calls
            httpClientFactoryMock.Verify(httpClientFactory => httpClientFactory.CreateClient(It.IsAny<string>()), Times.Once());
            mockHttpMessageHandlerMock.Protected().Verify(
                "SendAsync",
                Times.Between(0, 1, Moq.Range.Inclusive),
                ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get && req.RequestUri!.AbsoluteUri.Equals($"{baseUri}/{logsUriPath}")),
                ItExpr.IsAny<CancellationToken>()
            );

            // Check result
            Assert.Multiple(() =>
            {
                Assert.That(actualResult, Is.Not.Null);
                Assert.That(actualResult, Is.Not.Empty);
                Assert.That(actualResult, Is.EqualTo(expextedResponse));
            });
        }
        catch (Exception error)
        {
            Assert.Fail($"Error while testing {nameof(UnitTest)}: {error.Message}");
        }
    }

    [Test]
    public async Task UnitTestWithError()
    {
        const string baseUri = "https://eu.api.ovh.com/1.0";
        const string logsUriPath = "me/api/logs/self";
        try
        {
            BuildMocks(container, out IOvhApiToken token, out Mock<IHttpClientFactory> httpClientFactoryMock, out IOvhApiHttpRepository httpRepository);

            // Register HTTP Calls
            using HttpContent expectedHttpContent = new StringContent(sampleErrorResponse, Encoding.UTF8, "text/plain");

            Mock<HttpMessageHandler> mockHttpMessageHandlerMock = new Mock<HttpMessageHandler>();
            mockHttpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                    Content = expectedHttpContent
                });

            using HttpClient httpClient = new HttpClient(mockHttpMessageHandlerMock.Object);

            httpClientFactoryMock.Setup(httpClientFactory => httpClientFactory.CreateClient(It.IsAny<string>()))
                .Returns(httpClient);

            Exception? caughtError = null;

            // Test
            IQueryContent queryContent = EmptyContent.CreateNew();
            IOvhApiQueryInformation queryInformation = httpRepository.BuildQuery(token, HttpMethod.Get, IOvhApiQueryInformation.EmptyHeaders, baseUri, logsUriPath, IOvhApiQueryInformation.EmptyQueryParameters, queryContent);
            try
            {
                await httpRepository.HttpJsonAsync<long[]>(queryInformation);

                Assert.Fail("An error was expected");
            }
            catch (Exception error)
            {
                caughtError = error;
            }

            // Check calls
            httpClientFactoryMock.Verify(httpClientFactory => httpClientFactory.CreateClient(It.IsAny<string>()), Times.Once());
            mockHttpMessageHandlerMock.Protected().Verify(
                "SendAsync",
                Times.Between(0, 1, Moq.Range.Inclusive),
                ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get && req.RequestUri!.AbsoluteUri.Equals($"{baseUri}/{logsUriPath}")),
                ItExpr.IsAny<CancellationToken>()
            );

            // Check result
            Assert.Multiple(() =>
            {
                Assert.That(caughtError, Is.Not.Null);
                Assert.That(caughtError!.Message, Is.EqualTo(expectedErrorResponse));
            });
        }
        catch (Exception error)
        {
            Assert.Fail($"Error while testing {nameof(UnitTest)}: {error.Message}");
        }
    }

    private static void BuildMocks(IIoCContainer container,
        out IOvhApiToken token,
        out Mock<IHttpClientFactory> httpClientFactoryMock,
        out IOvhApiHttpRepository httpRepository
    )
    {
        // Create authentication token.
        token = container.Resolve<IOvhApiToken>();

        // Build HTTP repository and HTTP client factory mock
        httpClientFactoryMock = new Mock<IHttpClientFactory>(MockBehavior.Strict);

        httpRepository = container.Resolve<IOvhApiHttpRepository>
        (
            IoCNamedParameter.CreateNew("httpClientFactory", httpClientFactoryMock.Object)
        );
    }

    private const string sampleResponse = @"[1,2,3,4,5]";
    private static readonly long[] expextedResponse = [1, 2, 3, 4, 5];

    private const string sampleErrorResponse = "Invalid key";
    private const string expectedErrorResponse = "Error Unauthorized: Unauthorized >> Invalid key";
}
