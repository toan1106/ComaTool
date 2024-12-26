using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommaTool
{
    public partial class FormSelectDefinition1 : Form
    {
        private ComaButton ComaOwner;
        public FormSelectDefinition1(ComaButton BBB)
        {
            ComaOwner = BBB;
            InitializeComponent();
            this.TextBox_DefName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.TextBox_DefName.AutoCompleteSource = AutoCompleteSource.CustomSource;

            AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
            autoCompleteCollection.AddRange(ComaOwner.Commafilenames.ToArray());
            this.TextBox_DefName.AutoCompleteCustomSource = autoCompleteCollection;
        }
    }
}
