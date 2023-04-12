using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon
{
    public static class PathInfo
    {
        public static class Resource
        {
            public static JObject ExampleAllData
            {
                get
                {
                    return JObject.Parse(GetEmbeddedResource("ExampleData.json"));
                }
            }

            public static string BaseAllJson
            {
                get
                {
                    return GetEmbeddedResource("BaseAllJson.json");
                }
            }

            public static string BaseEventArea
            {
                get
                {
                    return GetEmbeddedResource("BaseEventArea.json");
                }
            }

            public static byte[] BaseBackground
            {
                get
                {
                    return GetEmbeddedResourceToBytes("BaseBackground.png");
                }
            }

            static byte[] GetEmbeddedResourceToBytes(/*string namespacename,*/ string filename)
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceName = "IctSKLEDCommon.Resource" + "." + filename;

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (MemoryStream ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    return ms.ToArray();
                }
            }

            static string GetEmbeddedResource(/*string namespacename,*/ string filename)
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceName = "IctSKLEDCommon.Resource" + "." + filename;

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    string result = reader.ReadToEnd();
                    return result;
                }
            }
        }
    }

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

        public CultureInfo CurrentCulture = new CultureInfo("ko-KR");

        #endregion

        public GlobalVariable()
        {

        }
    }
}
