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

namespace ComaTool
{
    public class SetupComa : GH_AssemblyPriority
    {
        public override GH_LoadingInstruction PriorityLoad()
        {
            Instances.CanvasCreated += AppendComa;
            GH_SettingsServer settings = new GH_SettingsServer("Coma", true);
            settings.SetValue("Value A", "A");
            settings.SetValue("Value B", 56.2);
            settings.SetValue("Value c", 56.2);
            settings.WritePersistentSettings();
            return GH_LoadingInstruction.Proceed;
        }

        private void AppendComa(GH_Canvas canvas)
        {
            Instances.CanvasCreated -= AppendComa;
            Type editorType = typeof(Grasshopper.GUI.GH_DocumentEditor);
            BindingFlags binding = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField;
            FieldInfo field = editorType.GetField("_CanvasToolbar", binding);
            object fieldInstance = field.GetValue(Instances.DocumentEditor);
            ToolStrip toolstrip = fieldInstance as ToolStrip;
            if (toolstrip == null)
                return;
            var g = toolstrip.Items;
            toolstrip.Items.Add(new ToolStripSeparator());
            toolstrip.Items.Add(new ComaButton());
            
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
    }
}
