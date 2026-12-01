using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeamPulse.Models;

public class Ticket
{
    //TODO add validation tags
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("Title")]
    public string Title { get; set; } = null!;

    [BsonElement("Description")]
    public string Description { get; set; } = null!;
    
    [BsonElement("Points")]
    public int Points { get; set; } = 0;

    [BsonElement("Comments")]
    public List<string> Comments { get; set; } = [];
    
    [BsonElement("Author")]
    public string Author { get; set; } = null!;

    [BsonElement("Status")]
    public Status Status { get; set; } = Status.ToDo;
}

public enum Status
{
    BackLog,
    ToDo,
    InProgress,
    Review,
    Completed
}