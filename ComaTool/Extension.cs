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
    public class FileExtension : ConstructorSingleton<FileExtension>
    {
        private ComaButton ComaOwner;

        public void FolderWaycher(string path, ComaButton comaButton)
        {
            ComaOwner = comaButton;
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

        // TẠO HÀM ĐỌC FILE CHUNG ĐỂ TRÁNH LẶP CODE VÀ XỬ LÝ LỖI
        public void SafeLoadItem(string fullPath, string tabname, string itemname)
        {
            try
            {
                // Tránh lỗi File bị khóa tạm thời do FileSystemWatcher kích hoạt quá nhanh
                System.Threading.Thread.Sleep(50);
                if (!File.Exists(fullPath)) return;

                string text = File.ReadAllText(fullPath);
                FileInfo fileInfo = new FileInfo(fullPath);
                string KeyName = fileInfo.Name.Replace(".xml", "");

                string ItemData = "";
                System.Drawing.Image ItemImage = null;
                string description = "";

                // 1. Nếu là định dạng Fragment cũ (có ảnh, có mô tả)
                if (text.Trim().StartsWith("<Fragment"))
                {
                    GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
                    gH_LooseChunk.Deserialize_Xml(text);

                    if (gH_LooseChunk.Items.Count >= 3)
                    {
                        ItemData = gH_LooseChunk.Items[0].ToString();
                        ComaOwner.settings.SetValue(KeyName, ItemData);
                        ComaOwner.settings.SetValue(KeyName + ".Image", gH_LooseChunk.Items[1].ToString());
                        ComaOwner.settings.SetValue(KeyName + ".description", gH_LooseChunk.Items[2].ToString());

                        ItemImage = ComaOwner.ConvertStringToImage(gH_LooseChunk.Items[1].ToString());
                        description = gH_LooseChunk.Items[2].ToString();
                    }
                }
                // 2. Nếu là định dạng Archive Grasshopper chuẩn (không có ảnh, mô tả)
                else if (text.Contains("<Archive"))
                {
                    ItemData = text;
                    ComaOwner.settings.SetValue(KeyName, ItemData);
                }

                // Tiến hành đẩy ra UI nếu có dữ liệu
                if (!string.IsNullOrEmpty(ItemData))
                {
                    ComaOwner.AddItem(tabname, itemname, ItemImage, ItemData, description, false);
                }
            }
            catch (Exception ex)
            {
                PrintException(ex);
            }
        }

        private void OnChanged(object sender, FileSystemEventArgs e)
        {
            string[] split = e.Name.Split('.');
            if (split.Length >= 3) SafeLoadItem(e.FullPath, split[1], split[2]);
        }

        private void OnCreated(object sender, FileSystemEventArgs e)
        {
            string[] split = e.Name.Split('.');
            if (split.Length >= 3) SafeLoadItem(e.FullPath, split[1], split[2]);
        }

        private void OnDeleted(object sender, FileSystemEventArgs e)
        {
            string[] split = e.Name.Split('.');
            if (split.Length >= 3) ComaOwner.RemoveItem(split[1], split[2]);
        }

        private void OnRenamed(object sender, RenamedEventArgs e)
        {
            string[] split = e.Name.Split('.');
            if (split.Length >= 3) SafeLoadItem(e.FullPath, split[1], split[2]);
        }

        private void OnError(object sender, ErrorEventArgs e) =>
            PrintException(e.GetException());

        private void PrintException(Exception ex)
        {
            if (ex != null)
            {
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine("Stacktrace:\n" + ex.StackTrace + "\n");
                PrintException(ex.InnerException);
            }
        }
    }

    public class Extension : ConstructorSingleton<Extension>
    {
        public readonly string ComaFolderSetting = Folders.SettingsFolder + "Comma";

        public Extension()
        {
            if (!Directory.Exists(ComaFolderSetting))
                Directory.CreateDirectory(ComaFolderSetting);
        }

        public GH_SettingsServer ReadfileXml()
        {
            GH_SettingsServer newsettings = new GH_SettingsServer("Comma", true);
            string[] fileArray = Directory.GetFiles(ComaFolderSetting, "*.xml");

            foreach (var item in fileArray)
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(item);
                    string KeyName = fileInfo.Name.Replace(".xml", "");
                    string text = File.ReadAllText(item);

                    if (text.Trim().StartsWith("<Fragment"))
                    {
                        GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
                        gH_LooseChunk.Deserialize_Xml(text);
                        if (gH_LooseChunk.Items.Count >= 3)
                        {
                            newsettings.SetValue(KeyName, gH_LooseChunk.Items[0].ToString());
                            newsettings.SetValue(KeyName + ".Image", gH_LooseChunk.Items[1].ToString());
                            newsettings.SetValue(KeyName + ".description", gH_LooseChunk.Items[2].ToString());
                        }
                    }
                    else if (text.Contains("<Archive"))
                    {
                        // Hỗ trợ đọc cả file Archive tiêu chuẩn vào Settings
                        newsettings.SetValue(KeyName, text);
                    }
                }
                catch (Exception)
                {
                    // Bỏ qua file lỗi, tiếp tục vòng lặp để không bị chết toàn bộ Autoload
                    continue;
                }
            }
            return newsettings;
        }

        public List<string> Getcommafilename()
        {
            List<string> filename = new List<string>();
            string[] fileArray = Directory.GetFiles(ComaFolderSetting, "*.xml");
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
            string[] fileArray = Directory.GetFiles(ComaFolderSetting, "*.xml");
            foreach (var item in fileArray)
            {
                FileInfo fileInfo = new FileInfo(item);
                string KeyName = fileInfo.Name.Replace(".xml", "");
                string target = KeyName.Split('.').Last();
                if (target.Equals(name, StringComparison.OrdinalIgnoreCase))
                    File.Delete(item);
            }
        }
    }
}
