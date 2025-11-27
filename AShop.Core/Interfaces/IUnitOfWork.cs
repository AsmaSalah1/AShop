using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AShop.Core.Interfaces
{
	public interface IUnitOfWork
	{
		ICategoryRepo CategoryRepo { get; }
		IBrandRepo BrandRepo { get; }
	}
}
