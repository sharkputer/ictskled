using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;

namespace DiagramTest
{
    public class Notifier : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    public class Model : NodeViewModelBase
    {
        public Model(string msg, int x, int y)
        {
            Position = new System.Windows.Point(x, y);

            Width = 100;
            Height = 100;
            Content = msg;
        }
    }

    public class VM : Notifier
    {
        ObservableGraphSourceBase<NodeViewModelBase, LinkViewModelBase<NodeViewModelBase>> _Infos = new ObservableGraphSourceBase<NodeViewModelBase, LinkViewModelBase<NodeViewModelBase>>();
        public ObservableGraphSourceBase<NodeViewModelBase, LinkViewModelBase<NodeViewModelBase>> Infos
        {
            get { return _Infos; }
            set { _Infos = value; OnPropertyChanged("Infos"); }
        }

        public VM()
        {
            for (int i = 100; i < 200; i += 10)
            {
                Infos.AddNode(new Model($"P ({i}),({i})", i, i));
            }

        }
    }

    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : RadWindow
    {
        public VM vm = null;


        public MainWindow()
        {
            InitializeComponent();

            vm = new VM();
            this.DataContext = vm;
        }
    }
}
