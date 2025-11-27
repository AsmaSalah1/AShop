using AShop.Infastructer.Data;
using AShop.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AShop.Core.Dtos.Category;
using Mapster;
using AShop.Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AShop.Infastructer.Repositories
{
	public class CategoryRepo:ICategoryRepo

	{
		private readonly ApplicationDbContext dbContext;
	//private readonly ILogger<CategoryRepo> logger;

		public CategoryRepo(ApplicationDbContext dbContext)
		{
			this.dbContext = dbContext;
			//this.logger = logger;
		}

		public async Task<string> Add(AddCategory request, CancellationToken cancellationToken = default)
		{
			var c = request.Adapt<Category>();
			await dbContext.AddAsync(c, cancellationToken);
		
			var saved = await dbContext.SaveChangesAsync(cancellationToken);


			return saved > 0 ? "Category added successfully." : "Failed to add Category.";
		}
		public async Task<IEnumerable<GetCategory>> GetAll(CancellationToken cancellationToken = default)
		{
			var c =await dbContext.Categories.AsNoTracking().ToListAsync(cancellationToken);
			
			if (c == null )
			{
				return Enumerable.Empty<GetCategory>();
			}
			var response = c.Adapt<IEnumerable<GetCategory>>();
			
			return response;
			

		}
		public async Task<GetCategory> GetById(int id , CancellationToken cancellationToken = default)
		{
			var c =await dbContext.Categories.FindAsync(id,cancellationToken);

			if (c == null)
			{
				return null;
			}
			var response = c.Adapt<GetCategory>();
			

			return response;
			

		}

		public async Task<bool> Update(int id,UpdateCategory request, CancellationToken cancellationToken = default)
		{
			var c = await dbContext.Categories.FindAsync(id, cancellationToken);

			if (c == null)
			{
				return false;
			}

         c.Name=request.Name;
			await dbContext.SaveChangesAsync(cancellationToken);

			return true;
		}

		public async Task<bool> Delete(int id ,CancellationToken cancellationToken = default)
		{
			var c = await dbContext.Categories.FindAsync(id, cancellationToken);

			if (c == null)
			{
				return false;
			}

			try
			{
				dbContext.Categories.Remove(c);
				await dbContext.SaveChangesAsync(cancellationToken);
				return true;
			}
			catch (Exception ex)
			{
				// هنا يمكن تسجيل الخطأ أو إعادة throw حسب سياستك
				//logger?.LogError(ex, "Error deleting category");
				return false;
			}
		}

		public async Task<bool> ToggleStatus(int id, CancellationToken cancellationToken = default)
		{
			var category = await dbContext.Categories.FindAsync(id, cancellationToken);
			if (category == null)
			{
				return false;  
			}

			if (category.Status == Status.Active)
			{
				category.Status = Status.InActive;
			}
			else
			{
				category.Status = Status.Active;
			}

			await dbContext.SaveChangesAsync(cancellationToken);
			return true;
		}

	}
}
