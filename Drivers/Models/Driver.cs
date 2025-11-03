using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Drivers.Models
{
	public class Driver
	{
		[BsonId]
		[BsonRepresentation(BsonType.ObjectId)]
		public string? Id { get; set; }

		[BsonElement("name")]
		public string DriverName { get; set; }=string.Empty;
		public int Number { get; set; }
		public string Team { get; set; }=string.Empty;
	}
}
