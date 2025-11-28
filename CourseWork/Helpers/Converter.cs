using CourseWork.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CourseWork.Helpers.Structures;

namespace CourseWork.Helpers
{
	internal class Converter
	{
		public static string LTtoS(Langs langs)
		{
			var status = LangString.TryGetValue(langs, out var result);
			if (status)
				return result;
			else
				return "None";
		}
		public static string[] LTAtoSA(Langs[] langsArray)
		{
			string[] ret = new string[langsArray.Length];
			for (int i = 0;i<langsArray.Length;++i)
			{
				ret[i]=LTtoS(langsArray[i]);
			}
			return ret;
		}

		public static Langs StoLT(string JSONTokens)
		{
			var status = StringLang.TryGetValue(JSONTokens, out var result);
			if (status)
				return result;
			return Langs.None;
		}
		public static Langs[] SAtoLTA(string[] JSONTokens)
		{
			Langs[] langs = new Langs[JSONTokens.Length];
			for(int i=0;i<JSONTokens.Length;++i)
			{
				langs[i] = StoLT(JSONTokens[i]);
			}
			return langs;
		}

		public static JSONUser PUtoJU(ProgramUser pu)
		{
			return new JSONUser(pu.Username, pu.Login, pu.Password, LTAtoSA(pu.LangTokens));
		}

		public static ProgramUser JUtoPU(JSONUser ju)
		{
			return new ProgramUser(ju.Username,ju.Login, ju.Password,SAtoLTA(ju.LangTokens));
		}

		private static Dictionary<Langs, string> LangString = new Dictionary<Langs, string>()
		{
			{Langs.Cpp,"Cpp" },
			{Langs.Erlang,"Erlang" },
			{Langs.Csharp,"Csharp" },
			{Langs.PHP,"PHP" },
			{Langs.Lua,"Lua" },
			{Langs.Python,"Python" }
		};

		private static Dictionary<string, Langs> StringLang = new Dictionary<string,Langs>()
		{
			{"Cpp",Langs.Cpp },
			{"Erlang",Langs.Erlang },
			{"Csharp",Langs.Csharp },
			{"PHP" ,Langs.PHP},
			{"Lua",Langs.Lua },
			{"Python",Langs.Python }
		};
	}
}
