using AShop.Core.Interfaces;
using AShop.Infastructer.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AShop.Infastructer.Repositories
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly ApplicationDbContext dbContext;

		public ICategoryRepo CategoryRepo {  get;  }

		public IBrandRepo BrandRepo { get; }

		public UnitOfWork(ApplicationDbContext dbContext)
		{
			this.dbContext = dbContext;
			CategoryRepo = new CategoryRepo(dbContext);
			BrandRepo=new BransRepo(dbContext);
		}
	}
}
