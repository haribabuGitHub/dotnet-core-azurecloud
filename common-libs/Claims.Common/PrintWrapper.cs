using System;
using Claims.ExceptionTypes;
using System.IO;
using GrapeCity.Documents.Pdf;
using GDT = GrapeCity.Documents.Text;
using System.Drawing;
using GrapeCity.Documents.Drawing;
using GrapeCity.Documents.Text;

namespace Claims.Common
{

    public class PrintWrapper
    {
        #region Variable Declarations

        private const string licenseKey = "DXC technology,636275617516239#A0GLKYGZQBicvZGI49WZtV7YvREIDdkI0IiTis7W0ICZyBlIsIyN5UTN9ADIzEjMxIjMwIjI0ICdyNkIsISen3Gbv9GajVGdgMEWEJiOiEmTDJCLikzMyYTM5cTM6UzNyYzM6IiOiQWSisnOiQkIsISP3cWZw96SXdGWBpkZ8RHUxtUT6p6YB5Ub6pnRjd7KyhGe6IVTQtmdmV6RtZlNMZ4KZNGVVNzZ4kGd6JXQh3kRPNTcaRUd0hWez2mQq3UdDNlSSV6RWhTViojITJCLyAjM5ATM4ATN0IicfJye#4Xfd5nIEVTVXJiOiMkIsICI6YHI4VmTuACblNGeFBicvZGI49WZtV7YvREIDdkI0IiTisHL3JiMJFkUiojIDJCLiYjdgEmdhpEIsV6Y8VEIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nITBFOOJiOiMkIsIiN6BCdl9kLgQmcvdFIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nISdDSKJiOiMkIsIiN6BCdl9kLgcmbpdWYtlEIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nIBRTVHJiOiMkIsIiN6BLdc5";

        /// <summary>
        /// Private variable to store GcPdfDocument object instance.
        /// </summary>
        static GcPdfDocument ObjPrintDoc { get; set; }

        /// <summary>
        /// Private variable to store CurrentX
        /// </summary>
        private readonly float m_dblCurrentX = 0;

        /// <summary>
        /// Private variable to store CurrentX
        /// </summary>
        private float m_dblPageLimit = 0;

        /// <summary>
        /// Structure for TextStyle
        /// </summary>
        struct TextStyle
        {
            public GDT.Font Font;
            public string FontName;
            public bool Bold;
            public bool Italic;
            public bool Underline;
            public float FontSize;
            public Color ForeColor;
            public float GlyphAdvanceFactor;
        }

        /// <summary>
        /// Private variable to store Font object.
        /// </summary>
        static TextStyle m_objFont = new TextStyle()
        {
            FontName = "Aria",
            Bold = false,
            FontSize = 6,
            ForeColor = Color.Black,
            GlyphAdvanceFactor = 1.0f,
            Italic = false,
            Underline = false
        };

        /// <summary>
        /// Current Page Index
        /// </summary>
        private static int CurrPageIdx => ObjPrintDoc.Pages.Count - 1;

        /// <summary>
        /// Page Instance
        /// </summary>
        private static Page CurrPage => ObjPrintDoc.Pages[CurrPageIdx];

        /// <summary>
        /// GcGraphics Instance
        /// </summary>
        private static GcGraphics CurrGraphics => CurrPage.Graphics;

        /// <summary>
        /// Private variable to store PageWidth
        /// </summary>
        private float m_dblPageWidth = 0;

        /// <summary>
        /// Private variable to store PageHeight
        /// </summary>
        private float m_dblPageHeight = 0;

        private int m_iPageNumber = 1;
        private readonly float MarginLeft;
        private readonly float MarginRight;
        private float? _lastBaselineOffset = null;

        private PointF _ip;
        private float textHeight = 11;
        private float maxTextHeight = 11;
        private float bodyTextHeight = 11;
        private readonly float textWidthSingleChar = 5;
        private readonly int m_iClientId = 0;
        private readonly string fontFromFile;
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor, initializes the variables to the default value
        /// </summary>		
        public PrintWrapper(int p_iClientId, string fontPath)
        {
            m_objFont.Font = GDT.Font.FromFile(fontPath + "\\GrapeCityPdfResources\\Fonts\\arial.ttf");
            ObjPrintDoc = new GcPdfDocument(licenseKey);
            fontFromFile = fontPath;
            MarginLeft = 0;
            float MarginTop = 0;
            MarginRight = 0;
            _ip = new PointF(MarginLeft, MarginTop);
            m_iClientId = p_iClientId;
        }
        #endregion

        /// <summary>
        /// Initialize the document
        /// </summary>
        /// <param name="p_bIsLandscape">IsLandscape</param>
        public void StartDoc(bool p_bIsLandscape)
        {
            try
            {
                ObjPrintDoc.Landscape = p_bIsLandscape;
                var page = ObjPrintDoc.NewPage();
                this.m_dblPageHeight = page.Size.Height;
                this.m_dblPageWidth = page.Size.Width;
                if (p_bIsLandscape)
                {
                    this.m_dblPageWidth += 200;
                }
                else
                {
                    this.m_dblPageHeight += 200;
                }
                page.Size = new SizeF(this.m_dblPageWidth, this.m_dblPageHeight);
            }
            catch (RMAppException p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.StartDoc.Error", m_iClientId), p_objEx);
            }

        }

        public void SetY(float? abs, float? offset)
        {
            if (abs.HasValue)
                _ip.Y = abs.Value;
            if (offset.HasValue)
                _ip.Y += offset.Value;
            _lastBaselineOffset = null;
        }

        /// <summary>
        /// Read property for PageHeight.
        /// </summary>
        public float PageHeight
        {
            get
            {
                return (m_dblPageHeight);
            }
        }

        /// <summary>
        /// Read property for PageHeight.
        /// </summary>
        public float MaxTextHeight
        {
            get
            {
                return (maxTextHeight);
            }
            set
            {
                maxTextHeight = value;
            }
        }

        /// <summary>
        /// Read property for PageHeight.
        /// </summary>
        public float PageLimit
        {
            get
            {
                return (m_dblPageLimit);
            }
            set
            {
                m_dblPageLimit = value;
            }
        }

        /// <summary>
        /// Read property for PageNumber.
        /// </summary>
        public int PageNumber
        {
            get
            {
                return (m_iPageNumber);
            }
        }

        /// <summary>
        /// Read property for PageWidth.
        /// </summary>
        public float PageWidth
        {
            get
            {
                return (m_dblPageWidth);
            }
        }
        /// <summary>
        /// Read/Write property for CurrentX.
        /// </summary>
        public float CurrentX
        {
            get
            {
                return _ip.X;
            }
            set
            {
                if (value + 30 > m_dblPageWidth)
                {
                    value = MarginLeft;
                    CurrentY += textHeight + 5;
                }
                _ip.X = value;
            }
        }
        /// <summary>
        /// Read/Write property for CurrentY.
        /// </summary>
        public float CurrentY
        {
            get
            {
                return (_ip.Y);
            }
            set
            {
                _ip.Y = value;
            }
        }

        /// <summary>
        /// Read property for FontSize.
        /// </summary>
        public static float FontSize
        {
            get
            {
                return (m_objFont.FontSize);
            }
        }

        /// <summary>
        /// Read property for FontSize.
        /// </summary>
        public static string FontName
        {
            get
            {
                return (m_objFont.FontName);
            }
        }
        /// <summary>
        /// Render Text on the document.
        /// </summary>
        /// <param name="p_sPrintText">String text to print</param>
        public RectangleF PrintTextNew(string p_sPrintText, bool p_bIsContinue, float? maxWidth = null)
        {
            try
            {
                string textToAdd = string.Empty;
                if (p_bIsContinue)
                {
                    textToAdd = p_sPrintText;
                }
                else
                {
                    textToAdd = p_sPrintText + "\r";
                }

                var page = CurrPage;
                GDT.TextLayout tl = null;
                tl = page.Graphics.CreateTextLayout();
                if (maxWidth != null)
                {
                    tl.MaxWidth = maxWidth;
                }
                else
                {
                    tl.MaxWidth = this.m_dblPageWidth - MarginRight - _ip.X;
                }
                tl.DefaultFormat.Font = m_objFont.Font;
                tl.DefaultFormat.FontBold = m_objFont.Bold;
                tl.DefaultFormat.FontSize = m_objFont.FontSize;
                tl.DefaultFormat.GlyphAdvanceFactor = m_objFont.GlyphAdvanceFactor;
                tl.DefaultFormat.ForeColor = m_objFont.ForeColor;
                tl.Append(textToAdd);
                tl.PerformLayout(true);
                float contentWidth = tl.ContentWidth;
                float baselineOffset = default;
                if (tl.Lines.Count > 0)
                {
                    var line = tl.Lines[tl.Lines.Count - 1];
                    var run = line.GlyphRuns[0];
                    baselineOffset = run.BaselineOffset;
                }
                var p = _lastBaselineOffset.HasValue ?
                    new PointF(_ip.X, _ip.Y + _lastBaselineOffset.Value - baselineOffset) : _ip;
                page.Graphics.DrawTextLayout(tl, p);
                if (!_lastBaselineOffset.HasValue)
                    _lastBaselineOffset = baselineOffset; // within one 'line', keep using the first offset

                RectangleF textArea = new RectangleF(_ip.X + tl.ContentX, _ip.Y + tl.ContentY, contentWidth, tl.ContentHeight);

                if (p_bIsContinue)
                {
                    CurrentX = textArea.Right + 10;
                }

                if(maxTextHeight < textArea.Height)
                {
                    maxTextHeight = tl.ContentHeight;
                    textHeight = maxTextHeight;
                }
                else
                {
                    bodyTextHeight = tl.ContentHeight;
                }

                return textArea;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.PrintTextNew.Error", m_iClientId), p_objEx);
            }
        }
        /// <summary>
        /// Render Text on the document.
        /// </summary>
        /// <param name="p_sPrintText">String text to print</param>
        public RectangleF PrintText(string p_sPrintText, bool p_bIsContinue, TextAlignment p_alignmanet = default)
        {
            try
            {
                string textToAdd = string.Empty;
                if (_ip.Y >= m_dblPageLimit && m_dblPageLimit != 0)
                {
                    this.NewPage();
                    _ip.X = 30;
                    _ip.Y = 50;
                    m_iPageNumber++;
                }

                if (p_bIsContinue)
                {
                    textToAdd = p_sPrintText;
                }
                else
                {
                    textToAdd = p_sPrintText + "\r";
                }

                var page = CurrPage;
                GDT.TextLayout tl = page.Graphics.CreateTextLayout();
                if (p_alignmanet != default)
                    tl.TextAlignment = p_alignmanet;
                tl.DefaultFormat.Font = m_objFont.Font;
                tl.DefaultFormat.FontBold = m_objFont.Bold;
                tl.DefaultFormat.FontSize = m_objFont.FontSize;
                tl.DefaultFormat.GlyphAdvanceFactor = m_objFont.GlyphAdvanceFactor;
                tl.DefaultFormat.ForeColor = m_objFont.ForeColor;
                tl.MaxWidth = this.m_dblPageWidth - MarginRight - _ip.X;
                tl.Append(textToAdd);
                tl.PerformLayout(true);

                float contentWidth = tl.ContentWidth;
                var line = tl.Lines[tl.Lines.Count - 1];
                var run = line.GlyphRuns[0];
                var baselineOffset = run.BaselineOffset;

                var p = _lastBaselineOffset.HasValue ?
                    new PointF(_ip.X, _ip.Y + _lastBaselineOffset.Value - baselineOffset) : _ip;
                page.Graphics.DrawTextLayout(tl, p);
                if (!_lastBaselineOffset.HasValue)
                    _lastBaselineOffset = baselineOffset; // within one 'line', keep using the first offset

                RectangleF textArea = new RectangleF(_ip.X + tl.ContentX, _ip.Y + tl.ContentY, contentWidth, tl.ContentHeight);


                if (p_bIsContinue)
                    _ip.X = textArea.Right;

                return textArea;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.PrintText.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Render Text on the document with no "\r" on the end.
        /// </summary>
        /// <param name="p_sPrintText">String text to print</param>
        public void PrintNextLine()
        {
            try
            {
                this.SetY(this.CurrentY, textHeight + 10);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.PrintTextNoCr.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Draws Rectangle for the specified height and width
        /// </summary>
        /// <param name="p_dblFromX"></param>
        /// <param name="p_dblFromY"></param>
        /// <param name="p_dblToX"></param>
        /// <param name="p_dblToY"></param>
        public static void DrawRectangle(double p_dblFromX, double p_dblFromY, double p_dblToX, double p_dblToY)
        {
            var g = CurrGraphics;
            g.DrawRectangle(new RectangleF((float)p_dblFromX, (float)p_dblFromY, (float)p_dblToX, (float)p_dblToY), new GrapeCity.Documents.Drawing.Pen(Color.Black, 1));
        }

        /// <summary>
        /// Render Text on the document with no "\r" on the end.
        /// </summary>
        /// <param name="p_sPrintText">String text to print</param>
        public void FillRect(double p_dX1, double p_dY1, double p_dX2, double p_dY2)
        {
            try
            {
                var g = CurrGraphics;
                var rect = new RectangleF((float)p_dX1, (float)p_dY1, (float)p_dX2, (float)p_dY2);
                g.FillRectangle(rect, Color.LightGray);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.PrintTextNoCr.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Print text such that it ends at given X Co-ordinate.
        /// </summary>
        /// <param name="p_sPrintText">String text to print</param>
        public void PrintTextEndAt(string p_sPrintText)
        {
            try
            {
                this.CurrentX = m_dblCurrentX - this.GetTextWidth(p_sPrintText);
                this.PrintText(p_sPrintText, false);
            }
            catch (RMAppException p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.PrintTextEndAt.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Set Font GlyphAdvanceFactor
        /// </summary>
        /// <param name="p_dblFontSize">Font Size</param>
        public void SetFontGlyphFactor(float p_dblFontSize)
        {
            try
            {
                m_objFont.GlyphAdvanceFactor = p_dblFontSize;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.SetFontGlyphFactor.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Set Font Size
        /// </summary>
        /// <param name="p_dblFontSize">Font Size</param>
        public void SetFont(float p_dblFontSize)
        {
            try
            {
                m_objFont.FontSize = p_dblFontSize;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.SetFont.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Set Font 
        /// </summary>
        /// <param name="p_sFontName">Font Name</param>
        public void SetFont(string p_sFontName)
        {
            try
            {
                m_objFont.FontName = p_sFontName;
                m_objFont.Font = GDT.Font.FromFile(fontFromFile + "\\GrapeCityPdfResources\\Fonts\\" + p_sFontName + ".ttf");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.SetFont.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Set Font 
        /// </summary>
        /// <param name="p_sFontName">Font Name</param>
        /// <param name="p_dblFontSize">Font Size</param>
        public void SetFont(string p_sFontName, float p_dblFontSize)
        {
            try
            {
                m_objFont.Font = GDT.Font.FromFile(fontFromFile + "\\GrapeCityPdfResources\\Fonts\\" + p_sFontName + ".ttf");
                m_objFont.FontSize = p_dblFontSize;
                m_objFont.FontName = p_sFontName;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.SetFont.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="defaultFont"></param>
        /// <param name="fontSize"></param>
        public void SetDefaultFont(GDT.Font defaultFont, float fontSize)
        {
            try
            {
                m_objFont.Font = defaultFont;
                m_objFont.FontSize = fontSize;
                m_objFont.FontName = defaultFont.ToString();
            }
            catch (RMAppException p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.SetFont.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Set Font Bold
        /// </summary>
        /// <param name="p_bBold">Bool flag</param>
        public void SetFontBold(bool p_bBold)
        {
            try
            {
                m_objFont.Bold = p_bBold;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.SetFontBold.Error", m_iClientId), p_objEx);
            }

        }
        /// <summary>
        /// Set Font Italic
        /// </summary>
        /// <param name="p_bItalic">Bool flag</param>
        public void SetFontUnderline(bool p_bUnderline)
        {
            try
            {
                m_objFont.Underline = p_bUnderline;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.SetFontItalic.Error", m_iClientId), p_objEx);
            }
        }
        /// <summary>
        /// Set Font Italic
        /// </summary>
        /// <param name="p_bItalic">Bool flag</param>
        public void SetFontItalic(bool p_bItalic)
        {
            try
            {
                m_objFont.Italic = p_bItalic;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.SetFontItalic.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Get text width.
        /// </summary>
        /// <param name="p_sText">String Text</param>
        /// <returns>Width</returns>
        public float GetTextWidth(string p_sText)
        {
            try
            {
                return textWidthSingleChar * p_sText.Length;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.GetTextWidth.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Get Text Height
        /// </summary>
        /// <returns>Height</returns>
        public float GetTextHeight()
        {
            try
            {
                return textHeight;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.GetTextHeight.Error", m_iClientId), p_objEx);
            }
        }

        public float GetBodyTextHeight()
        {
            try
            {
                return bodyTextHeight;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.GetTextHeight.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Save the stream in PDF format.
        /// </summary>
        /// <param name="p_sPath">Path</param>
        public void Save(Stream fileStream)
        {
            try
            {
                ObjPrintDoc.Save(fileStream);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.Save.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Save the C1PrintDocument in PDF format.
        /// </summary>
        /// <param name="p_sPath">Path</param>
        public void GetPDFStream(MemoryStream p_objMemoryStream)
        {
            try
            {
                ObjPrintDoc.Save(p_objMemoryStream);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.Save.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Call the end event.
        /// </summary>
        public static void EndDoc()
        {
            try
            {
                ObjPrintDoc.EndDoc();
            }
            catch (Exception)
            {
                //No need to throw any exception, PDF will is generated even if there is error during EndDoc
            }
        }

        /// <summary>
        /// Print Line
        /// </summary>
        /// <param name="p_dblFromX">From X</param>
        /// <param name="p_dblFromY">From Y</param>
        /// <param name="p_dblToX">To X</param>
        /// <param name="p_dblToY">To Y</param>
        public void PrintLine(double p_dblFromX, double p_dblFromY, double p_dblToX, double p_dblToY)
        {
            try
            {
                var g = CurrGraphics;
                GrapeCity.Documents.Drawing.Pen p = new GrapeCity.Documents.Drawing.Pen(Color.Black, 0.5f);
                g.DrawLine(new PointF((float)p_dblFromX, (float)p_dblFromY), new PointF((float)p_dblToX, (float)p_dblToY), p);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.PrintLine.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Start a new page.
        /// </summary>
        public void NewPage()
        {
            try
            {
                var page = ObjPrintDoc.NewPage();
                page.Size = new SizeF(this.m_dblPageWidth, this.m_dblPageHeight);
                this.m_iPageNumber++;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PrintWrapper.NewPage.Error", m_iClientId), p_objEx);
            }
        }
    }
}