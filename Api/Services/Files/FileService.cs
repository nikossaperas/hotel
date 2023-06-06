using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace Api.Services.Files
{
	public class FileService : ServiceBase, IFileService
    {
		private IWebHostEnvironment WebHostEnvironment { get; set; }
		private ILogger<FileService> Logger { get; set; }
		private Dictionary<string, string> FilesDictionary { get; set; }

		public FileService(IWebHostEnvironment webHostEnvironment, ILogger<FileService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
			this.Logger = logger;
			this.WebHostEnvironment = webHostEnvironment;
		}
		public async Task Start()
		{
			this.FilesDictionary = new Dictionary<string, string>();
			await GetEventFileContents();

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

		public async Task<string> GetEventFileContents()
		{
			if (this.FilesDictionary.ContainsKey(Files.Events))
				return this.FilesDictionary[Files.Events];

			try
			{
				string path = Path.Combine(this.WebHostEnvironment.ContentRootPath,Files.EventsDirectory,Files.Events);
				string fileContents = await File.ReadAllTextAsync(path);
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
