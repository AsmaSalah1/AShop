using AShop.Core.Dtos.Brand;
using AShop.Core.Interfaces;
using AShop.Core.Model;
using AShop.Infastructer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AShop.Infastructer.Repositories
{
	public class BransRepo :GenaricRepo<BrandRequest,BrandResponse,Brand> , IBrandRepo
	{
		public BransRepo(ApplicationDbContext dbContext):base(dbContext)
		{

		}
	}
}
