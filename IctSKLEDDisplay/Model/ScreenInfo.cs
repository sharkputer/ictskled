using IctSkCommon;
using IctSKLEDDisplay.Screen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Drawing;
using System.Windows.Controls;

namespace IctSKLEDDisplay.Model
{
    public class ScreenInfo : Notifier
    {

        #region [ Prop ]

        public ScreenFrame Screen = null;

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        ScreenRectangle _ScreenRect = new ScreenRectangle();
        public ScreenRectangle ScreenRect
        {
            get { return _ScreenRect; }
            set { _ScreenRect = value; OnPropertyChanged("ScreenRect"); }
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
                    
                }
                else
                {
                    
                }

                OnPropertyChanged("IsActivate");
            }
        }

        string _Msg = "준비중";
        public string Msg
        {
            get { return _Msg; }
            set { _Msg = value; OnPropertyChanged("Msg"); }
        }
        
        #endregion

        public void Init()
        {

        }

        public void Deinit()
        {
            IsActivate = false;
        }

        public ScreenInfo(string name, ScreenRectangle screenrect)
        {
            Name = name;
            ScreenRect = screenrect;

            Screen = new ScreenFrame(this);
            
        }

    }

    public class ScreenRectangle
    {

        #region [ Prop ]

        public int MonitorIndex = 0;
        public Rectangle MonitorRect = new Rectangle();
        public Rectangle ScreenRect = new Rectangle();

        #endregion

        public ScreenRectangle()
        {

        }

        public ScreenRectangle(int monitorindex, int x, int y, int width, int height)
        {
            SetMonitor(monitorindex);
            SetScreen(x, y, width, height);
        }

        void SetMonitor(int monitorindex)
        {
            int Mcount = IctSkCommon.Display.Screen.Count();

            if (Mcount >= monitorindex)
            {
                MonitorIndex = monitorindex;
                MonitorRect = IctSkCommon.Display.Screen.Size(monitorindex);
            }
            else
            {
                MonitorIndex = Mcount;
                MonitorRect = IctSkCommon.Display.Screen.Size(Mcount);
            }
        }

        void SetScreen(int x, int y, int width, int height)
        {
            ScreenRect = new Rectangle(x, y, width, height);
        }

    }
}
