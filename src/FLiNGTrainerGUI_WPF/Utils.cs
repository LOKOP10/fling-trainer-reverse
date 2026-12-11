using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace FLiNGTrainerGUI_WPF;

internal class Utils
{
	public static string DownloadString(string url, int retry = 3)
	{
		using WebClient webClient = new WebClient();
		try
		{
			webClient.Headers[HttpRequestHeader.UserAgent] = "FLiNGTrainer";
			return webClient.DownloadString(url);
		}
		catch (Exception ex)
		{
			retry--;
			return (retry > 0) ? DownloadString(url, retry) : ex.Message;
		}
	}

	public static string PostRequest(string url, Dictionary<string, string> content, int retry = 3)
	{
		string empty = string.Empty;
		try
		{
			using WebClient webClient = new WebClient();
			webClient.Headers[HttpRequestHeader.UserAgent] = "FLiNGTrainer";
			webClient.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
			string text = string.Empty;
			foreach (KeyValuePair<string, string> item in content)
			{
				if (text != string.Empty)
				{
					text += "&";
				}
				text = text + item.Key + "=" + item.Value;
			}
			return webClient.UploadString(url, text);
		}
		catch (Exception ex)
		{
			retry--;
			return (retry > 0) ? PostRequest(url, content, retry) : ex.Message;
		}
	}

	public static void TryCreateDirectoryIfNotExists(string path)
	{
		if (!Directory.Exists(path))
		{
			try
			{
				Directory.CreateDirectory(path);
			}
			catch
			{
			}
		}
	}

	public static void SaveJson<T>(string path, T obj)
	{
		try
		{
			using FileStream stream = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
			using XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(stream, Encoding.UTF8);
			new DataContractJsonSerializer(typeof(T)).WriteObject(xmlDictionaryWriter, obj);
			xmlDictionaryWriter.Flush();
			xmlDictionaryWriter.Close();
		}
		catch
		{
		}
	}

	public static void SaveJsonCompressed<T>(string path, T obj)
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			using (XmlDictionaryWriter writer = JsonReaderWriterFactory.CreateJsonWriter(memoryStream, Encoding.UTF8))
			{
				new DataContractJsonSerializer(typeof(T)).WriteObject(writer, obj);
			}
			WriteCompressFile(path, memoryStream.ToArray());
		}
		catch
		{
		}
	}

	public static T DeserializeJson<T>(string json)
	{
		try
		{
			using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
			object obj = new DataContractJsonSerializer(typeof(T)).ReadObject(stream);
			if (obj is T)
			{
				return (T)obj;
			}
		}
		catch
		{
		}
		return default;
	}

	public static string ReadCompressedFile(string path)
	{
		if (File.Exists(path))
		{
			try
			{
				using FileStream stream = File.OpenRead(path);
				using DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress);
				using MemoryStream memoryStream = new MemoryStream();
				memoryStream.Position = 0L;
				byte[] array = new byte[4096];
				int count;
				while ((count = deflateStream.Read(array, 0, array.Length)) > 0)
				{
					memoryStream.Write(array, 0, count);
				}
				memoryStream.Position = 0L;
				using StreamReader streamReader = new StreamReader(memoryStream);
				return streamReader.ReadToEnd();
			}
			catch
			{
			}
		}
		return string.Empty;
	}

	public static void WriteCompressFile(string path, byte[] data)
	{
		try
		{
			using FileStream stream = File.Create(path);
			using DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Compress);
			deflateStream.Write(data, 0, data.Length);
		}
		catch
		{
		}
	}

	public static string HashString(string content)
	{
		try
		{
			using SHA256 sHA = SHA256.Create();
			byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(content));
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}
		catch
		{
		}
		return "";
	}
}
