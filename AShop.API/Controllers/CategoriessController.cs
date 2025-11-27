using AShop.Core.Dtos.Category;
using AShop.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AShop.API.Controllers
{
	[Route("[controller]")]
	[ApiController]
	public class CategoriessController : ControllerBase
	{
		private readonly IUnitOfWork unitOfWork;

		public CategoriessController(IUnitOfWork unitOfWork)
		{
			this.unitOfWork = unitOfWork;
		}
		[HttpPost("Add")]
		public async Task<IActionResult> Create(AddCategory request)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);

			}
			var result = await unitOfWork.CategoryRepo.Add(request);
			if (result == "Category added successfully.")
			{
				return Ok(result);
				//return CreatedAtAction(nameof(getOne),new {id});//برجع الاي دي من الريبو
			}
			return BadRequest(result);
		}
		[HttpGet("getAll")]
		public async Task<IActionResult> getAll()
		{
			var result = await unitOfWork.CategoryRepo.GetAll();
			if (result == null || !result.Any())
			{
				return NotFound("No Categories found .");
			}
			return Ok(result);
		}
		[HttpGet("getOne/{id}")]
		public async Task<IActionResult> getOne(int id, CancellationToken cancellationToken)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);

			}
			var result = await unitOfWork.CategoryRepo.GetById(id, cancellationToken);
			if (result is null)
			{
				return NotFound(new { message = $"Category with id = {id} not found." });
			}
			return Ok(result);
		}

		[HttpPatch("Update/{id}")]
		public async Task<IActionResult> update(int id, UpdateCategory request, CancellationToken cancellationToken)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);

			}
			var r = await unitOfWork.CategoryRepo.Update(id, request, cancellationToken);
			if (r == true)
			{
				return Ok(new { message ="Category updated succsessfully . " });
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
			var r = await unitOfWork.CategoryRepo.Delete(id, cancellationToken);
			if (r == true)
			{
				return NoContent();
			}
			return BadRequest(r);
		}
	
		[HttpPatch("toggleState/{id}")]
		public async Task<IActionResult> toggleState(int id, CancellationToken cancellationToken)
		{
			var r=await unitOfWork.CategoryRepo.ToggleStatus(id, cancellationToken);
			if (r == true) {
				return NoContent();
			}
			return BadRequest(r);
		}

	}
}
