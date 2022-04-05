using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDController.Model
{
    public class DeviceInfo : TreeItemInfo
    {
        #region [ Prop ]

        public SiteInfo Site = null;

        #endregion

        public DeviceInfo(SiteInfo site)
        {
            Type = TreeItemType.Device;
            Site = site;
        }
    }
}
