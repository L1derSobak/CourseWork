using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.Helpers
{
	internal class Structures
	{
		public enum Langs
		{
			None=-1,
			Cpp = 0,
			Erlang = 1,
			Csharp = 2,
			PHP = 3,
			Lua = 4,
			Python = 5
		}

		public enum CallForm
		{
			Daemon=0,
			Login =1,
			Register = 2
		}
	}
}
