using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace DisasterMgmtSystem.Models
{
    public class Disaster
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Title { get; set; }             // Optional if used elsewhere
        public string Type { get; set; }              // ✅ Required
        public string Location { get; set; }
         public string LocationName { get; set; }          // ✅ Required
        public string Description { get; set; }       // ✅ Required
        public string Status { get; set; }            // ✅ Required
        public DateTime ReportedAt { get; set; }    // ✅ Required
        public string ImagePath { get; set; }         // ✅ Required
        public string SubmittedBy { get; set; }       // ✅ Required
    }
}
