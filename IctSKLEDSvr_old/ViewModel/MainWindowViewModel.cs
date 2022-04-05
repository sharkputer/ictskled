using IctSkCommon;
using IctSkCommon.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WatsonWebserver;

namespace IctSKLEDSvr.ViewModel
{
    public class MainWindowViewModel : Notifier
    {
        #region [ Prop ]

        #endregion

        Server WebServer = null;

        #region [ WebSvr ]

        #region [ Rep ]

        static async Task HomeIndex(HttpContext ctx)
        {
            LogFile.WriteLog($"Request Default", "Request");
            ctx.Response.StatusCode = 200;
            ctx.Response.StatusDescription = "OK";

            string Name = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
            await ctx.Response.Send($"{Name} is running !!!!");
        }

        async Task ReqLPR(HttpContext ctx)
        {
            JObject ReqOrg = JObject.Parse(ctx.Request.DataAsString);
            try
            {
                DoLPRProc(ReqOrg.ToString());
            }
            catch (Exception ex)
            {
                LogFile.WriteLog($"_MAMConn_MessageReceived\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Req)\n{ReqOrg.ToString()}", "WebServer");
                return;
            }
            finally
            {
                JObject Resp = new JObject();
                Resp["result_code"] = "0";
                Resp["result_desc"] = "success";

                ctx.Response.StatusCode = 200;
                ctx.Response.StatusDescription = "OK";
                await ctx.Response.Send(Resp.ToString());
            }
        }

        #endregion

        public void CreateWebServer()
        {
            int port = GlobalVariable.Instance().LPRSvrPort;

            WebServer = new Server(IctSkCommon.Utils.IctSkUtils.GetMyIP(), port, false, HomeIndex);
            WebServer.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqLPR(.*)$"), ReqLPR);

            WebServer.Start();

        }

        public void DestroyWebServer()
        {
            if (WebServer != null)
            {
                WebServer.Stop();
                WebServer.Dispose();
            }
        }

        #endregion

        public void Init()
        {
            CreateWebServer();
        }

        public void Deinit()
        {
            DestroyWebServer();
        }

        public MainWindowViewModel()
        {

        }
    }
}
