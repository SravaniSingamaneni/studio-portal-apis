using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace studio_portal_apis.Infrastructure.Entities
{
    public class UserLoginHistoryEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("userId")]
        public string? UserId { get; set; }
        [BsonElement("email")]
        public string? Email { get; set; }
        [BsonElement("loginTime")]
        public DateTime LoginTime { get; set; }
        [BsonElement("logoutTime")]
        public DateTime? LogoutTime { get; set; }
        [BsonElement("status")]
        public string? Status { get; set; }
        [BsonElement("tokenExpiresAt")]
        public DateTime TokenExpiresAt { get; set; }
    }
}
