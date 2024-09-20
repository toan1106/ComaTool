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

namespace CommaTool
{
    public class SetupComa : GH_AssemblyPriority
    {
        public override GH_LoadingInstruction PriorityLoad()
        {
            Instances.CanvasCreated += AppendComa;
            return GH_LoadingInstruction.Proceed;
        }

        //private void AppendComa(GH_Canvas canvas)
        //{
        //    Instances.CanvasCreated -= AppendComa;
        //    Type editorType = typeof(Grasshopper.GUI.GH_DocumentEditor);
        //    BindingFlags binding = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField;
        //    FieldInfo field = editorType.GetField("_CanvasToolbar", binding);
        //    object fieldInstance = field.GetValue(Instances.DocumentEditor);
        //    ToolStrip toolstrip = fieldInstance as ToolStrip;
        //    if (toolstrip == null)
        //        return;
        //    var g = toolstrip.Items;
        //    toolstrip.Items.Add(new ToolStripSeparator());
        //    ComaButton comaButton = new ComaButton();
        //    toolstrip.Items.Add(comaButton);
        //    FileExtension.Instance.FolderWaycher(Extension.Instance.ComaFolderSetting,comaButton);
        //    //GH_DocumentEditor editor = Instances.DocumentEditor;
        //    //if (editor == null)
        //    //{
        //    //    return;
        //    //}
        //    //else
        //    //{
        //    //    MenuStrip toolbar = editor.MainMenuStrip;
        //    //    toolbar.Items.Add(new ComaButton());
        //    //}
        //}


        #region use Eto.forms 
        private void AppendComa(GH_Canvas canvas)
        {
            Instances.CanvasCreated -= AppendComa;
            Type editorType = typeof(Grasshopper.GUI.GH_DocumentEditor);
            BindingFlags binding = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField;
            FieldInfo field = editorType.GetField("_CanvasToolbar", binding);
            object fieldInstance = field.GetValue(Instances.DocumentEditor);

            // Chuyển từ ToolStrip sang Eto.Forms.ToolBar
            Eto.Forms.ToolBar toolbar = fieldInstance as Eto.Forms.ToolBar;

            if (toolbar != null)
                return;

            // Lấy danh sách Items (tương tự như ToolStrip.Items)
            var items = toolbar.Items;

            // Thêm separator
            items.Add(new Eto.Forms.SeparatorToolItem());

            // Tạo và thêm nút comaButton vào ToolBar
            EtoCommaButton etocomaButton = new EtoCommaButton();
            items.Add(etocomaButton);

            // Gọi FolderWatcher với comaButton
            EtoFileExtension.Instance.FolderWaycher(Extension.Instance.ComaFolderSetting, etocomaButton);
        }
        #endregion
    }
}
