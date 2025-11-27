using AShop.Core.Dtos.Brand;
using AShop.Core.Dtos.Category;
using AShop.Core.Interfaces;
using AShop.Infastructer.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace AShop.API.Controllers
{
	[Route("[controller]")]
	[ApiController]
	public class BrandsController : ControllerBase
	{
		private readonly IUnitOfWork unitOfWork;

		public BrandsController(IUnitOfWork unitOfWork)
		{
			this.unitOfWork = unitOfWork;
		}
		[HttpGet("GetAll")]
		public async Task<IActionResult> getAll(CancellationToken cancellationToken)
		{
			IEnumerable<BrandResponse> result = await unitOfWork.BrandRepo.GetAll<BrandResponse>(cancellationToken);

			if (result == null)
				return NoContent();

			// إذا تريد ترجمة الـ IEnumerable فارغ إلى 204:
			if (!result.Any())
				return NoContent();

			return Ok(result);
		}

		[HttpPost("Add")]
		public async Task<IActionResult> Create(BrandRequest request,CancellationToken cancellationToken)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);

			}
			var result = await unitOfWork.BrandRepo.Add(request, cancellationToken);
			if (result>0)
			{
				return Ok(result);
				//return CreatedAtAction(nameof(getOne),new {id});//برجع الاي دي من الريبو
			}
			return BadRequest(result);
		}

		[HttpGet("getOne/{id}")]
		public async Task<IActionResult> getOne(int id, CancellationToken cancellationToken)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);

			}
			var result = await unitOfWork.BrandRepo.GetById<BrandResponse>(id, cancellationToken);
			if (result is null)
			{
				return NotFound(new { message = $"Category with id = {id} not found." });
			}
			return Ok(result);
		}

		[HttpPatch("Update/{id}")]
		public async Task<IActionResult> update(int id, BrandRequest request, CancellationToken cancellationToken)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);

			}
			var r = await unitOfWork.BrandRepo.Update(id, request, cancellationToken);
			if (r == true)
			{
				return Ok(new { message = "Brand updated succsessfully . " });
			}
			return BadRequest(r);

		}

		[HttpDelete("Delete/{id}")]
		public async Task<IActionResult> delete(int id, CancellationToken cancellationToken)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);

			}
			var r = await unitOfWork.BrandRepo.Delete(id, cancellationToken);
			if (r == true)
			{
				return NoContent();
			}
			return BadRequest(r);
		}

		[HttpPatch("toggleState/{id}")]
		public async Task<IActionResult> toggleState(int id, CancellationToken cancellationToken)
		{
			var r = await unitOfWork.BrandRepo.ToggleStatus(id, cancellationToken);
			if (r == true)
			{
				return NoContent();
			}
			return BadRequest(r);
		}



	}
}
