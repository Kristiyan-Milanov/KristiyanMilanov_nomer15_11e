using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recepts.Data.Model
{
	public class Categories
	{
		[Key]
		public int Id { get; set; }

		[Required, MaxLength(20)]
		public string Name { get; set; }

		public List<Recept> recepts { get; set; } = new List<Recept>();

	}
}
