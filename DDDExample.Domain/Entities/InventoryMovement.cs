using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DDDExample.Domain.Entities
{
    public class InventoryMovement
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string ProductId { get; set; }
        public int Quantity { get; set; }     // positivo o negativo
        public string MovementType { get; set; } // "ADD" o "REMOVE"
        public DateTime Date { get; set; }
    }
}
