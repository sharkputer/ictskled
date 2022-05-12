using Microsoft.Win32.TaskScheduler;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace IctSKLEDDisplay.Model
{
    public class SystemInfo
    {
        #region [ Prop ]

        public bool PCRestart_IsActivate = true;
        public TimeSpan PCRestart_RunTime = new TimeSpan(23, 59, 0);

        bool _PCRestart_ProgramAutoStart = true;
        public bool PCRestart_ProgramAutoStart
        {
            get { return _PCRestart_ProgramAutoStart; }
            set
            {
                _PCRestart_ProgramAutoStart = value;

                if (_PCRestart_ProgramAutoStart)
                    RegProgramAutoStart();
                else
                    ReleaseProgramAutoStart();
            }
        }

        #endregion

        #region [ Func ]

        #region [ 재시작 ]

        DispatcherTimer TimerCheckRestart = new DispatcherTimer();

        void InitCheckRestart()
        {
            TimerCheckRestart.Interval = TimeSpan.FromSeconds(10);
            TimerCheckRestart.Tick += TimerCheckRestart_Tick;
            TimerCheckRestart.Start();
        }

        private void TimerCheckRestart_Tick(object sender, EventArgs e)
        {
            TimerCheckRestart.Stop();

            try
            {
                if (PCRestart_IsActivate)
                    if (CheckRestartRunTime())
                        RunRestart();
            }
            catch
            {

            }
            finally
            {
                TimerCheckRestart.Start();
            }
        }

        bool CheckRestartRunTime()
        {
            bool IsRunTime = false;

            DateTime Now = DateTime.Now;

            if ((PCRestart_RunTime.Hours == Now.Hour) &&
                (PCRestart_RunTime.Minutes == Now.Minute))
                IsRunTime = true;

            return IsRunTime;
        }

        void RunRestart()
        {
            System.Diagnostics.Process.Start("shutdown.exe", "-r -f -t 00");
        }

        #endregion

        #region [ 자동 실행 ]

        readonly string TaskName = $"{System.Diagnostics.Process.GetCurrentProcess().ProcessName} Program Auto Start";

        void RegProgramAutoStart()
        {
            try
            {
                using (TaskService ts = new TaskService())
                {
                    if (ts.RootFolder.Tasks.Exists(TaskName))
                        return;

                    TaskDefinition td = ts.NewTask();

                    // [일반]
                    td.RegistrationInfo.Description = $"PC 부팅 시 {System.Diagnostics.Process.GetCurrentProcess().ProcessName} 프로그램 자동 시작";
                    td.Principal.RunLevel = TaskRunLevel.Highest;       // 가장 높은 수준 권한.
                    td.Settings.Compatibility = TaskCompatibility.V2_3; // 구성 설정 Window 10

                    // [트리거]
                    LogonTrigger login = new LogonTrigger();
                    login.Enabled = true;
                    td.Triggers.Add(login);

                    // [동작]
                    string ProgramFullPath = new FileInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).FullName;
                    string ProgramDirectoryFullPath = new FileInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).Directory.FullName;

                    td.Actions.Add(new ExecAction(ProgramFullPath, null, ProgramDirectoryFullPath));

                    // [조건]
                    td.Settings.MultipleInstances = TaskInstancesPolicy.IgnoreNew;
                    td.Settings.DisallowStartIfOnBatteries = false;
                    td.Settings.StopIfGoingOnBatteries = false;
                    td.Settings.RunOnlyIfNetworkAvailable = false;
                    td.Settings.IdleSettings.RestartOnIdle = false;
                    td.Settings.AllowHardTerminate = true;
                    td.Settings.StartWhenAvailable = false;

                    // [설정]
                    td.Settings.ExecutionTimeLimit = TimeSpan.Zero; // 다음 시간 이상 작업이 실행되면 중지.
                    td.Settings.IdleSettings.StopOnIdleEnd = true;

                    // 스케줄러 등록하기
                    ts.RootFolder.RegisterTaskDefinition($@"{TaskName}", td);
                }
            }
            catch
            {

            }
        }

        void ReleaseProgramAutoStart()
        {
            try
            {
                using (TaskService ts = new TaskService())
                {
                    if (ts.RootFolder.Tasks.Exists(TaskName))
                        ts.RootFolder.DeleteTask(TaskName);
                }
            }
            catch
            {

            }
        }

        #endregion

        public void Save()
        {
            JObject Json = Serialize();

            File.WriteAllText(PathInfo.Root.System.SystemInfoJson, Json.ToString());
        }

        public void Load()
        {
            if (File.Exists(PathInfo.Root.System.SystemInfoJson))
            {
                JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.System.SystemInfoJson));
                Deserialize(Json);
            }
            else
            {
                Deserialize();
                Save();
            }
        }

        JObject Serialize()
        {
            JObject Json = new JObject();

            Json["PCRestart_IsActivate"] = PCRestart_IsActivate.ToString();
            Json["PCRestart_RunTime_H"] = PCRestart_RunTime.Hours.ToString();
            Json["PCRestart_RunTime_M"] = PCRestart_RunTime.Minutes.ToString();
            Json["PCRestart_ProgramAutoStart"] = PCRestart_ProgramAutoStart.ToString();

            return Json;
        }

        void Deserialize(JObject Json = null)
        {
            if (Json != null)
            {
                PCRestart_IsActivate = bool.Parse(Json["PCRestart_IsActivate"].ToString());
                PCRestart_RunTime = new TimeSpan(int.Parse(Json["PCRestart_RunTime_H"].ToString()), int.Parse(Json["PCRestart_RunTime_M"].ToString()), 0);
                PCRestart_ProgramAutoStart = bool.Parse(Json["PCRestart_ProgramAutoStart"].ToString());
            }
            else
            {
                PCRestart_IsActivate = true;
                PCRestart_RunTime = new TimeSpan(23, 59, 0);
                PCRestart_ProgramAutoStart = true;
            }
            

            InitCheckRestart();
        }

        void Init()
        {
            InitCheckRestart();
        }

        #endregion

        public SystemInfo()
        {

        }
    }
}
