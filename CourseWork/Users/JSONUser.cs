using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CourseWork.Users
{
	internal class JSONUser
	{
		[JsonPropertyName("Username")]
		public string Username { get; set; }
		[JsonPropertyName("Login")]
		public string Login { get; set; }
		[JsonPropertyName("Password")]
		public string Password { get; set; }
		[JsonPropertyName("LangTokens")]
		public string[] LangTokens { get; set; }

		[JsonConstructor]
		public JSONUser(string username, string login, string password,string[] langtokens)
		{
			Username = username;
			Login = login;
			Password = password;
			LangTokens = langtokens;
		}
	}
}
