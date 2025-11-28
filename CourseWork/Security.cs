using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using CourseWork.Users;
using CourseWork.Helpers;

namespace CourseWork
{
	internal class Security
	{
		public static string GetSha256Hash(string input)
		{
			using (SHA256 sha256 = SHA256.Create())
			{
				// Преобразуем строку в массив байт
				byte[] bytes = Encoding.UTF8.GetBytes(input);
				// Вычисляем хеш
				byte[] hashBytes = sha256.ComputeHash(bytes);

				string str = Convert.ToBase64String(hashBytes);
				//// Преобразуем массив байт хеша в строку шестнадцатеричного представления
				//StringBuilder sb = new StringBuilder();
				//for (int i = 0; i < hashBytes.Length; i++)
				//{
				//	sb.Append(hashBytes[i].ToString("x2"));
				//}
				return str;
			}
		}
		public static bool Verify(ref ProgramUser someUser)
		{
			var users = DataTraveler.ReadJSONA<JSONUser>("Users.json");
			if(users==null)
			{
				MessageBox.Show("Произошла ошибка во время чтения файла User.json.","Ошибка чтения файла",MessageBoxButtons.OK);
				return false;
			}
			foreach (JSONUser user in users)
			{
				if (user.Login == someUser.Login && user.Password == someUser.Password)
				{
					someUser.Username = user.Username;
					someUser.LangTokens=Converter.SAtoLTA(user.LangTokens);
					return true; 
				}
			}
			return false;
		}
		public static bool isValid(ProgramUser someUser)
		{
			var users = DataTraveler.ReadJSONA<JSONUser>("Users.json");
			if (users == null)
			{
				//MessageBox.Show("Произошла ошибка во время чтения файла User.json.", "Ошибка чтения файла", MessageBoxButtons.OK);
				return true;
			}
			foreach (JSONUser user in users)
			{
				if (user.Login == someUser.Login)
					return false;
			}
			return true;
		}
	}
}
