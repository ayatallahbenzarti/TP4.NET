using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AspCoreFirstApp.Models;

[BsonIgnoreExtraElements]
public class MovieReview
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("movieId")]
    public int MovieId { get; set; }

    [BsonElement("rating")]
    public int Rating { get; set; }

    [BsonElement("comment")]
    public string? Comment { get; set; }
}