using IctSkCommon;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon.Model
{
    public class EventSignInfo : Notifier
    {
        #region [ Prop ]

        public string AllJsonPath { get; set; }
        public string EventJsonPath { get; set; }
        public string BackgroundImagePath { get; set; }

        public JObject AllJsonTemp { get; set; }
        public JObject EventJsonTemp { get; set; }
        public byte[] BackgroundImageTemp { get; set; }

        JObject _AllJson = null;
        public JObject AllJson
        {
            get
            {
                if (_AllJson == null)
                {
                    try { _AllJson = JObject.Parse(File.ReadAllText(AllJsonPath)); }
                    catch { _AllJson = JObject.Parse(PathInfo.Resource.BaseAllJson); }
                }

                return _AllJson;
            }
            set { File.WriteAllText(AllJsonPath, value.ToString() ?? new JObject().ToString()); }
        }

        JObject _EventJson = null;
        public JObject EventJson
        {
            get
            {
                if (_EventJson == null)
                {
                    try { _EventJson = JObject.Parse(File.ReadAllText(EventJsonPath)); }
                    catch { _EventJson = JObject.Parse(PathInfo.Resource.BaseEventArea); }
                }

                return _EventJson;
            }
            set { File.WriteAllText(EventJsonPath, value.ToString() ?? new JObject().ToString()); }
        }

        byte[] _BackgroundImage = null;
        public byte[] BackgroundImage
        {
            get
            {
                if (_BackgroundImage == null)
                {
                    try { _BackgroundImage = File.ReadAllBytes(BackgroundImagePath); }
                    catch { _BackgroundImage = PathInfo.Resource.BaseBackground; }
                }

                return _BackgroundImage;
            }
            set { File.WriteAllBytes(BackgroundImagePath, value); }
        }

        #endregion

        #region [ Func ]

        public void SaveTemp()
        {
            AllJson = AllJsonTemp;
            EventJson = EventJsonTemp;
            BackgroundImage = BackgroundImageTemp;

            ClearValues();
        }

        public void ClearValues()
        {
            ClearTemp();
            RefreshData();
        }

        public void ClearTemp()
        {
            AllJsonTemp.RemoveAll();
            EventJsonTemp.RemoveAll();
            BackgroundImageTemp = null;
        }

        public void RefreshData()
        {
            _AllJson = null;
            _EventJson = null;
            _BackgroundImage = null;
        }

        #endregion

        public EventSignInfo(string alljsonpath, string eventjsonpath, string backgroundimagepath)
        {
            AllJsonPath = alljsonpath;
            EventJsonPath = eventjsonpath;
            BackgroundImagePath = backgroundimagepath;
        }
    }
}
