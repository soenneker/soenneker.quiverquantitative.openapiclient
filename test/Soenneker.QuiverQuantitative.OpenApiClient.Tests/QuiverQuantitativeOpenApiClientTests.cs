using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.QuiverQuantitative.OpenApiClient.Tests;

public sealed class QuiverQuantitativeOpenApiClientTests
{
    [Test]
    public async Task EncodesCompactDatesAndPagination()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new QuiverQuantitativeOpenApiClient(adapter);
        var request = client.Beta.Bulk.Congresstrading.ToGetRequestInformation(config =>
        {
            config.QueryParameters.Date = "20261023";
            config.QueryParameters.PageSize = 25;
        });
        await Assert.That(request.URI.Host).IsEqualTo("api.quiverquant.com");
        await Assert.That(request.URI.Query).Contains("date=20261023");
        await Assert.That(request.URI.Query).Contains("page_size=25");
    }
}
