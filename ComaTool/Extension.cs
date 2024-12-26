using GH_IO.Serialization;
using Grasshopper.Kernel;
using Grasshopper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rhino.ApplicationSettings;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using CommaTool.Properties;
using System.Runtime;

namespace CommaTool
{
    public class FileExtension:ConstructorSingleton<FileExtension>
    {
        private ComaButton ComaOwner;
        public void FolderWaycher(string path,ComaButton comaButton)
        {
            ComaOwner=comaButton;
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
        private void OnChanged(object sender, FileSystemEventArgs e)
        {
            string[] split = e.Name.Split('.');
            string tabname = split[1];
            string itemname = split[2];
            FileInfo fileInfo = new FileInfo(e.FullPath);
            string KeyName = fileInfo.Name.Replace(".xml", "");
            string text = File.ReadAllText(e.FullPath);
            GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
            gH_LooseChunk.Deserialize_Xml(text);
            ComaOwner.settings.SetValue(KeyName, gH_LooseChunk.Items[0].ToString());
            ComaOwner.settings.SetValue(KeyName + ".Image", gH_LooseChunk.Items[1].ToString());
            ComaOwner.settings.SetValue(KeyName + ".description", gH_LooseChunk.Items[2].ToString());
            string ItemData = gH_LooseChunk.Items[0].ToString();
            System.Drawing.Image ItemImage = null;
            ItemImage = ComaOwner.ConvertStringToImage(gH_LooseChunk.Items[1].ToString());
            string description = gH_LooseChunk.Items[2].ToString();
            ComaOwner.AddItem(tabname, itemname, ItemImage, ItemData, description, false);
        }

        private void OnCreated(object sender, FileSystemEventArgs e)
        {
            string[] split = e.Name.Split('.');
            string tabname = split[1];
            string itemname = split[2];
            FileInfo fileInfo = new FileInfo(e.FullPath);
            string KeyName = fileInfo.Name.Replace(".xml", "");
            string text = File.ReadAllText(e.FullPath);
            GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
            gH_LooseChunk.Deserialize_Xml(text);
            ComaOwner.settings.SetValue(KeyName, gH_LooseChunk.Items[0].ToString());
            ComaOwner.settings.SetValue(KeyName + ".Image", gH_LooseChunk.Items[1].ToString());
            ComaOwner.settings.SetValue(KeyName + ".description", gH_LooseChunk.Items[2].ToString());
            string ItemData = gH_LooseChunk.Items[0].ToString();
            System.Drawing.Image ItemImage = null;
            ItemImage = ComaOwner.ConvertStringToImage(gH_LooseChunk.Items[1].ToString());
            string description = gH_LooseChunk.Items[2].ToString();
            ComaOwner.AddItem(tabname, itemname, ItemImage, ItemData, description, false);
        }

        private void OnDeleted(object sender, FileSystemEventArgs e)
        {
            string[] split = e.Name.Split('.');
            string tabname = split[1];
            string itemname = split[2];
            ComaOwner.RemoveItem(tabname, itemname);
        }

        private void OnRenamed(object sender, RenamedEventArgs e)
        {
            string[] split = e.Name.Split('.');
            string tabname = split[1];
            string itemname = split[2];
            FileInfo fileInfo = new FileInfo(e.FullPath);
            string KeyName = fileInfo.Name.Replace(".xml", "");
            string text = File.ReadAllText(e.FullPath);
            GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
            gH_LooseChunk.Deserialize_Xml(text);
            ComaOwner.settings.SetValue(KeyName, gH_LooseChunk.Items[0].ToString());
            ComaOwner.settings.SetValue(KeyName + ".Image", gH_LooseChunk.Items[1].ToString());
            ComaOwner.settings.SetValue(KeyName + ".description", gH_LooseChunk.Items[2].ToString());
            string ItemData = gH_LooseChunk.Items[0].ToString();
            System.Drawing.Image ItemImage = null;
            ItemImage = ComaOwner.ConvertStringToImage(gH_LooseChunk.Items[1].ToString());
            string description = gH_LooseChunk.Items[2].ToString();
            ComaOwner.AddItem(tabname, itemname, ItemImage, ItemData, description, false);
        }

        private void OnError(object sender, ErrorEventArgs e) =>
            PrintException(e.GetException());

        private void PrintException(Exception ex)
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
    public class Extension :ConstructorSingleton<Extension>
    {
        public readonly string ComaFolderSetting = Folders.SettingsFolder + "Comma";
        public Extension()
        {
            if(!Directory.Exists(ComaFolderSetting))
                Directory.CreateDirectory(ComaFolderSetting);
        }
        public GH_SettingsServer ReadfileXml()
        {
            GH_SettingsServer newsettings = new GH_SettingsServer("Comma", true);
            string settingsFolder = Folders.SettingsFolder;
            string[] fileArray = Directory.GetFiles(ComaFolderSetting);
            foreach (var item in fileArray)
            {
                FileInfo fileInfo = new FileInfo(item);
                string KeyName = fileInfo.Name.Replace(".xml", "");
                string text = File.ReadAllText(item);
                GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
                gH_LooseChunk.Deserialize_Xml(text);
                newsettings.SetValue(KeyName, gH_LooseChunk.Items[0].ToString());
                newsettings.SetValue(KeyName + ".Image", gH_LooseChunk.Items[1].ToString());
                newsettings.SetValue(KeyName + ".description", gH_LooseChunk.Items[2].ToString());
            }
            return newsettings;
        }
        public List<String> Getcommafilename()
        {
            string settingsFolder = Folders.SettingsFolder;
            List<string> filename = new List<string>();
            string[] fileArray = Directory.GetFiles(ComaFolderSetting);
            foreach (var item in fileArray)
            {
                FileInfo fileInfo = new FileInfo(item);
                string KeyName = fileInfo.Name.Replace(".xml", "").Split('.').Last();
                filename.Add(KeyName);
            }
            return filename;
        }
        public void Deletexml(string name)
        {
            string[] fileArray = Directory.GetFiles(ComaFolderSetting);
            foreach (var item in fileArray)
            {
                FileInfo fileInfo = new FileInfo(item);
                string KeyName = fileInfo.Name.Replace(".xml", "");
                string target = KeyName.Split('.').Last();
                if(target.Equals(name,StringComparison.OrdinalIgnoreCase))
                    File.Delete(item);
            }

        }

    }
}
