using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace studio_portal_apis.Infrastructure.Entities
{
    public class UsersEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("fullName")]
        public string? FullName { get; set; }
        [BsonElement("email")]
        public string? Email { get; set; }
        [BsonElement("passwordHash")]
        public string? PasswordHash { get; set; }
        [BsonElement("confirmPasswordHash")]
        public string? ConfirmPasswordHash { get; set; }
        [BsonElement("createdDate")]
        public DateTime CreatedDate { get; set; }
    }
}
