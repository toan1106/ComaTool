using Grasshopper.Kernel;
using System;
using System.Drawing;

namespace Comma.GH.Container
{
    public class ComaAddOn : GH_AssemblyInfo
    {
        public override string Name
        {
            get { return "CommaAddOn"; }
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
            get { return new Guid("be495087-a6e7-40b6-9c34-7d217e3cd969"); }
        }

        public override string AuthorName
        {
            get { return "Comma"; }
        }

        public override string AuthorContact
        {
            get { return ""; }
        }
    }
}
