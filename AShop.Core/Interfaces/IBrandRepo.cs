using AShop.Core.Dtos.Brand;
using AShop.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AShop.Core.Interfaces
{
	public interface IBrandRepo:IGenaricRepo<BrandRequest, BrandResponse, Brand>
	{
	}
}
