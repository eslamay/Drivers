using Drivers.Configuration;
using Drivers.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Drivers.Services
{
	public class DriverService
	{
		private readonly IMongoCollection<Driver> _driversCollection;

		public DriverService(IOptions<DatabaseSettings> databaseSettings)
		{
			var mongoClient = new MongoClient(databaseSettings.Value.ConnectionString);
			var mongoDatabase = mongoClient.GetDatabase(databaseSettings.Value.DatabaseName);
			_driversCollection = mongoDatabase.GetCollection<Driver>(databaseSettings.Value.CollectionName);
		}

		public async Task<List<Driver>> GetAllAsync()
		{
		   return await _driversCollection.Find(_ => true).ToListAsync();
		}

		public async Task<Driver?> GetAsync(string id)
		{
			return await _driversCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
		}

		public async Task CreateAsync(Driver driver)
		{
			await _driversCollection.InsertOneAsync(driver);
		}

		public async Task UpdateAsync(string id, Driver driver)
		{
			await _driversCollection.ReplaceOneAsync(x => x.Id == id, driver);
		}

		public async Task RemoveAsync(string id)
		{
			await _driversCollection.DeleteOneAsync(x => x.Id == id);
		}
	}
}
