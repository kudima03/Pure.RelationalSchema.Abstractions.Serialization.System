using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ColumnType;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;
using Pure.RelationalSchema.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests;

using Column = RelationalSchema.Column.Column;
using Schema = RelationalSchema.Schema.Schema;

public sealed record EndpointTests
{
    private readonly JsonSerializerOptions _options = Samples.WithConverters(
        new JsonSerializerOptions(JsonSerializerDefaults.Web)
    );

    private static async Task<string> Get(string path)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        _ = builder.Logging.ClearProviders();
        _ = builder.WebHost.UseSetting(
            WebHostDefaults.ServerUrlsKey,
            "http://127.0.0.1:0"
        );
        _ = builder.Services.ConfigureHttpJsonOptions(x =>
            Samples.WithConverters(x.SerializerOptions)
        );

        await using WebApplication app = builder.Build();

        _ = app.MapGet("/schema", ISchema () => Samples.Schema());
        _ = app.MapGet("/concrete-schema", Schema () => Samples.Schema());
        _ = app.MapGet("/object-schema", object () => Samples.Schema());
        _ = app.MapGet("/ok-schema", () => Results.Ok(Samples.Schema()));
        _ = app.MapGet("/task-schema", async Task<ISchema> () =>
        {
            await Task.Yield();
            return Samples.Schema();
        });
        _ = app.MapGet("/column", IColumn () => Samples.Column());
        _ = app.MapGet("/concrete-column", Column () => Samples.Column());
        _ = app.MapGet("/foreign-column", IColumn () =>
            new FakeColumn(new String("id"), new UuidColumnType(), new String("note"))
        );
        _ = app.MapGet("/column-type", IColumnType () => new UuidColumnType());
        _ = app.MapGet("/concrete-column-type", UuidColumnType () =>
            new UuidColumnType()
        );

        await app.StartAsync();

        using HttpClient client = new() { BaseAddress = new Uri(app.Urls.First()) };

        return await client.GetStringAsync(path);
    }

    [Theory]
    [InlineData("/schema")]
    [InlineData("/concrete-schema")]
    [InlineData("/object-schema")]
    [InlineData("/ok-schema")]
    [InlineData("/task-schema")]
    public async Task ReturnsSchema(string path)
    {
        Assert.Equal(
            JsonSerializer.Serialize<ISchema>(Samples.Schema(), _options),
            await Get(path)
        );
    }

    [Theory]
    [InlineData("/column")]
    [InlineData("/concrete-column")]
    [InlineData("/foreign-column")]
    public async Task ReturnsColumn(string path)
    {
        Assert.Equal(
            JsonSerializer.Serialize<IColumn>(Samples.Column(), _options),
            await Get(path)
        );
    }

    [Theory]
    [InlineData("/column-type")]
    [InlineData("/concrete-column-type")]
    public async Task ReturnsColumnType(string path)
    {
        Assert.Equal("\"uuid\"", await Get(path));
    }
}
