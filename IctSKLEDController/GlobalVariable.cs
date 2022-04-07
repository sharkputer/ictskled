using IctSkCommon;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using IctSKLEDController.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        ObservableCollection<GroupInfo> _GroupInfos;
        public ObservableCollection<GroupInfo> GroupInfos
        {
            get { return (this._GroupInfos) ?? (this._GroupInfos = new ObservableCollection<GroupInfo>()); }
        }

        ObservableCollection<SiteInfo> _SiteInfos;
        public ObservableCollection<SiteInfo> SiteInfos
        {
            get { return (this._SiteInfos) ?? (this._SiteInfos = new ObservableCollection<SiteInfo>()); }
        }

        ObservableCollection<DeviceInfo> _DeviceInfos;
        public ObservableCollection<DeviceInfo> DeviceInfos
        {
            get { return (this._DeviceInfos) ?? (this._DeviceInfos = new ObservableCollection<DeviceInfo>()); }
        }

        SystemInfo _SysInfo;
        public SystemInfo SysInfo
        {
            get { return (this._SysInfo) ?? (this._SysInfo = new SystemInfo()); }
        }

        #endregion

        #region [ Func ]

        #endregion

        public void Init()
        {

        }

        public void Deinit()
        {

        }

        public GlobalVariable()
        {

        }
    }
}
