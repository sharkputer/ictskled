using IctSKLEDController.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDController
{
    public class GlobalVariable
    {
        #region [ Singleton ]

        private static GlobalVariable _Instance;
        private static readonly object locker = new object();

        public static GlobalVariable Instance()
        {
            lock (locker)
            {
                if (_Instance == null)
                    _Instance = new GlobalVariable();

                return _Instance;
            }
        }
        #endregion

        #region [ Prop ]

        public ObservableCollection<TreeItemInfo> Groups = new ObservableCollection<TreeItemInfo>();

        #endregion

        public GlobalVariable()
        {

        }

        public void Init()
        {

            GroupInfo Root = new GroupInfo();
            Root.Name = "관리 리스트";
            Root.Type = TreeItemType.User;

            Groups.Add(Root);

            for (int i = 0; i < 10; i++)
            {
                GroupInfo t_item = new GroupInfo();
                t_item.Name = $"Site {i}";
                t_item.RegDateTime = DateTime.Now;
                t_item.FloorInfo.Add(Root.Name);
                t_item.ParentGruop = Root;

                for (int j = 0; j < 5; j++)
                {
                    SiteInfo s_item = new SiteInfo(t_item);
                    s_item.Name = $"Sub {i}_{j}";
                    



                    for (int h = 0; h < 5; h++)
                    {
                        DeviceInfo ss_item = new DeviceInfo(s_item);
                        ss_item.Name = $"Sub {i}_{j}_{h}";
                        s_item.SubItems.Add(ss_item);
                    }

                    t_item.SubItems.Add(s_item);
                }

                Root.SubItems.Add(t_item);
            }
        }

        public void Deinit()
        {

        }

        public ResultHttp SendSvr()
        {
            return new ResultHttp();
        }
    }

    public class ResultHttp
    {
        public bool SendOK = true;
        public string ResultCode = "";
        public string ResultMsg = "";
    }

}
