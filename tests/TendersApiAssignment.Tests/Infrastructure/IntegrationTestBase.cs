namespace TendersApiAssignment.Tests.Infrastructure;

[Collection("Tenders")]
public abstract class IntegrationTestBase(PostgresTestContainerFixture postgres) : IAsyncLifetime
{
    protected ApiWebApplicationFactory Factory { get; private set; } = null!;
    protected HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Factory = new ApiWebApplicationFactory(postgres.ConnectionString);
        Client = Factory.CreateClient();

        await DbSeeder.MigrateAndSeedAsync(Factory.Services);
    }

    public Task DisposeAsync()
    {
        Client.Dispose();
        Factory.Dispose();
        return Task.CompletedTask;
    }
}