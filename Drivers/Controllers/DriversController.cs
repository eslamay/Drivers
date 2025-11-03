using Drivers.Models;
using Drivers.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Drivers.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class DriversController : ControllerBase
	{
		private readonly DriverService driverService;

		public DriversController(DriverService driverService)
		{
			this.driverService = driverService;
		}

		[HttpGet]
		public async Task<IActionResult> Get()
		{
			var drivers = await driverService.GetAllAsync();
			return Ok(drivers);
		}		
		[HttpGet("{id:length(24)}")]
		public async Task<IActionResult> GetDrivers(string id)
		{
			var driver = await driverService.GetAsync(id);
		
			return Ok(driver);
		}

		[HttpPost]
		public async Task<IActionResult> Create(Driver driver)
		{
			await driverService.CreateAsync(driver);
			return CreatedAtAction(nameof(Get), new { id = driver.Id }, driver);
		}

		[HttpPut("{id:length(24)}")]
		public async Task<IActionResult> Update(string id, Driver driverIn)
		{
			var driver = await driverService.GetAsync(id);
			if (driver == null)
			{
				return NotFound();
			}

			driverIn.Id = driver.Id;
			await driverService.UpdateAsync(id, driverIn);
			return NoContent();

		}

		[HttpDelete("{id:length(24)}")]
		public async Task<IActionResult> Delete(string id)
		{
			var driver = await driverService.GetAsync(id);
			if (driver == null)
			{
				return NotFound();
			}
			await driverService.RemoveAsync(id);
			return NoContent();
		}
	}
}
