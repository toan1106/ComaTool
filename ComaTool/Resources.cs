using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Resources;

namespace Comma.GH.Container
{
    internal class Resources
    {
        private static ResourceManager resourceMan;
        private static CultureInfo resourceCulture;
        internal Resources()
        {

        }
        internal static ResourceManager ResourceManager
        {
            get
            {
                if (Resources.resourceMan == null)
                {
                    ResourceManager resourceManager = new ResourceManager("Comma.GH.Container.Properties.Resources", typeof(Resources).Assembly);
                    Resources.resourceMan = resourceManager;
                }
                return Resources.resourceMan;
            }
        }
        internal static CultureInfo Culture
        {
            get
            {
                return Resources.resourceCulture;
            }
            set
            {
                Resources.resourceCulture = value;
            }
        }
        internal static Bitmap IconClosed
        {
            get
            {
                object @object = Resources.ResourceManager.GetObject("CommaBox", Resources.resourceCulture);
                return (Bitmap)@object;
            }
        }
        internal static Bitmap IconOpen
        {
            get
            {
                object @object = Resources.ResourceManager.GetObject("CommaBox", Resources.resourceCulture);
                return (Bitmap)@object;
            }
        }
    }
}
