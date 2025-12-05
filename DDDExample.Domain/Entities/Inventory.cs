using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace DDDExample.Domain.Entities
{
    public class Inventory
    {
      [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("ProductId")]
        [BsonRepresentation(BsonType.String)]
        public Guid ProductId { get; set; }

        [BsonElement("Quantity")]
        public int Quantity { get; set; }
    }
}
