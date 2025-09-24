using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Посредник загрузки-сохранения данных
/// оборачивает PlayerPrefs
/// Не! Менеджер. Чисто статический класс.
/// </summary>
public class Data_LoaderController {

	// Словари для кадого типа данных
	[SerializeField]
	static Dictionary<string, string> stringsDict = new Dictionary<string, string> ();
	[SerializeField]
	static Dictionary<string, int> integersDict = new Dictionary<string, int> ();
	[SerializeField]
	static Dictionary<string, float> floatsDict = new Dictionary<string, float> ();

	// Класс сохраняемых данных
	[System.Serializable]
	class PlayerPrefsStoreData {
		public string s;
		public string i;
		public string f;
	}

	/// <summary>
	/// Запускаем инициализацию до старта сцены
	/// </summary>
	/// 
	/*static Data_LoaderController(){
		Debug.Log("Static constructor");
		LoadData();
	}*/
	[RuntimeInitializeOnLoadMethod (RuntimeInitializeLoadType.BeforeSceneLoad)]
	public static void Init () {
		LoadData ();
	}

	/// <summary>
	/// Метод проверки наличия ключа во всех словарях
	/// для удобства все методы созвучны таким же методам PlayerPrefs
	/// </summary>
	/// <param name="key">ключ</param>
	/// <returns>булево</returns>
	public static bool HasKey (string key) {
		if (stringsDict != null && stringsDict.ContainsKey (key)) {
			return true;
		}
		if (integersDict != null && integersDict.ContainsKey (key)) {
			return true;
		}
		if (floatsDict != null && floatsDict.ContainsKey (key)) {
			return true;
		}
		return false;
	}

	/// <summary>
	/// Сохранение значение int с ключом
	/// </summary>
	/// <param name="key">string ключ</param>
	/// <param name="value">int значение</param>
	public static void SetInt (string key, int value) {
		// Если словарь содержит текущий ключ = меняем его, иначе создаем новую запись
		if (integersDict.ContainsKey (key)) {
			integersDict[key] = value;
		} else {
			integersDict.Add (key, value);
		}
		// Сохраняем данные
		SaveData ();
	}

	/// <summary>
	/// Сохранение значение float с ключом
	/// </summary>
	/// <param name="key">string ключ</param>
	/// <param name="value">float значение</param>
	public static void SetFloat (string key, float value) {
		// Если словарь содержит текущий ключ = меняем его, иначе создаем новую запись
		if (floatsDict.ContainsKey (key)) {
			floatsDict[key] = value;
		} else {
			floatsDict.Add (key, value);
		}
		// Сохраняем данные
		SaveData ();
	}

	/// <summary>
	/// Сохранение значение float с ключом
	/// </summary>
	/// <param name="key">string ключ</param>
	/// <param name="value">float значение</param>
	public static void SetString (string key, string value) {
		// Если словарь содержит текущий ключ = меняем его, иначе создаем новую запись
		if (stringsDict.ContainsKey (key)) {
			stringsDict[key] = value;
		} else {
			stringsDict.Add (key, value);
		}
		// Сохраняем данные
		SaveData ();
	}
	public static void SetBool (string key, bool value) {
		if (value) {
			SetInt (key, 1);
		} else {
			SetInt (key, 0);
		}
	}

	/// <summary>
	/// Получение int по ключу
	/// </summary>
	/// <param name="key">string ключ</param>
	/// <returns>int значение</returns>
	public static int GetInt (string key) {
		if (!integersDict.ContainsKey (key)) return 0;
		return integersDict[key];
	}

	/// <summary>
	/// Получение float по ключу
	/// </summary>
	/// <param name="key">string ключ</param>
	/// <returns>float значение</returns>
	public static float GetFloat (string key) {
		if (!floatsDict.ContainsKey (key)) return 0;
		return floatsDict[key];
	}

	/// <summary>
	/// Получение string по ключу
	/// </summary>
	/// <param name="key">string ключ</param>
	/// <returns>string значение</returns>
	public static string GetString (string key) {
		if (!stringsDict.ContainsKey (key)) return "";
		return stringsDict[key];
	}
	/// <summary>
	/// Получение bool по ключу
	/// </summary>
	/// <param name="key">string ключ</param>
	/// <returns>bool значение</returns>
	public static bool GetBool (string key) {
		if (GetInt (key) == 1) {
			return true;
		} else {
			return false;
		}
	}
	/// <summary>
	/// Метод загрузки данных
	/// </summary>
	static void LoadData () {
		if (!PlayerPrefs.HasKey ("SaveData")) SaveData ();
		// Получаем строку из Json из PlayerPrefs
		PlayerPrefsStoreData storeData = JsonUtility.FromJson<PlayerPrefsStoreData> (PlayerPrefs.GetString ("SaveData"));
		// Каждый словарь десериализируем и обновляем
		integersDict = DeserializeDictionary<string, int> (storeData.i);
		floatsDict = DeserializeDictionary<string, float> (storeData.f);
		stringsDict = DeserializeDictionary<string, string> (storeData.s);
	}
	static void SaveData () {
		// Создаем экземпляр сохраняемых данных
		PlayerPrefsStoreData storeData = new PlayerPrefsStoreData ();
		// В каждый параметр сериализируем соответствующий словарь
		storeData.i = SerializeDictionary<string, int> (integersDict);
		storeData.f = SerializeDictionary<string, float> (floatsDict);
		storeData.s = SerializeDictionary<string, string> (stringsDict);
		// Превращаем данные в Json и сохраняем в PlayerPrefs
		PlayerPrefs.SetString ("SaveData", JsonUtility.ToJson (storeData));
	}

	/// <summary>
	/// Метод сериализации словаря
	/// </summary>
	/// <param name="dict">Словарь</param>
	/// <returns>Сериализированная строка</returns>
	static string SerializeDictionary<T1, T2> (Dictionary<T1, T2> dict) {
		// Если словарь не создан - возвращаем пустую строку
		if (dict == null) return "";
		// Возвращаем сформированную строку 
		// Переведя словарь в массив строк "ключ & значение"
		// А потом объединив через string.Join с разделителем "|"
		return string.Join ("|", dict.Select (kv => kv.Key + "&" + kv.Value).ToArray ());
	}
	/// <summary>
	/// Метод десереализации словаря
	/// </summary>
	/// <param name="str">строка</param>
	/// <returns></returns>
	static Dictionary<T1, T2> DeserializeDictionary<T1, T2> (string str) {
		// Создаем новый словарь с указанными типами
		Dictionary<T1, T2> returned = new Dictionary<T1, T2> ();
		// Если строка пустая, возвращаем пустой словарь
		if (str == "") return returned;
		// Делим строку в массив по разделителю "|"
		string[] splitted = str.Split ("|" [0]);
		foreach (var item in splitted) {
			// Делим строку в массив по разделителю "&"
			string[] keyval = item.Split ("&" [0]);
			// В зависимости от созданного словаря переводим второй параметр в нужный тип и добавляем в словарь
			if (returned.GetType () == typeof (Dictionary<string, int>)) {
				returned.Add ((T1) (object) keyval[0], (T2) (object) int.Parse (keyval[1]));
			}
			if (returned.GetType () == typeof (Dictionary<string, string>)) {
				returned.Add ((T1) (object) keyval[0], (T2) (object) keyval[1]);
			}
			if (returned.GetType () == typeof (Dictionary<string, float>)) {
				returned.Add ((T1) (object) keyval[0], (T2) (object) float.Parse (keyval[1]));
			}
		}
		//Возвращаем словарь
		return returned;
	}

}