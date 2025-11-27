using AShop.Core.Dtos.Category;
using AShop.Core.Interfaces;
using AShop.Core.Model;
using AShop.Infastructer.Data;
using Azure.Core;
using Azure;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AShop.Infastructer.Repositories
{
	public class GenaricRepo<TRequest, TResponse, T> : IGenaricRepo<TRequest, TResponse, T> where T : BaseModel
	{
		private readonly ApplicationDbContext dbContext;

		public GenaricRepo(ApplicationDbContext dbContext)
		{
			this.dbContext = dbContext;
		}
		public async Task<int> Add(TRequest request, CancellationToken cancellationToken = default)
		{
			var entity = request.Adapt<T>();   // تحويل الطلب إلى Entity

			entity.CreatedAt = DateTime.UtcNow;
			if (entity.Status == 0)
				entity.Status = Status.Active;

			await dbContext.Set<T>().AddAsync(entity, cancellationToken);
			var saved = await dbContext.SaveChangesAsync(cancellationToken);

			return saved > 0 ? entity.Id : 0;
		}


		public async Task<IEnumerable<TRespons>> GetAll<TRespons>(CancellationToken cancellationToken = default)
{
    var entities = await dbContext.Set<T>()
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    return entities.Adapt<IEnumerable<TRespons>>();
}

		

		public async Task<TRespons> GetById<TRespons>(int id, CancellationToken cancellationToken = default)
		{
			var c = await dbContext.Set<T>().FindAsync(id, cancellationToken);

			if (c == null)
			{
				return default; 
			}
			var response = c.Adapt<TRespons>();


			return response;
		}

		

		public async Task<bool> Update(int id, TRequest request, CancellationToken cancellationToken = default)
		{
			var entity = await dbContext.Set<T>().FindAsync(id, cancellationToken);

			if (entity == null)
			{
				return false;
			}

			request.Adapt(entity);          
			//هذا السطر يعلّم EF Core إن الكائن entity تم تعديله ويجب حفظه.
			dbContext.Entry(entity).State = EntityState.Modified;

			await dbContext.SaveChangesAsync(cancellationToken);

			return true;
		}

		public async Task<bool> ToggleStatus(int id, CancellationToken cancellationToken = default)
		{
			var entity = await dbContext.Set<T>().FindAsync(id, cancellationToken);
			if (entity == null)
			{
				return false;
			}


			entity.Status = entity.Status == Status.Active ? Status.InActive : Status.Active;

			await dbContext.SaveChangesAsync(cancellationToken);
			return true;
		}
		public async Task<bool> Delete(int id, CancellationToken cancellationToken = default)
		{
			var c = await dbContext.Set<T>().FindAsync(id, cancellationToken);

			if (c == null)
			{
				return default;
			}

			try
			{
				dbContext.Set<T>().Remove(c);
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
	}
}
