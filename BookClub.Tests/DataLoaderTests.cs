using System.Text.Json;
using System.Text.Json.Nodes;
using BookClub;
using Xunit;

namespace KonyvKlub.Tests;

public class DataLoaderTests
{
    [Fact]
    public void Load_BookWithUnknownCategory_Throws()
    {
        var data = TestData.Create();
        var path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            var json = JsonNode.Parse(File.ReadAllText(path))!;
            json["books"]![0]!["categoryId"] = "CAT99";
            File.WriteAllText(path, json.ToJsonString());

            Assert.Throws<InvalidOperationException>(() => DataStore.Load(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_MoreConfirmedRegistrationsThanCapacity_Throws()
    {
        var data = TestData.Create();
        data.Events.Add(TestData.CreateEvent(capacity: 1));
        data.Registrations.AddRange(new[]
        {
            TestData.CreateRegistration("R1", "E1", "M1", "confirmed"),
            TestData.CreateRegistration("R2", "E1", "M2", "confirmed")
        });
        var path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));

            Assert.Throws<InvalidOperationException>(() => DataStore.Load(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
