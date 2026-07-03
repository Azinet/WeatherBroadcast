using Microsoft.EntityFrameworkCore;
using WeatherBroadcast.Domain.Entities;
using WeatherBroadcast.Infrastructure;

namespace UnitTest;

public class DataBaseTest
{
    private WeatherBroadcastDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<WeatherBroadcastDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase")
            .Options;

        return new WeatherBroadcastDbContext(options);
    }

    [Fact]
    public async Task CanStoreAndRetrieveJsonData()
    {
        var context = GetInMemoryDbContext();
        const string jsonContent = "{\"latitude\":52.52}";

        context.WeatherData.Add(new WeatherData { JsonFile = jsonContent });
        await context.SaveChangesAsync();

        var retrievedJson = await context.WeatherData
            .OrderByDescending(x => x.Id)
            .Select(x => x.JsonFile)
            .FirstOrDefaultAsync();

        Assert.NotNull(retrievedJson);
        Assert.Equal(jsonContent, retrievedJson);
    }
}
