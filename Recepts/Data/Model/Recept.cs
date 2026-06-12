using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recepts.Data.Model
{
	public class Recept
	{
		[Key]
		public int Id { get; set; }

		[Required, MaxLength(20)]

		public string Name { get; set; }

		[MaxLength(500)]
		public string Description { get; set; }

		[MaxLength(100)]
		public string Comments { get; set; }

		public List<Categories> Categories { get; set; } = new List<Categories>();



	}
}
