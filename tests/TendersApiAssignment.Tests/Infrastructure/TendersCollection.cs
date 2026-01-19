namespace TendersApiAssignment.Tests.Infrastructure;

[CollectionDefinition("Tenders")]
public class TendersCollection : ICollectionFixture<PostgresTestContainerFixture>
{
}