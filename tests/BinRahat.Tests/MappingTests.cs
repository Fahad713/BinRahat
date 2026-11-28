using AutoMapper;
using BinRahat.Web.Mapping;
using Microsoft.Extensions.Logging.Abstractions;

namespace BinRahat.Tests;

public class MappingTests
{
    [Fact]
    public void All_AutoMapper_profiles_are_valid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddMaps(typeof(CategoryProfile).Assembly), NullLoggerFactory.Instance);
        config.AssertConfigurationIsValid();
    }
}
