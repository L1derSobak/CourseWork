using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Data;

namespace CourseWork
{
	internal class DataTraveler
	{
		//Method to write single object to JSON file
		public static bool WriteJSONS<T>(string filename,T classToSerialize)
		{
			try
			{
				using (FileStream fs = new FileStream(subcatalog+filename, FileMode.OpenOrCreate))
				{
					JsonSerializer.Serialize<T>(fs, classToSerialize);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK);
				return false;
			}
			
			return true;
		}
		//Method to write an array of objects to JSON file
		public static bool WriteJSONA<T>(string filename, T[] classToSerialize)
		{
			try
			{
				using (FileStream fs = new FileStream(subcatalog+filename, FileMode.OpenOrCreate))
				{
					JsonSerializer.Serialize(fs, classToSerialize);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK);
				return false;
			}

			return true;
		}

		//Method to read single object from JSON file
		public static T ReadJSONS<T>(string filename)
		{
			T? person = default;
			try
			{
				using (FileStream fs = new FileStream(subcatalog + filename, FileMode.Open))
				{
					 person = JsonSerializer.Deserialize<T>(fs);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK);
				return default;
			}
			return person;
		}

		//Method to read an array from JSON file
		public static T[] ReadJSONA<T>(string filename)
		{
			T[] arr = null;
			try
			{
				using (StreamReader fs = new StreamReader(subcatalog + filename))
				{
					string json = fs.ReadToEnd();
					if(json.Length != 0)
						arr = JsonSerializer.Deserialize<T[]>(json);
				}
			}
			catch (Exception ex)
			{
				//throw new SyntaxErrorException();
				MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK);
				return arr;
			}
			return arr;
		}

		public static bool AddElement<T>(string filename, T obj)
		{
			T[] elems = null;
			try
			{
				elems = ReadJSONA<T>(filename);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK);
			}
			if(elems != null)
			{
				T[] newArr = new T[elems.Length+1];
				Array.Copy(elems, newArr, elems.Length);
				newArr[elems.Length]=obj;
				elems = newArr;
			} 
				
			else
			{ 
				elems = new T[1]; 
				elems[0] = obj;
			}
			return WriteJSONA(filename, elems);
		}

		private static string subcatalog = "resources\\";
	}
}
