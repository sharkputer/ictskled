using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon
{
    public static class RequestInfo
    {
        public static class ToLEDServer
        {
            public enum Code
            {
                NonMatch = 0,
                GetIlligalParkingDevice = 1000,
                GetIlligalParkingSite = 1001,
                GetSmartPlatformDevice = 2000,
                GetSmartPlatformSite = 2001,
                GetGroup = 3000,
            }

            public static class JsonKey
            {
                public static readonly string Code = "code";
            }

            public static Code GetCode(string code)
            {
                Code ret = Code.NonMatch;

                try
                {
                    switch (int.Parse(code))
                    {
                        case (int)Code.GetIlligalParkingDevice:
                            {
                                ret = Code.GetIlligalParkingDevice;
                                break;
                            }
                        case (int)Code.GetIlligalParkingSite:
                            {
                                ret = Code.GetIlligalParkingSite;
                                break;
                            }
                        case (int)Code.GetSmartPlatformDevice:
                            {
                                ret = Code.GetSmartPlatformDevice;
                                break;
                            }
                        case (int)Code.GetSmartPlatformSite:
                            {
                                ret = Code.GetSmartPlatformSite;
                                break;
                            }
                        case (int)Code.GetGroup:
                            {
                                ret = Code.GetGroup;
                                break;
                            }
                    }
                }
                catch
                {
                    ret = Code.NonMatch;
                }

                return ret;
            }

            public static string BaseURL(string IP, int Port) { return $"http://{IP}:{Port}/"; }
            public static string ContorlURL(string IP, int Port) { return $"{BaseURL(IP, Port)}ReqControl"; }
        }
    }

    public static class ResponseInfo
    {
        public static class FromLEDServer
        {
            public static class ResControl
            {
                public enum Code
                {
                    Success = 0,
                    RequestError = 1,
                    NonMatchCode = 2,
                }

                public static class JsonKey
                {
                    public static readonly string DataArray = "data_array";
                }

                public static JObject GetResult(Code code)
                {
                    JObject Json = new JObject();
                    Json["result_code"] = (int)code;
                    Json["result_desc"] = code.ToString();

                    return Json;
                }

                public static JObject GetResult(Code code, Exception ex)
                {
                    JObject Json = new JObject();
                    Json["result_code"] = code.ToString();
                    Json["result_desc"] = ex.Message;

                    return Json;
                }
            }
        }
    }
}
