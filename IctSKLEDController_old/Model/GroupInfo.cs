using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDController.Model
{
    public class GroupInfo : TreeItemInfo
    {
        #region [ Prop ]

        public int GroupID;

        public int ParentGroupID;

        public GroupInfo ParentGruop = null;

        public List<string> FloorInfo = new List<string>();

        public string AddrOld;

        public string AddrNew;

        public string Desc;

        public DateTime RegDateTime;

        public DateTime ModDateTime;

        #endregion

        public GroupInfo()
        {
            Type = TreeItemType.Group;
        }



    }

    

    
}
