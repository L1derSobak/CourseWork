using CourseWork.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CourseWork.Users
{
	//Пока только лапками, к сожалению
	internal class ProgramUser
	{
		public string Username { get; set; }
		public string Login { get; set; }
		public string Password { get; set; }
		public Structures.Langs[] LangTokens { get; set; }
		public ProgramUser(string username, string login, string password,Structures.Langs[] langTokens)
		{
			Username = username;
			Login = login;
			Password = password;
			LangTokens = langTokens;
		}

	}
}
