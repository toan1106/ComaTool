using Grasshopper.GUI.Canvas;
using Grasshopper.Kernel;
using Grasshopper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Grasshopper.GUI.Ribbon;
using Grasshopper.GUI;

namespace Comma.GH.Container
{
    public class SetupComa : GH_AssemblyPriority
    {
        public override GH_LoadingInstruction PriorityLoad()
        {
            Instances.CanvasCreated += AppendComa;
            return GH_LoadingInstruction.Proceed;
        }
           private void AppendComa(GH_Canvas canvas)
        {
            Instances.CanvasCreated -= AppendComa;

            if (Instances.DocumentEditor == null) return;

            Type editorType = typeof(Grasshopper.GUI.GH_DocumentEditor);
            BindingFlags binding = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField;
            FieldInfo field = editorType.GetField("_CanvasToolbar", binding);

            if (field == null) return;

            object fieldInstance = field.GetValue(Instances.DocumentEditor);
            ToolStrip toolstrip = fieldInstance as ToolStrip;
            if (toolstrip == null) return;

            toolstrip.ShowItemToolTips = true;

            // Gắn nút vào Toolbar
            toolstrip.Items.Add(new ToolStripSeparator());

            ToolStripButton btnOpenFolder = new ToolStripButton("📂");
            btnOpenFolder.AutoToolTip = false;
            btnOpenFolder.Font = new System.Drawing.Font("Segoe UI Emoji", 12f, System.Drawing.FontStyle.Regular);
            btnOpenFolder.ForeColor = System.Drawing.Color.Black;
            btnOpenFolder.ToolTipText = "Open Coma Folder";
            btnOpenFolder.Margin = new Padding(0, 1, 1, 2);
            btnOpenFolder.Click += (s, e) => {
                string path = Extension.Instance.ComaFolderSetting;
                if (System.IO.Directory.Exists(path))
                    System.Diagnostics.Process.Start("explorer.exe", path);
            };
            toolstrip.Items.Add(btnOpenFolder);

            ComaButton comaButton = new ComaButton();
            // Ép margin phải = 0 để loại bỏ khoảng cách
            comaButton.Margin = new Padding(0, 1, 0, 2);
            toolstrip.Items.Add(comaButton);

            ComaSearchBox comaSearchBox = new ComaSearchBox(comaButton);
            // Ép margin trái = 0 để dính chặt vào nút Coma
            comaSearchBox.Margin = new Padding(0, 1, 0, 2);
            toolstrip.Items.Add(comaSearchBox);

            ToolStripButton btnClean = new ToolStripButton("🧹");
            btnClean.AutoToolTip = false;
            btnClean.Font = new System.Drawing.Font("Segoe UI Emoji", 9f, System.Drawing.FontStyle.Regular);
            btnClean.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E30022");
            btnClean.ToolTipText = "Remove Unrecognized Components";
            btnClean.Margin = new Padding(0, 1, 1, 2);
            btnClean.Click += BtnClean_Click;
            toolstrip.Items.Add(btnClean);
        }

        private void BtnClean_Click(object sender, EventArgs e)
        {
            GH_Document doc = Instances.ActiveCanvas?.Document;
            if (doc == null) return;
            
            var toRemove = new List<IGH_DocumentObject>();
            foreach (var obj in doc.Objects)
            {
                // Nhận dạng các component trắng (Dummy / Placeholder / Unrecognized)
                if (obj.Name == "Unrecognized Object" || 
                    obj.GetType().Name.Contains("Placeholder") || 
                    obj.GetType().Name.Contains("Dummy"))
                {
                    toRemove.Add(obj);
                }
            }
            
            if (toRemove.Count > 0)
            {
                doc.UndoUtil.RecordRemoveObjectEvent("Remove Unrecognized Objects", toRemove);
                doc.RemoveObjects(toRemove, false);
                Instances.ActiveCanvas.Refresh();
            }
        }


        #region use Eto.forms 
        //private void AppendComa(GH_Canvas canvas)
        //{
        //    Instances.CanvasCreated -= AppendComa;
        //    Type editorType = typeof(Grasshopper.GUI.GH_DocumentEditor);
        //    BindingFlags binding = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField;
        //    FieldInfo field = editorType.GetField("_CanvasToolbar", binding);
        //    object fieldInstance = field.GetValue(Instances.DocumentEditor);

        //    // Tạo một Eto.Forms.ToolBar mới
        //    Eto.Forms.ToolBar etoToolBar = new Eto.Forms.ToolBar();

        //    if (etoToolBar == null)
        //        return;

        //    // Lấy danh sách Items (tương tự như ToolStrip.Items)
        //    var items = etoToolBar.Items;

        //    // Thêm separator
        //    items.Add(new Eto.Forms.SeparatorToolItem());

        //    // Tạo và thêm nút comaButton vào ToolBar
        //    EtoCommaButton etocomaButton = new EtoCommaButton();
        //    items.Add(etocomaButton);

        //    // Gọi FolderWatcher với comaButton
        //    EtoFileExtension.Instance.FolderWaycher(Extension.Instance.ComaFolderSetting, etocomaButton);
        //}
        #endregion
    }
}
