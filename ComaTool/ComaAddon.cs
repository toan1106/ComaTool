using Grasshopper.Kernel;
using System;
using System.Drawing;

namespace CommaTool
{
    public class ComaAddOn : GH_AssemblyInfo
    {
        public override string Name
        {
            get { return "ComaAddOn"; }
        }

        public override Bitmap Icon
        {
            get { return null; }
        }

        public override string Description
        {
            get { return ""; }
        }

        public override Guid Id
        {
            get { return new Guid("1e85428e-52f3-4e5d-be83-9c00a5e8f6e9"); }
        }

        public override string AuthorName
        {
            get { return "Coma"; }
        }

        public override string AuthorContact
        {
            get { return ""; }
        }
    }
}
