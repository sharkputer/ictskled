using HttpMultipartParser;
using IctSkCommon;
using IctSkCommon.LED;
using IctSkCommon.Utils;
using IctSKLEDDisplay.Model.EventInfo;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using WatsonWebserver;

namespace IctSKLEDDisplay.Model
{
    public class ServerInfo : Notifier
    {
        #region [ Prop ]

        Server WebSvr = null;

        public string IP = "";
        public int Port = 0;

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        [JsonIgnore]
        public string DefaultURL
        {
            get { return $"http://{IP}:{Port}"; }
        }

        bool _IsActivate = false;
        public bool IsActivate
        {
            get { return _IsActivate; }
            set
            {
                _IsActivate = value;

                if (_IsActivate)
                {
                    CreateServer();
                }
                else
                {
                    DestroyServer();
                }

                OnPropertyChanged("IsActivate");
            }
        }

        string _Msg = "준비중";
        public string Msg
        {
            get { return _Msg; }
            set
            {
                _Msg = value;
                //Log($"(Msg)\n{value}");
                OnPropertyChanged("Msg");
            }
        }

        ObservableCollection<ServerScreenInfo> _ServerScreenInfos = new ObservableCollection<ServerScreenInfo>();
        public ObservableCollection<ServerScreenInfo> ServerScreenInfos
        {
            get
            {
                ObservableCollection<ServerScreenInfo> Temp = new ObservableCollection<ServerScreenInfo>();

                foreach (ScreenInfo screen in GlobalVariable.Instance().ScreenInfos)
                {
                    ServerScreenInfo ssinfo = new ServerScreenInfo();
                    ssinfo.Screen = screen;
                    ssinfo.IsActivate = _ServerScreenInfos.FirstOrDefault(x => x.Screen == screen)?.IsActivate ?? true;
                    Temp.Add(ssinfo);
                }

                _ServerScreenInfos = Temp;

                return _ServerScreenInfos;
            }
            set { _ServerScreenInfos = value; OnPropertyChanged("ServerScreenInfos"); }
        }

        public class ServerScreenInfo : Notifier
        {
            #region [ Prop ]

            ScreenInfo _Screen = null;
            [JsonIgnore]
            public ScreenInfo Screen
            {
                get { return _Screen; }
                set { _Screen = value; OnPropertyChanged("Screen"); }
            }

            public string ScreenName
            {
                get { return Screen.Name; }
                //set { Screen = GlobalVariable.Instance().ScreenInfos.First(x => x.Name == value); }
            }

            bool _IsActivate = true;
            public bool IsActivate
            {
                get { return _IsActivate; }
                set
                {
                    _IsActivate = value;

                    if (_IsActivate)
                    {

                    }
                    else
                    {

                    }

                    OnPropertyChanged("IsActivate");
                }
            }

            #endregion

            //public ServerScreenInfo(ScreenInfo Screen)
            //{
            //    this.Screen = Screen;
            //}
        }

        ObservableCollection<EventState> _EventStates = new ObservableCollection<EventState>();
        public ObservableCollection<EventState> EventStates
        {
            get { return _EventStates; }
            set { _EventStates = value; OnPropertyChanged("EventStates"); }
        }

        public class EventState : Notifier
        {
            EventInfo.Data.RequestInfo.EventCodeType _EventCode = EventInfo.Data.RequestInfo.EventCodeType.None;
            public EventInfo.Data.RequestInfo.EventCodeType EventCode
            {
                get { return _EventCode; }
                set { _EventCode = value; OnPropertyChanged("EventCode"); }
            }

            bool _IsActivate = false;
            public bool IsActivate
            {
                get { return _IsActivate; }
                set { _IsActivate = value; OnPropertyChanged("IsActivate"); }
            }
        }

        #endregion

        #region [ Evt ]



        #endregion

        #region [ Web ]

        #region [ Req ] 

        string ReqControl_ModBasicPicture(JObject ReqJson)
        {
            string signcount = ReqJson[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignCount].ToString();

            if (signcount == null) { throw new Exception("No Sign Count"); }


            JObject serializeinfos = new JObject();
            serializeinfos["count"] = signcount;

            Dictionary<string, byte[]> signs = new Dictionary<string, byte[]>();

            for (int i = 0; i < int.Parse(signcount); i++)
            {
                JObject fileinfo = JObject.Parse(ReqJson[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignIndex(i)].ToString());

                FileInfo fi = new FileInfo(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignFileName].ToString());
                signs.Add($"{i}{fi.Extension}", Convert.FromBase64String(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignFileBase64].ToString()));

                serializeinfos[i.ToString()] = JObject.Parse(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignSerialize].ToString());
            }

            Thread thread = new Thread(() =>
            {
                ModBasicPicture(serializeinfos.ToString(), signs);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }

        string ReqControl_StopSignalPicture(JObject ReqJson)
        {
            string signcount = ReqJson[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignCount].ToString();

            if (signcount == null) { throw new Exception("No Sign Count"); }


            JObject serializeinfos = new JObject();
            serializeinfos["count"] = signcount;

            Dictionary<string, byte[]> signs = new Dictionary<string, byte[]>();

            for (int i = 0; i < int.Parse(signcount); i++)
            {
                JObject fileinfo = JObject.Parse(ReqJson[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignIndex(i)].ToString());

                FileInfo fi = new FileInfo(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignFileName].ToString());
                signs.Add($"{i}{fi.Extension}", Convert.FromBase64String(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignFileBase64].ToString()));

                serializeinfos[i.ToString()] = JObject.Parse(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignSerialize].ToString());
            }

            Thread thread = new Thread(() =>
            {
                ModStopSignalPicture(serializeinfos.ToString(), signs);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }

        string ReqControl_NoIntrudeCarPicture(JObject ReqJson)
        {
            string signcount = ReqJson[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignCount].ToString();

            if (signcount == null) { throw new Exception("No Sign Count"); }


            JObject serializeinfos = new JObject();
            serializeinfos["count"] = signcount;

            Dictionary<string, byte[]> signs = new Dictionary<string, byte[]>();

            for (int i = 0; i < int.Parse(signcount); i++)
            {
                JObject fileinfo = JObject.Parse(ReqJson[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignIndex(i)].ToString());

                FileInfo fi = new FileInfo(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignFileName].ToString());
                signs.Add($"{i}{fi.Extension}", Convert.FromBase64String(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignFileBase64].ToString()));

                serializeinfos[i.ToString()] = JObject.Parse(fileinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.SignSerialize].ToString());
            }

            Thread thread = new Thread(() =>
            {
                ModNoIntrudeCarPicture(serializeinfos.ToString(), signs);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }

        string ReqControl_EventSign(JObject ReqJson)
        {
            Thread thread = new Thread(() =>
            {
                ModEventSigne(ReqJson);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }

        string ReqControl_Brightness(JObject ReqJson)
        {
            Thread thread = new Thread(() =>
            {
                ModBrightness(ReqJson);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }

        string ReqControl_Event(JObject ReqJson)
        {
            Thread thread = new Thread(() =>
            {
                ModEvent(ReqJson);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }

        string ReqControl_EventStopLine(JObject ReqJson)
        {
            Thread thread = new Thread(() =>
            {
                ModEventStopLine(ReqJson);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }

        string ReqControl_EventDFS(JObject ReqJson)
        {
            Thread thread = new Thread(() =>
            {
                ModEventDFS(ReqJson);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }

        string ReqControl_EventIlligalParking(JObject ReqJson)
        {
            Thread thread = new Thread(() =>
            {
                ModEventIlligalParking(ReqJson);
            });

            thread.IsBackground = true;
            thread.Start();

            JObject Json = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success);
            return Json.ToString();
        }


        async Task HomeIndex(HttpContext ctx)
        {
            Log($"(Request Default)\nRequest from {ctx.Request.Source.IpAddress}:{ctx.Request.Source.Port}");
            ctx.Response.StatusCode = 200;
            ctx.Response.StatusDescription = "OK";

            string Name = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
            await ctx.Response.Send($"{Name} is running !!!!");
        }

        async Task ReqLED(HttpContext ctx)
        {
            string Request = ctx.Request.DataAsString;
            string Response = "";
            try
            {
                EventInfo.Data data = new EventInfo.Data(Request, EventStates.ToList());
                Response = data.Response.ToString();

                Log($"(ReqLED Push Event)\nRequest from {ctx.Request.Source.IpAddress}:{ctx.Request.Source.Port}");

                if (data.ReqConfirm == EventInfo.Data.RequestConfirmType.Success)
                {
                    foreach (ServerScreenInfo SSInfo in ServerScreenInfos)
                    {
                        if (SSInfo.IsActivate &&
                            SSInfo.Screen.IsActivate)
                            SSInfo.Screen.EventDataQueue.Enqueue(data);
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"ReqLED\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{Request}");
                return;
            }
            finally
            {
                ctx.Response.StatusCode = 200;
                ctx.Response.StatusDescription = "OK";
                await ctx.Response.Send(Response);
            }
        }

        async Task ReqControl(HttpContext ctx)
        {
            string Request = ctx.Request.DataAsString;
            string Response = "ReqControl";
            try
            {
                JObject JReq = JObject.Parse(Request);

                Log($"(ReqControl Push)\nRequest from {ctx.Request.Source.IpAddress}:{ctx.Request.Source.Port}\nEvent Code : {JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code].ToString()}");


                switch (PCLED.RequestInfo.ToLEDDisplay.GetCode(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code].ToString()))
                {
                    case PCLED.RequestInfo.ToLEDDisplay.Code.CheckProgram:
                        {
                            Response = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.Success).ToString();
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModBasicPicture:
                        {
                            Response = ReqControl_ModBasicPicture(JReq);
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModStopSignalPicture:
                        {
                            Response = ReqControl_StopSignalPicture(JReq);
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModNoIntrudeCarPicture:
                        {
                            Response = ReqControl_NoIntrudeCarPicture(JReq);
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModStopLineEventSign:
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModDFSEventSign:
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModDFSWarningEventSign:
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModIlligalParkingEventSign:
                        {
                            Response = ReqControl_EventSign(JReq);
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModBrightness:
                        {
                            Response = ReqControl_Brightness(JReq);
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModEvent:
                        {
                            Response = ReqControl_Event(JReq);
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModEventStopLine:
                        {
                            Response = ReqControl_EventStopLine(JReq);
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModEventDFS:
                        {
                            Response = ReqControl_EventDFS(JReq);
                            break;
                        }
                    case PCLED.RequestInfo.ToLEDDisplay.Code.ModEventIlligalParking:
                        {
                            Response = ReqControl_EventIlligalParking(JReq);
                            break;
                        }
                }


            }
            catch (Exception ex)
            {
                Response = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.RequestError, ex).ToString();

                Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{Request}");
                return;
            }
            finally
            {
                ctx.Response.StatusCode = 200;
                ctx.Response.StatusDescription = "OK";
                await ctx.Response.Send(Response);
            }
        }

        async Task ReqImage(HttpContext ctx)
        {
            string Request = ctx.Request.DataAsString;
            byte[] Response = null;
            try
            {
                //JObject JReq = JObject.Parse(Request);

                //Log($"(ReqControl Push)\nRequest from {ctx.Request.Source.IpAddress}:{ctx.Request.Source.Port}\nEvent Code : {JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code].ToString()}");


                //Response = ServerScreenInfos[0].Screen.GetFrameImage();
                Rectangle? led_rect = null;

                try
                {
                    if (ServerScreenInfos[0].IsActivate)
                    {
                        int x = ServerScreenInfos[0].Screen.ScreenRect.ScreenRect.X + ServerScreenInfos[0].Screen.ScreenRect.MonitorRect.X;
                        int y = ServerScreenInfos[0].Screen.ScreenRect.ScreenRect.Y + ServerScreenInfos[0].Screen.ScreenRect.MonitorRect.Y;
                        int width = ServerScreenInfos[0].Screen.ScreenRect.ScreenRect.Width;
                        int height = ServerScreenInfos[0].Screen.ScreenRect.ScreenRect.Height;
                        led_rect = new Rectangle(x, y, width, height);
                    }
                        
                }
                catch
                {
                    led_rect = null;
                }

                // 주화면의 크기 정보 읽기
                Rectangle rect = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
                // 2nd screen = Screen.AllScreens[1]

                // 픽셀 포맷 정보 얻기 (Optional)
                int bitsPerPixel = System.Windows.Forms.Screen.PrimaryScreen.BitsPerPixel;
                PixelFormat pixelFormat = PixelFormat.Format32bppArgb;
                if (bitsPerPixel <= 16)
                {
                    pixelFormat = PixelFormat.Format16bppRgb565;
                }
                if (bitsPerPixel == 24)
                {
                    pixelFormat = PixelFormat.Format24bppRgb;
                }

                // 화면 크기만큼의 Bitmap 생성
                Bitmap bmp = null;

                if (led_rect != null)
                    bmp = new Bitmap(led_rect.Value.Width, led_rect.Value.Height, pixelFormat);
                else
                    bmp = new Bitmap(rect.Width, rect.Height, pixelFormat);


                // Bitmap 이미지 변경을 위해 Graphics 객체 생성
                using (Graphics gr = Graphics.FromImage(bmp))
                {
                    // 화면을 그대로 카피해서 Bitmap 메모리에 저장
                    if (led_rect != null)
                        gr.CopyFromScreen(led_rect.Value.Left, led_rect.Value.Top, 0, 0, led_rect.Value.Size);
                    else
                        gr.CopyFromScreen(rect.Left, rect.Top, 0, 0, rect.Size);
                }

                MemoryStream stream = new MemoryStream();
                bmp.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                Response = stream.ToArray();
                stream.Close();
                stream.Dispose();


                // Bitmap 데이타를 파일로 저장
                //bmp.Save(outputFilename);
                //bmp.Dispose();


            }
            catch (Exception ex)
            {
                //Response = PCLED.ResponseInfo.FromLEDDisplay.GetResult(PCLED.ResponseInfo.FromLEDDisplay.Code.RequestError, ex).ToString();

                Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{Request}");
                return;
            }
            finally
            {
                ctx.Response.StatusCode = 200;
                ctx.Response.StatusDescription = "OK";
                await ctx.Response.Send(Response);
            }
        }


        #endregion

        void CreateServer()
        {
            WebSvr = new Server(IP, Port, false, HomeIndex);
            WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/(.*)$"), ReqLED);
            WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqControl(.*)$"), ReqControl);
            WebSvr.Routes.Dynamic.Add(HttpMethod.GET, new Regex(@"^/ReqImage(.*)$"), ReqImage);

            WebSvr.Start();

            Msg = "서버 동작을 시작하였습니다.";
        }

        void DestroyServer()
        {
            if (WebSvr != null)
            {
                WebSvr.Stop();
                WebSvr.Dispose();
                WebSvr = null;
            }

            Msg = "서버 동작을 정지하였습니다.";
        }

        #endregion

        #region [ Func ]

        public void CreateDatas()
        {
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Server.Folder(Name));
            PathInfo.ConfirmAndCreateFile(PathInfo.Root.Server.ServerInfoJson(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Server.TempFolder(Name));

            SaveInfoJson();
        }

        public void SaveAll()
        {
            SaveInfoJson();
        }

        void SaveInfoJson()
        {
            string Json = JsonConvert.SerializeObject(this, Formatting.Indented);
            PathInfo.WriteNewFile(PathInfo.Root.Server.ServerInfoJson(Name), Json);
        }

        public void RemoveAll()
        {
            Deinit();

            PathInfo.ConfirmAndDeleteFolder(PathInfo.Root.Server.Folder(Name));
        }

        public void ModBasicPicture(/*JObject ReqJson*/string serializeinfos, Dictionary<string, byte[]> signs)
        {     
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;

                        screen.ClearBasicPictures();
                        string BasicPictureFolder = PathInfo.Root.Screen.BasicPictureFolder(screen.Name);

                        File.WriteAllText(PathInfo.Root.Screen.BasicPictureInfoJson(screen.Name), serializeinfos.ToString());

                        foreach (var sign in signs)
                        {
                            File.WriteAllBytes($@"{BasicPictureFolder}\{sign.Key}", sign.Value);
                        }

                        screen.LoadBasicPictures();
                        screen.IsActivate = IsActivate;
                        
                    }
                    catch (Exception ex)
                    {
                        svrscreen.Screen.BasicPictureExceptionDoProc();
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }            
            }
        }

        public void ModNoIntrudeCarPicture(/*JObject ReqJson*/string serializeinfos, Dictionary<string, byte[]> signs)
        {
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;

                        screen.ClearNoIntrudeCarPictures();
                        string NoIntrudeCarPictureFolder = PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureFolder(screen.Name);

                        File.WriteAllText(PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureInfoJson(screen.Name), serializeinfos.ToString());

                        foreach (var sign in signs)
                        {
                            File.WriteAllBytes($@"{NoIntrudeCarPictureFolder}\{sign.Key}", sign.Value);
                        }

                        screen.LoadStopSignPictures();
                        screen.IsActivate = IsActivate;
                        
                    }
                    catch (Exception ex)
                    {
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }
            }
        }

        public void ModStopSignalPicture(/*JObject ReqJson*/string serializeinfos, Dictionary<string, byte[]> signs)
        {
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;

                        screen.ClearStopSignalPictures();
                        string StopSignalPictureFolder = PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(screen.Name);

                        File.WriteAllText(PathInfo.Root.Screen.Event.StopLine.StopSignPictureInfoJson(screen.Name), serializeinfos.ToString());

                        foreach (var sign in signs)
                        {
                            File.WriteAllBytes($@"{StopSignalPictureFolder}\{sign.Key}", sign.Value);
                        }

                        screen.LoadStopSignPictures();
                        screen.IsActivate = IsActivate;

                    }
                    catch (Exception ex)
                    {
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }
            }
        }

        public void ModEventSigne(JObject JReq)
        {
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;
                        
                        switch(PCLED.RequestInfo.ToLEDDisplay.GetCode(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code].ToString()))
                        {
                            case PCLED.RequestInfo.ToLEDDisplay.Code.ModStopLineEventSign:
                                {
                                    screen.ViewStopLine.ModEventScreen(JReq);
                                    break;
                                }
                            case PCLED.RequestInfo.ToLEDDisplay.Code.ModDFSEventSign:
                                {
                                    screen.ViewDFS.ModEventScreen(JReq);
                                    break;
                                }
                            case PCLED.RequestInfo.ToLEDDisplay.Code.ModDFSWarningEventSign:
                                {
                                    screen.ViewDFS.ModWarningEventScreen(JReq);
                                    break;
                                }
                            case PCLED.RequestInfo.ToLEDDisplay.Code.ModIlligalParkingEventSign:
                                {
                                    screen.ViewIlligalParking.ModEventScreen(JReq);
                                    break;
                                }
                            case PCLED.RequestInfo.ToLEDDisplay.Code.ModDetectCarEventSign:
                                {
                                    screen.ViewDetectCar.ModEventScreen(JReq);
                                    break;
                                }
                            case PCLED.RequestInfo.ToLEDDisplay.Code.ModDetectJayWalkEventSign:
                                {
                                    screen.ViewDetectJayWalk.ModEventScreen(JReq);
                                    break;
                                }
                            case PCLED.RequestInfo.ToLEDDisplay.Code.ModDetectMotorBikeEventSign:
                                {
                                    screen.ViewDetectMotorBike.ModEventScreen(JReq);
                                    break;
                                }
                            case PCLED.RequestInfo.ToLEDDisplay.Code.ModDetectPersonEventSign:
                                {
                                    screen.ViewDetectPerson.ModEventScreen(JReq);
                                    break;
                                }
                        }

                        //screen.LoadBasicPictures();
                        screen.IsActivate = IsActivate;
                        
                    }
                    catch (Exception ex)
                    {
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }
            }
        }

        void ModBrightness(JObject JReq)
        {
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;

                        screen.ModBrightness(JReq);

                        screen.IsActivate = IsActivate;

                        screen.SaveJson();
                    }
                    catch (Exception ex)
                    {
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }
            }
        }

        void ModEvent(JObject JReq)
        {
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;

                        screen.ModEvent(JReq);

                        screen.IsActivate = IsActivate;
                        screen.SaveJson();
                    }
                    catch (Exception ex)
                    {
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }
            }
        }

        void ModEventStopLine(JObject JReq)
        {
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;

                        screen.ModStopLine(JReq);

                        screen.IsActivate = IsActivate;
                        screen.SaveJson();
                    }
                    catch (Exception ex)
                    {
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }
            }
        }

        void ModEventDFS(JObject JReq)
        {
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;

                        screen.ModDFS(JReq);


                        screen.IsActivate = IsActivate;
                        screen.SaveJson();
                    }
                    catch (Exception ex)
                    {
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }
            }
        }

        void ModEventIlligalParking(JObject JReq)
        {
            foreach (var svrscreen in ServerScreenInfos)
            {
                if (svrscreen.IsActivate)
                {
                    try
                    {
                        ScreenInfo screen = svrscreen.Screen;
                        bool IsActivate = screen.IsActivate;
                        screen.IsActivate = false;

                        screen.ModIlligalParking(JReq);                        


                        screen.IsActivate = IsActivate;
                        screen.SaveJson();
                    }
                    catch (Exception ex)
                    {
                        Log($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }
                }
            }
        }

        #endregion

        void Init()
        {
            foreach (Data.RequestInfo.EventCodeType EventCode in Enum.GetValues(typeof(Data.RequestInfo.EventCodeType)))
            {
                string Name = Data.RequestInfo.GetEventCodeToName(EventCode);

                if (Name != null)
                    EventStates.Add(new EventState() { EventCode = EventCode, IsActivate = true });
            }
        }

        void Deinit()
        {
            IsActivate = false;
        }

        public void Log(string msg)
        {
            string LogStr = $"\n< Server Log >\nServer Name : {Name}\nServer Default URL : {DefaultURL}\n< Message >\n{msg}";
            LogFile.WriteLog(LogStr);
        }

        public ServerInfo(string name, string ip, int port)
        {
            Name = name;
            IP = ip;
            Port = port;

            Init();
        }

        
    }
}
