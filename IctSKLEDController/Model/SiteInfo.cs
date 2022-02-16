using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDController.Model
{
    public class SiteInfo : TreeItemInfo
    {
        #region [ Prop ]

        public GroupInfo Group = null;

        #endregion

        public SiteInfo(GroupInfo group)
        {
            Type = TreeItemType.Site;
            Group = group;
        }
    }
}
