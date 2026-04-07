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
using Comma.GH.Container.Properties;
using System.Runtime;

namespace Comma.GH.Container
{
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
