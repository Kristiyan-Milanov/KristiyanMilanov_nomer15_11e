using Recepts.Data;
using Recepts.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recepts.Controllers
{
	public class UserController
	{



		private readonly MyContext context;

        public UserController( MyContext _context)
        {
			context = _context;
        }

        public List<User> GetAll()
		{

			return context.Users.ToList();

		}

		public void Add(User user)
		{
			context.Users.Add(user);
			context.SaveChanges();
		}

		public void Update(User newUser)
		{
			var currentUser = context.Users.Find(newUser.Id);


			if(currentUser != null) { 
				context.Entry(currentUser).CurrentValues.SetValues(newUser);
				context.SaveChanges();
				}
			
		}

		public void Delete( int id)
		{
			var user = context.Users.Find(id);

			if(user  != null)
			{
				context.Users.Remove(user);
				context.SaveChanges();
			}
		}

	}
}
