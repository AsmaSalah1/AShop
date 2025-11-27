using AShop.Core.Dtos.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AShop.Core.Interfaces
{
	public interface ICategoryRepo
	{
		Task<string> Add(AddCategory request, CancellationToken cancellationToken = default);
		Task<IEnumerable<GetCategory>> GetAll(CancellationToken cancellationToken = default);
	    Task<GetCategory> GetById(int id, CancellationToken cancellationToken = default);
	    Task<bool> Update(int id, UpdateCategory request, CancellationToken cancellationToken = default);

		Task<bool> Delete(int id, CancellationToken cancellationToken = default);

		Task<bool> ToggleStatus(int id, CancellationToken cancellationToken = default);


	}
}
