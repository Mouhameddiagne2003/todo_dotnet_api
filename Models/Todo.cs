using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace todo.Models;

public class Todo
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("title")]
    public string Title { get; set; } = null!;

    [BsonElement("isComplete")]
    public bool IsComplete { get; set; }

    [BsonElement("createdBy")]
    public string? CreatedBy { get; set; }
}