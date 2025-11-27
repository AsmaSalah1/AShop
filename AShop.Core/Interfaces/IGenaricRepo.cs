using AShop.Core.Dtos.Category;
using AShop.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AShop.Core.Interfaces
{
	public interface IGenaricRepo<TRequest,TResponse,T> where T :  BaseModel
	{
		Task<int> Add(TRequest request, CancellationToken cancellationToken = default);
		Task<IEnumerable<TDto>> GetAll<TDto>(CancellationToken cancellationToken = default);
		Task<TDTO> GetById<TDTO>(int id, CancellationToken cancellationToken = default);
		Task<bool> Update(int id, TRequest request, CancellationToken cancellationToken = default);
		Task<bool> Delete(int id, CancellationToken cancellationToken = default);

		Task<bool> ToggleStatus(int id, CancellationToken cancellationToken = default);

	}
}
