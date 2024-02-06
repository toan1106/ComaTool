using GH_IO.Serialization;
using Grasshopper.Kernel;
using Grasshopper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComaTool
{
    public static class FileExtension
    {
        public static void FolderWaycher(string path)
        {
            FileSystemWatcher watcher = new FileSystemWatcher(path);
            watcher.NotifyFilter = NotifyFilters.Attributes
                                 | NotifyFilters.CreationTime
                                 | NotifyFilters.DirectoryName
                                 | NotifyFilters.FileName
                                 | NotifyFilters.LastAccess
                                 | NotifyFilters.LastWrite
                                 | NotifyFilters.Security
                                 | NotifyFilters.Size;
            watcher.Changed += OnChanged;
            watcher.Created += OnCreated;
            watcher.Deleted += OnDeleted;
            watcher.Renamed += OnRenamed;
            watcher.Error += OnError;

            watcher.Filter = "*.xml";
            watcher.IncludeSubdirectories = true;
            watcher.EnableRaisingEvents = true;
        }
        private static void OnChanged(object sender, FileSystemEventArgs e)
        {
            if (e.ChangeType != WatcherChangeTypes.Changed)
            {
                return;
            }
            Console.WriteLine($"Changed: {e.FullPath}");
        }

        private static void OnCreated(object sender, FileSystemEventArgs e)
        {
            string value = $"Created: {e.FullPath}";
            Console.WriteLine(value);
        }

        private static void OnDeleted(object sender, FileSystemEventArgs e) =>
            Console.WriteLine($"Deleted: {e.FullPath}");

        private static void OnRenamed(object sender, RenamedEventArgs e)
        {
            Console.WriteLine($"Renamed:");
            Console.WriteLine($"    Old: {e.OldFullPath}");
            Console.WriteLine($"    New: {e.FullPath}");
        }

        private static void OnError(object sender, ErrorEventArgs e) =>
            PrintException(e.GetException());

        private static void PrintException(Exception ex)
        {
            if (ex != null)
            {
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine("Stacktrace:");
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine();
                PrintException(ex.InnerException);
            }
        }
    }
    public static class Extension
    {
        public static readonly string ComaFolderSetting = Folders.SettingsFolder + "Coma";
        public static GH_SettingsServer ReadfileXml()
        {
            GH_SettingsServer newsettings = new GH_SettingsServer("newsetting", true);
            string settingsFolder = Folders.SettingsFolder;
            string newpath = settingsFolder + "Coma";
            string[] fileArray = Directory.GetFiles(newpath);
            foreach (var item in fileArray)
            {
                FileInfo fileInfo = new FileInfo(item);
                string KeyName = fileInfo.Name.Replace(".xml", "");
                string text = File.ReadAllText(item);
                GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
                gH_LooseChunk.Deserialize_Xml(text);
                newsettings.SetValue(KeyName, gH_LooseChunk.Items[0].ToString());
                newsettings.SetValue(KeyName + ".Image", gH_LooseChunk.Items[1].ToString());
            }
            return newsettings;
        }
    }
}
