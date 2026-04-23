using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Gamestore.Infrastructure.Mongo;

public static class MongoSerialization
{
    private static bool _configured;

    public static void Configure()
    {
        if (_configured)
        {
            return;
        }

        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        _configured = true;
    }
}