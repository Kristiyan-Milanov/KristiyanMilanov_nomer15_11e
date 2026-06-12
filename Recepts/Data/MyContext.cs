using Microsoft.EntityFrameworkCore;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recepts.Data.Model;

namespace Recepts.Data
{
	public class MyContext : DbContext
	{

		public DbSet<User> Users { get; set; }

		public DbSet<Recept> Recepts { get; set; }

		public DbSet<Categories> Categories { get; set; }

		public MyContext()
		{

		}

		public MyContext(DbContextOptions options) : base(options) 
		{



		}


		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
			{
				optionsBuilder.UseSqlServer(Configuration.Config);
			}
		}

        

    }
}
