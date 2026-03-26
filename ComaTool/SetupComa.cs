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

        private void AppendComa(GH_Canvas canvas)
        {
            // Hủy đăng ký event để hàm này chỉ chạy 1 lần duy nhất lúc khởi động
            Instances.CanvasCreated -= AppendComa;

            // Chờ DocumentEditor sẵn sàng, nếu chưa có thì thoát (Tránh crash)
            if (Instances.DocumentEditor == null) return;

            // Reflection để chọc ngoáy vào Toolbar của Grasshopper
            Type editorType = typeof(Grasshopper.GUI.GH_DocumentEditor);
            BindingFlags binding = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField;
            FieldInfo field = editorType.GetField("_CanvasToolbar", binding);

            if (field == null) return; // Bảo vệ an toàn nếu Rhino đổi tên biến nội bộ

            object fieldInstance = field.GetValue(Instances.DocumentEditor);
            ToolStrip toolstrip = fieldInstance as ToolStrip;
            if (toolstrip == null) return;

            // Thêm nút ComaButton vào Toolbar
            toolstrip.Items.Add(new ToolStripSeparator());
            ComaButton comaButton = new ComaButton();
            toolstrip.Items.Add(comaButton);

            // ==========================================
            // BƯỚC 1: KÍCH HOẠT WATCHER (CHỈ BẮT FILE MỚI TRONG TƯƠNG LAI)
            // ==========================================
            FileExtension.Instance.FolderWaycher(Extension.Instance.ComaFolderSetting, comaButton);

            // ==========================================
            // BƯỚC 2: QUÉT & LOAD TẤT CẢ FILE ĐÃ CÓ TỪ TRƯỚC (QUAN TRỌNG Nhất!)
            // ==========================================
            if (System.IO.Directory.Exists(Extension.Instance.ComaFolderSetting))
            {
                string[] existingFiles = System.IO.Directory.GetFiles(Extension.Instance.ComaFolderSetting, "*.xml");
                foreach (string filePath in existingFiles)
                {
                    System.IO.FileInfo fileInfo = new System.IO.FileInfo(filePath);
                    string[] split = fileInfo.Name.Split('.');

                    // File của bạn luôn có cấu trúc: Tên.TabName.ItemName.xml (Split ra ít nhất 3 mảng)
                    if (split.Length >= 3)
                    {
                        // Gọi lại hàm dùng chung đã viết ở class FileExtension
                        // Nó sẽ tự động phân loại đây là file Fragment cũ hay file Archive mới
                        FileExtension.Instance.SafeLoadItem(filePath, split[1], split[2]);
                    }
                }
            }
            //GH_DocumentEditor editor = Instances.DocumentEditor;
            //if (editor == null)
            //{
            //    return;
            //}
            //else
            //{
            //    MenuStrip toolbar = editor.MainMenuStrip;
            //    toolbar.Items.Add(new ComaButton());
            //}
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
