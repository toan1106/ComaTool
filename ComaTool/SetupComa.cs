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

namespace ComaTool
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
            Type editorType = typeof(Grasshopper.GUI.GH_DocumentEditor);
            BindingFlags binding = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField;
            FieldInfo field = editorType.GetField("_CanvasToolbar", binding);
            object fieldInstance = field.GetValue(Instances.DocumentEditor);
            //ToolStrip toolstrip = fieldInstance as ToolStrip;
            //if (toolstrip == null)
            //    return;
            //var g = toolstrip.Items;
            //toolstrip.Items.Add(new ToolStripSeparator());
            //toolstrip.Items.Add(new ComaButton());

            //toolstrip.Items.Add(new ToolStripSeparator());
            //toolstrip.Items.Add(new ComaButton());
            //FieldInfo field = editorType.GetField("_Canvas", binding);
            //object fieldInstance = field.GetValue(Instances.DocumentEditor);
            GH_Canvas _canvas = Instances.DocumentEditor.Controls[0].Controls[0] as GH_Canvas;
            var h = _canvas.Controls;
        }
    }
}
