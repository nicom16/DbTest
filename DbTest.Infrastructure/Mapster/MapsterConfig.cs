using Mapster;

namespace DbTest.Infrastructure.Mapster;

public static class MapsterConfig
{
    public static TypeAdapterConfig DefaultAdapterConfig()
    {
        var config = new TypeAdapterConfig();
        
        config.Default.EnableNonPublicMembers(true);
        config.Default.AddDestinationTransform(DestinationTransform.EmptyCollectionIfNull);
        config.Scan(typeof(MapsterConfig).Assembly);
        
        return TypeAdapterConfig.GlobalSettings;
    }
}