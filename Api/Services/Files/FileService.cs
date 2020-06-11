using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Api.Services.Files
{
	public interface IFileService
	{
		void Init();

		string GetEventFileContents();
	}

	public class FileService : IFileService
	{
		private IWebHostEnvironment WebHostEnvironment { get; set; }
		private ILogger<FileService> Logger { get; set; }
		private Dictionary<string, string> FilesDictionary { get; set; }

		public FileService(IWebHostEnvironment webHostEnvironment, ILogger<FileService> logger)
		{
			this.Logger = logger;
			this.WebHostEnvironment = webHostEnvironment;
		}
		public void Init()
		{
			this.FilesDictionary = new Dictionary<string, string>();
			GetEventFileContents();

			InitFileWatcher();
		}

		public void InitFileWatcher()
		{
			string eventsFilePath = Path.Combine(this.WebHostEnvironment.ContentRootPath, Files.EventsDirectory);
			FileSystemWatcher eventsFileWatcher = new FileSystemWatcher {Path = eventsFilePath };
			eventsFileWatcher.Changed += FileChanged;
			eventsFileWatcher.EnableRaisingEvents = true;
		}

		private void FileChanged(object sender, FileSystemEventArgs e)
		{
			ClearFileContents(Path.Combine(e.Name));
		}

		public string GetEventFileContents()
		{
			if (this.FilesDictionary.ContainsKey(Files.Events))
				return this.FilesDictionary[Files.Events];

			try
			{
				string path = Path.Combine(this.WebHostEnvironment.ContentRootPath,Files.EventsDirectory,Files.Events);
				string fileContents = File.ReadAllText(path);
				this.FilesDictionary.Add(Files.Events, fileContents);
				return this.FilesDictionary[Files.Events];
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}

		private void ClearFileContents(string filename)
		{
			if (this.FilesDictionary.ContainsKey(filename))
				this.FilesDictionary.Remove(filename);
		}

		public static class Files
		{
			public const string EventsDirectory = "Events";
			public const string Events = "events.json";
		}
	}
}
