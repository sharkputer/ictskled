using IctSkCommon;
using IctSkCommon.LED;
using IctSKLEDController.Window;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Xml;
using Telerik.Windows.Controls;
using Telerik.Windows.Documents.FormatProviders.Xaml;
using static IctSKLEDController.ViewModel.SetDeviceWinViewModel;

namespace IctSKLEDController.ViewModel
{

    public class ModNonPCLEDSignViewModel : Notifier
    {

        #region [ Prop ]

        ModNonPCLEDSign OwnerWin = null;

        NonPCLEDSign Sign = null;

        string _Text = "";
        public string Text
        {
            get { return _Text; }
            set { _Text = value; OnPropertyChanged("Text"); }
        }

        //bool IsInitSign = false;
        //string _XamlSign = null;
        //public string XamlSign
        //{
        //    get { return _XamlSign; }
        //    set
        //    {
        //        _XamlSign = value;

        //        //if (!IsInitSign)
        //        //{
        //        //    IsInitSign = true;
        //        //    LoadSign();                    
        //        //}

        //        OnPropertyChanged("XamlSign");
        //    }
        //}

        string _TextColor = "";        
        public string TextColor
        {
            get { return _TextColor; }
            set { _TextColor = value; OnPropertyChanged("TextColor"); }
        }

        int _SignColorIndex = 0;
        public int SignColorIndex
        {
            get { return _SignColorIndex; }
            set
            {
                _SignColorIndex = value;

                SolidColorBrush textclr = (SolidColorBrush)new BrushConverter().ConvertFrom("#FF0000");
                switch (_SignColorIndex)
                {
                    case 0:
                        {
                            textclr = (SolidColorBrush)new BrushConverter().ConvertFrom("#FF0000");
                            break;
                        }
                    case 1:
                        {
                            textclr = (SolidColorBrush)new BrushConverter().ConvertFrom("#FFFF00");
                            break;
                        }
                    case 2:
                        {
                            textclr = (SolidColorBrush)new BrushConverter().ConvertFrom("#00FF00");
                            break;
                        }
                    case 3:
                        {
                            textclr = (SolidColorBrush)new BrushConverter().ConvertFrom("#0000FF");
                            break;
                        }
                }

                //OwnerWin.RTB_Sign.ChangeTextForeColor(textclr);
                //OwnerWin.RTB_Sign.Focus();
                //OwnerWin.RTB_Sign.Selection.
                
                OwnerWin.RTB_Sign.Selection.ApplyPropertyValue(RichTextBox.ForegroundProperty, textclr);
                OwnerWin.RTB_Sign.Focus();
                OnPropertyChanged("SignColorIndex");
            }
        }

        int _SelectedIndexStayTime = 0;
        public int SelectedIndexStayTime
        {
            get { return _SelectedIndexStayTime; }
            set { _SelectedIndexStayTime = value; OnPropertyChanged("SelectedIndexStayTime"); }
        }

        int _SelectedIndexEffect = 0;
        public int SelectedIndexEffect
        {
            get { return _SelectedIndexEffect; }
            set { _SelectedIndexEffect = value; OnPropertyChanged("SelectedIndexEffect"); }
        }

        int _SelectedIndexEffectSpeed = 0;
        public int SelectedIndexEffectSpeed
        {
            get { return _SelectedIndexEffectSpeed; }
            set { _SelectedIndexEffectSpeed = value; OnPropertyChanged("SelectedIndexEffectSpeed"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<ModNonPCLEDSign> _ModCmd = null;
        public RelayCommand<ModNonPCLEDSign> ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand<ModNonPCLEDSign>(OnMod)); }
        }

        void OnMod(ModNonPCLEDSign win)
        {
            //if (Text == "")
            //{
            //    string header = "경고";
            //    string content = "문구를 입력하여주시기 바랍니다.";
            //    string okbuttoncontent = "확인";

            //    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
            //    return;
            //}

            //if (Text.Length != TextColor.Length)
            //{
            //    string header = "경고";
            //    string content = "문구와 문구 색상의 글자 수를 맞춰주시기 바랍니다.";
            //    string okbuttoncontent = "확인";

            //    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
            //    return;
            //}

            {
                string header = "확인";
                string content = "해당 정보로 수정하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                {
                    SaveSign();
                    win.DialogResult = true;
                    win.Close();
                }
            }
        }

        RelayCommand<ModNonPCLEDSign> _CloseCmd = null;
        public RelayCommand<ModNonPCLEDSign> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<ModNonPCLEDSign>(OnClose)); }
        }

        void OnClose(ModNonPCLEDSign win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            Text = Sign.Text == "문구 없음" ? "" : Sign.Text;

            string TxtClr = "";
            foreach (NonPCLED.LEDCommon.TextColor textclr in Sign.TextColors)
            {
                TxtClr += NonPCLED.LEDCommon.Converter.TextColor2String(textclr);
            }

            TextColor = TxtClr;
            SelectedIndexStayTime = (int)Sign.STime;
            SelectedIndexEffect = (int)Sign.Eff;
            SelectedIndexEffectSpeed = (int)Sign.EffSpeed;

           
        }

        public void InitRichTextBox()
        {
            /// RadRichTextBox
            //OwnerWin.RTB_Sign.ChangeTextForeColor((Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF0000"));
            //OwnerWin.RTB_Sign.ChangeFontFamily(new FontFamily("맑은 고딕"));
            //OwnerWin.RTB_Sign.ChangeFontWeight(FontWeights.Black);
            //OwnerWin.RTB_Sign.ChangeFontSize(25);
            //OwnerWin.RTB_Sign.Focus();

            //LoadSign();

            /// RichTextBox
            //var conv = new BrushConverter();
            //OwnerWin.RTB_Sign.Selection.ApplyPropertyValue(Control.ForegroundProperty, (Brush)conv.ConvertFromString("#FF0000"));
            //OwnerWin.RTB_Sign.Selection.ApplyPropertyValue(Control.FontFamilyProperty, new FontFamily("맑은 고딕"));
            //OwnerWin.RTB_Sign.Selection.ApplyPropertyValue(Control.FontWeightProperty, FontWeights.Black);
            //OwnerWin.RTB_Sign.Selection.ApplyPropertyValue(Control.FontSizeProperty, 25.0);
            //OwnerWin.RTB_Sign.Focus();
        }

        #region [ RadRichTextBox ]

        class SignData
        {
            public string Text { get; set; }
            public string TextColor { get; set; }

            public string GetHtmlColor()
            {
                string ColorText = TextColor[0].ToString();
                string HtmlColor = "";

                switch (ColorText)
                {
                    case "R":
                        {
                            HtmlColor = "#FFFF0000";
                            break;
                        }
                    case "Y":
                        {
                            HtmlColor = "#FFFFFF00";
                            break;
                        }
                    case "G":
                        {
                            HtmlColor = "#FF00FF00";
                            break;
                        }
                    case "B":
                        {
                            HtmlColor = "#FF0000FF";
                            break;
                        }
                }

                return HtmlColor;
            }

            public static string GetColorText(string colorhex, int len)
            {
                string colorfulltxt = "";
                string colortxt = "";
                
                switch(colorhex)
                {
                    case "#FFFF0000":
                        {
                            colortxt = "R";
                            break;
                        }
                    case "#FFFFFF00":
                        {
                            colortxt = "Y";
                            break;
                        }
                    case "#FF00FF00":
                        {
                            colortxt = "G";
                            break;
                        }
                    case "#FF0000FF":
                        {
                            colortxt = "B";
                            break;
                        }
                }

                for (int i = 0; i < len; i++) 
                {
                    colorfulltxt += colortxt;
                }

                return colorfulltxt;
            }
        }

        #region [ Load Func ]

        List<SignData> GetSignDatas()
        {
            List<SignData> SignDatas = new List<SignData>();

            string prvclr = "";
            int prvidx = 0;
            for (int i = 0; i < TextColor.Length; i++)
            {
                if ((prvclr != "") &&
                    prvclr != TextColor[i].ToString())
                {
                    SignData data = new SignData();
                    data.Text = Text.Substring(prvidx, i - prvidx);
                    data.TextColor = TextColor.Substring(prvidx, i - prvidx);

                    SignDatas.Add(data);

                    prvidx = i;
                }

                prvclr = TextColor[i].ToString();
            }

            // 마지막까지 담는부분

            if (TextColor.Length != 0)
            {
                SignData lastdata = new SignData();
                lastdata.Text = Text.Substring(prvidx, TextColor.Length - prvidx);
                lastdata.TextColor = TextColor.Substring(prvidx, TextColor.Length - prvidx);
                SignDatas.Add(lastdata);
            }

           

            return SignDatas;
        }

        XmlNode GetParagraph(XmlNode root)
        {
            XmlNode Paragraph = null;

            foreach (XmlNode node in root.ChildNodes)
            {
                if (node.LocalName == "Section")
                {
                    foreach (XmlNode node1 in node.ChildNodes)
                    {
                        if (node1.LocalName == "Paragraph")
                        {
                            Paragraph = node1;
                        }
                    }
                }
            }

            return Paragraph;
        }

        #endregion

        public void LoadSign()
        {
            /// RichTextBox
            List<SignData> SignDatas = GetSignDatas();
            Paragraph par = (Paragraph)OwnerWin.RTB_Sign.Document.Blocks.LastBlock;

            foreach (SignData data in SignDatas)
            {
                Run r = new Run(data.Text);
                r.Foreground = (SolidColorBrush)new BrushConverter().ConvertFrom(data.GetHtmlColor());

                par.Inlines.Add(r);
            }

            /// RadRichTextBox
            //List<SignData> SignDatas = GetSignDatas();

            //XmlDocument Doc = new XmlDocument();
            ////Doc.LoadXml(XamlSign);
            //XamlFormatProvider pvd = new XamlFormatProvider();
            //Doc.LoadXml(pvd.Export(OwnerWin.RTB_Sign.Document));

            //XmlNode root = Doc.DocumentElement;
            //XmlNode Paragraph = GetParagraph(root);

            //foreach (SignData data in SignDatas)
            //{
            //    XmlAttribute AB_TextForeColor = Doc.CreateAttribute("ForeColor");
            //    AB_TextForeColor.Value = data.GetHtmlColor();

            //    XmlAttribute AB_Text = Doc.CreateAttribute("Text");
            //    AB_Text.Value = data.Text;

            //    XmlAttribute AB_FontFamily = Doc.CreateAttribute("FontFamily");
            //    AB_FontFamily.Value = "맑은 고딕";

            //    XmlAttribute AB_FontSize = Doc.CreateAttribute("FontSize");
            //    AB_FontSize.Value = "25";

            //    XmlAttribute AB_FontWeight = Doc.CreateAttribute("FontWeight");
            //    AB_FontWeight.Value = "Black";

            //    XmlNode Span = Doc.CreateElement("t:Span", Paragraph.NamespaceURI);
            //    Span.Attributes.Append(AB_TextForeColor);
            //    Span.Attributes.Append(AB_Text);
            //    Span.Attributes.Append(AB_FontFamily);
            //    Span.Attributes.Append(AB_FontSize);
            //    Span.Attributes.Append(AB_FontWeight);

            //    //string s = Span.ToString();

            //    Paragraph.AppendChild(Span);
            //}

            ////XamlSign = Doc.InnerXml;
            //OwnerWin.RTB_Sign.Document = pvd.Import(Doc.InnerXml);

            ////OwnerWin.RTB_Sign.Document.Sections.Add(new Telerik.Windows.Documents.Model.Section() { })
        }


        void SaveSign()
        {
            string text = "";
            string textcolor = "";

            foreach (Paragraph data in OwnerWin.RTB_Sign.Document.Blocks)
            {
                foreach (Run r in data.Inlines)
                {
                    text += r.Text;
                    textcolor += SignData.GetColorText(r.Foreground.ToString(), r.Text.Length);
                }
            }

            Text = text;
            TextColor = textcolor;
        }

        #endregion

        #endregion

        void Init()
        {
            InitUI();
        }

        public ModNonPCLEDSignViewModel(ModNonPCLEDSign owner, NonPCLEDSign sign)
        {
            OwnerWin = owner;
            Sign = sign;

            Init();
        }

    }
}
