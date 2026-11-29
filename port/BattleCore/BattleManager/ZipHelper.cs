using System.Collections;
using System.IO;

namespace BattleManager;

internal class ZipHelper
{
	// RVA 0xDB00B4
	public static byte[] GZipCompressString(string rawString)
	{
		System.IO.MemoryStream outStream = new System.IO.MemoryStream();
		// PORT-CHECK: original uses SharpZipLib GZipOutputStream; System.IO.Compression.GZipStream gives an equivalent stream but not byte-identical output (client-only code)
		System.IO.Compression.GZipStream gzip = new System.IO.Compression.GZipStream(outStream, System.IO.Compression.CompressionMode.Compress, true);
		byte[] rawBytes = System.Text.Encoding.UTF8.GetBytes(rawString);
		gzip.Write(rawBytes, 0, rawBytes.Length);
		gzip.Close();
		return outStream.ToArray();
	}

	// RVA 0xDB01E0
	public static string GZipDecompressString(byte[] zippedData)
	{
		System.IO.MemoryStream inStream = new System.IO.MemoryStream(zippedData);
		// PORT-CHECK: original uses SharpZipLib GZipInputStream (client-only code)
		System.IO.Compression.GZipStream gzip = new System.IO.Compression.GZipStream(inStream, System.IO.Compression.CompressionMode.Decompress);
		System.IO.MemoryStream result = new System.IO.MemoryStream();
		byte[] buffer = new byte[0x400];
		while (true)
		{
			int read = gzip.Read(buffer, 0, buffer.Length);
			if (read == 0)
			{
				break;
			}
			result.Write(buffer, 0, read);
		}
		return System.Text.Encoding.UTF8.GetString(result.ToArray());
	}

	// RVA 0xDB034C
	public static byte[] GZipCompressData(byte[] rawData)
	{
		System.IO.MemoryStream outStream = new System.IO.MemoryStream();
		// PORT-CHECK: original uses SharpZipLib GZipOutputStream; System.IO.Compression.GZipStream is equivalent but not byte-identical (client-only code)
		System.IO.Compression.GZipStream gzip = new System.IO.Compression.GZipStream(outStream, System.IO.Compression.CompressionMode.Compress, true);
		gzip.Write(rawData, 0, rawData.Length);
		gzip.Close();
		return outStream.ToArray();
	}

	// RVA 0xDB044C
	public static byte[] GZipDecompressData(byte[] zippedData)
	{
		System.IO.MemoryStream inStream = new System.IO.MemoryStream(zippedData);
		// PORT-CHECK: original uses SharpZipLib GZipInputStream (client-only code)
		System.IO.Compression.GZipStream gzip = new System.IO.Compression.GZipStream(inStream, System.IO.Compression.CompressionMode.Decompress);
		System.IO.MemoryStream result = new System.IO.MemoryStream();
		byte[] buffer = new byte[0x400];
		while (true)
		{
			int read = gzip.Read(buffer, 0, buffer.Length);
			if (read == 0)
			{
				break;
			}
			result.Write(buffer, 0, read);
		}
		return result.ToArray();
	}

	// RVA 0xDB0588
	public void ZipDir(string DirToZip, string ZipedFile, int CompressionLevel)
	{
		// PORT-CHECK: client-only file IO; original uses SharpZipLib ZipOutputStream (SetLevel, Crc32, ZipEntry); this uses System.IO.Compression.ZipArchive
		if (ZipedFile == string.Empty)
		{
			int slash = DirToZip.LastIndexOf("/");
			string name = DirToZip.Substring(slash + 1);
			ZipedFile = DirToZip.Substring(0, DirToZip.LastIndexOf("/")) + "//" + name + ".zip";
		}
		if (Path.GetExtension(ZipedFile) != ".zip")
		{
			ZipedFile = ZipedFile + ".zip";
		}
		FileStream zipFile = File.Create(ZipedFile);
		System.IO.Compression.ZipArchive archive = new System.IO.Compression.ZipArchive(zipFile, System.IO.Compression.ZipArchiveMode.Create);
		Hashtable files = getAllFies(DirToZip);
		foreach (DictionaryEntry entry in files)
		{
			string fullName = (string)entry.Key;
			FileStream fs = File.OpenRead(fullName);
			byte[] buffer = new byte[fs.Length];
			fs.Read(buffer, 0, buffer.Length);
			string entryName = fullName.Substring(DirToZip.Length + 1);
			System.IO.Compression.ZipArchiveEntry ze = archive.CreateEntry(entryName, CompressionLevel == 0 ? System.IO.Compression.CompressionLevel.NoCompression : System.IO.Compression.CompressionLevel.Optimal);
			ze.LastWriteTime = new System.DateTimeOffset((System.DateTime)entry.Value);
			fs.Close();
			using (Stream zs = ze.Open())
			{
				zs.Write(buffer, 0, buffer.Length);
			}
		}
		archive.Dispose();
	}

	// RVA 0xDB0D68
	private Hashtable getAllFies(string dir)
	{
		Hashtable filesList = new Hashtable();
		DirectoryInfo dirInfo = new DirectoryInfo(dir);
		if (!dirInfo.Exists)
		{
			throw new FileNotFoundException("目录:" + dirInfo.FullName + "没有找到!");
		}
		getAllDirFiles(dirInfo, filesList);
		DirectoryInfo[] subDirs = dirInfo.GetDirectories();
		getAllDirsFiles(subDirs, filesList);
		return filesList;
	}

	// RVA 0xDB1004
	private static void getAllDirsFiles(DirectoryInfo[] dirs, Hashtable filesList)
	{
		// PORT-CHECK: loop conditions were dropped by the decompiler; read as loops over dirs and over each dir's GetFiles("*.*"), then recursion into GetDirectories()
		for (int d = 0; d < dirs.Length; d++)
		{
			DirectoryInfo subDir = dirs[d];
			FileInfo[] files = subDir.GetFiles("*.*");
			for (int f = 0; f < files.Length; f++)
			{
				filesList.Add(files[f].FullName, files[f].LastWriteTime);
			}
			getAllDirsFiles(subDir.GetDirectories(), filesList);
		}
	}

	// RVA 0xDB0EB8
	private static void getAllDirFiles(DirectoryInfo dir, Hashtable filesList)
	{
		// PORT-CHECK: loop condition was dropped by the decompiler; read as a plain loop over GetFiles("*.*")
		FileInfo[] files = dir.GetFiles("*.*");
		for (int f = 0; f < files.Length; f++)
		{
			filesList.Add(files[f].FullName, files[f].LastWriteTime);
		}
	}

	// RVA 0xDB11C8
	public ZipHelper()
	{
		// empty: the original constructor only returns
	}
}
