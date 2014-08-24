using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;

namespace HSPI_IPPHONEXML
{
    [Serializable]
    class clsDrawScreen
    {
        #region "  Enumerations and Constants   "
        //	Define configuration filename
        public const string CFG_FILENAME = "hspi_ipphonexml.ini";
        

        #endregion

        #region "  Members  "
        // Get present instance of clsIPPhoneXMLApp
        private clsIPPhoneXMLApp                m_objApp = clsIPPhoneXMLApp.GetInstance();

        #endregion

        #region " Accessor Methods for Configuration "

        #endregion

        #region "  Public Methods  "
        public Bitmap DrawScreen(string strScreen, string strParameters)
        {
            // Look up screen parameters from INI
            string strINIsection = "screen-" + strScreen;
            string strScreenType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenType", "", CFG_FILENAME);
            string strScreenTitle = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenTitle", strScreen, CFG_FILENAME);
            string strNoticeArea = m_objApp.ifHSApp.GetINISetting(strINIsection, "NoticeArea", "true", CFG_FILENAME);
            string strSideBar = m_objApp.ifHSApp.GetINISetting(strINIsection, "SideBar", "default", CFG_FILENAME);
            
            // Initialize variables
            string[] arrParameters = strParameters.Split('|');
            string strDisplayParam = arrParameters[0];
            int x, y, d;
            int xOffset = 0, yOffset = 0, yScaleback = 0;
            bool color = false;
            Brush TextBrush;

            // If screen name is an internal screen, then populate appropriate ScreenType since it doesn't exist in ini
            if (strScreen == "^customalert")
                strScreenType = "CustomAlert";

            // Set parameters for display based on device model:
            //  x, y, d = size and color depth
            //  subtract 4 from x and y dimensions for 7941/61 (don't know why, but it breaks otherwise)
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "DrawScreen: Phone is \"" + strDisplayParam + "\"");
            switch (strDisplayParam)
            {
                default:
                case "Cisco 7941":
                case "Cisco 7942":
                case "Cisco 7961":
                case "Cisco 7962":
                    {
                        x = 294;
                        y = 140;
                        d = 4;
                        color = false;
                        TextBrush = Brushes.Black;
                        break;
                    }

                case "Cisco 7945":
                case "Cisco 7965":
                    {
                        x = 298;
                        y = 156;
                        d = 16;
                        color = true;
                        TextBrush = Brushes.White;
                        yScaleback = 16;
                        break;
                    }

                case "Cisco 7975":
                case "Cisco 7970":
                case "Cisco 7971":
                    {
                        x = 298;
                        y = 168;
                        d = 16;
                        color = true;
                        TextBrush = Brushes.White;
                        break;
                    }

                case "Cisco 7921":
                case "Cisco 7925":
                    {
                        x = 172;
                        y = 136;
                        d = 16;
                        color = true;
                        TextBrush = Brushes.White;
                        break;
                    }
                case "Cisco 9971":
                case "Cisco 9951":
                case "Cisco 8961":
                    {
                        /*x = 498;   // Temporarily use 7975 dimensions until we fix scaling
                        y = 289;*/
                        x = 298;
                        y = 168;
                        d = 24;
                        color = true;
                        TextBrush = Brushes.White;
                        break;
                    }
            }

            // Create new image objects
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "DrawScreen: Creating screen (x=" + x.ToString() + ", y=" + y.ToString() + ", d=" +d.ToString() + ")");
            Bitmap b = new Bitmap(x, y);
            Graphics g = Graphics.FromImage(b);

            // Special image processing for color displays
            if (color)
            {
                // Setup Background (image or texture in future, for now just color)
                GraphicsPath path = RoundedRectangle.Create(0, 0, x, y);
                g.FillPath(Brushes.Gray, path);
                g.FillRectangle(Brushes.Black, 0, 0, x + 4, y + 4);
                
                // Draw App frame
                path = RoundedRectangle.Create(60, 36, x - 60, y - 36);
                g.FillPath(Brushes.White, path);

                path = RoundedRectangle.Create(62, 38, x - 64, y - 40);
                g.FillPath(Brushes.Black, path);

                path = RoundedRectangle.Create(63, 39, x - 66, y - 42);
                g.FillPath(Brushes.Silver, path);

                // Draw inner display area
                LinearGradientBrush linGrBrush = new LinearGradientBrush(
                   new Point(10, 47),
                   new Point(10, 159),
                   Color.DarkBlue,   // Opaque red
                   Color.RoyalBlue);  // Opaque blue
                g.FillRectangle(linGrBrush, 70, 47, x - 81, y - 58);

                // Adjust y for text display
                xOffset += 17;
                yOffset += 17;
                y = y - 15;
            }

            // Screen items dependent on type
            switch (strScreenType) {
                case "Clock":
                    {
                        // Screen Specific INI parameters
                        string strTimeFormat = m_objApp.ifHSApp.GetINISetting(strINIsection, "TimeFormat", "0", CFG_FILENAME);

                        DrawNewFrame(b, x, y, d);
                        // Initialize Variables
                        string month, day, datestr, timestr;

                        // Retrieve DateTime value for Now
                        DateTime dt = DateTime.Now;

                        // Set format for month, abbreviate if day is 'Wednesday' and month is Sept or Nov
                        if (dt.DayOfWeek == DayOfWeek.Wednesday && (dt.Month == 9 || dt.Month == 11))
                            month = dt.ToString("MMM");
                        else
                            month = dt.ToString("MMMM");

                        // Set format for day
                        day = dt.ToString("dddd");

                        // Format Full Date String
                        datestr = day + ", " + month + " " + dt.ToString("%d");

                        // Format Full Time String
                        switch (strTimeFormat)
                        {
                            case "1":
                                timestr = dt.ToString("HH:mm");
                                break;

                            default:
                                timestr = dt.ToString("h:mm");
                                break;
                        }

                        // Set String Formatting
                        StringFormat drawFormat = new StringFormat();
                        drawFormat.Alignment = StringAlignment.Center;
                        drawFormat.LineAlignment = StringAlignment.Center;

                        // Draw Clock and Date (draw shadow first so it's behind)
                        RectangleF timeRect = new RectangleF(44, y-107, 264, 90);
                        RectangleF dateRect = new RectangleF(44, y-26, 264, 26);
                        RectangleF timeRectShadow = new RectangleF(timeRect.X + 3, timeRect.Y + 3, timeRect.Width, timeRect.Height);
                        RectangleF dateRectShadow = new RectangleF(dateRect.X + 1, dateRect.Y + 1, dateRect.Width, dateRect.Height);
                        g.DrawString(timestr, new Font("Arial", 64), Brushes.Gray, timeRectShadow, drawFormat);
                        g.DrawString(datestr, new Font("Arial", 14), Brushes.Gray, dateRectShadow, drawFormat);
                        g.DrawString(timestr, new Font("Arial", 64), TextBrush, timeRect, drawFormat);
                        g.DrawString(datestr, new Font("Arial", 14), TextBrush, dateRect, drawFormat);

                        //DEBUG: Test BUtton3D
                        //DrawButton3D(b, "Test");

                        break;
                    }

                case "Climate":
                    {
                        // Screen Specific INI parameters
                        string strThermType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ThermType", "0", CFG_FILENAME);
                        string strThermDevice = m_objApp.ifHSApp.GetINISetting(strINIsection, "ThermDevice", "", CFG_FILENAME);

                        DrawNewFrame(b, x, y, d);
                        DrawSidebar(b, strSideBar);

                        // Initialize variables for thermostat data
                        string CurOper = "0", CurTemp = "0", CurMode = "0", HeatSet = "0", CoolSet = "0", ModeSet = "0", FanSet = "0", HoldSet = "0";

                        // Retreive data and validate for Thermostat
                        try
                        {
                            if (strThermType == "Homeseer")
                            {
                                // Satisfy crazy HS requirement to use ref for command to send
                                string GetCurrentMode = "GetCurrentMode";
                                string GetTemp = "GetTemp";
                                string GetHeatSet = "GetHeatSet";
                                string GetCoolSet = "GetCoolSet";
                                string GetModeSet = "GetModeSet";
                                string GetFanMode = "GetFanMode";
                                string GetHoldMode = "GetHoldMode";

                                // Read values from HS
                                CurOper = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetCurrentMode, 0);
                                CurTemp = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetTemp, 0);
                                HeatSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetHeatSet, 0);
                                CoolSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetCoolSet, 0);
                                ModeSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetModeSet, 0);
                                FanSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetFanMode, 0);
                                HoldSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetHoldMode, 0);
                            }
                            else
                            {
                                int thermID = Convert.ToInt32(strThermDevice);
                                object[] parameter = new object[2];
                                parameter[0] = thermID;
                                parameter[1] = 1;
                                Object thermObj = m_objApp.ifHSApp.Plugin(strThermType);
                                Type type = thermObj.GetType();

                                // Read values from HS
                                CurOper = type.InvokeMember("GetOperating", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                                CurTemp = type.InvokeMember("GetTemp", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                                CurMode = type.InvokeMember("GetCurrentMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                                HeatSet = type.InvokeMember("GetHeatSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                                CoolSet = type.InvokeMember("GetCoolSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                                ModeSet = type.InvokeMember("GetModeSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                                FanSet = type.InvokeMember("GetFanMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                                HoldSet = type.InvokeMember("GetHoldMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            }
                            
                        }
                        catch (Exception ex)
                        {
                            // There was an error getting the thermostat data from Homeseer
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "DrawScreen(Climate): " + ex);
                        }

                        // Set String Formatting
                        StringFormat fmtCenter = new StringFormat();
                        fmtCenter.Alignment = StringAlignment.Center;
                        fmtCenter.LineAlignment = StringAlignment.Center;
                        StringFormat fmtLeft = new StringFormat();
                        fmtLeft.Alignment = StringAlignment.Near;
                        fmtLeft.LineAlignment = StringAlignment.Near;
                        StringFormat fmtRight = new StringFormat();
                        fmtRight.Alignment = StringAlignment.Far;
                        fmtRight.LineAlignment = StringAlignment.Center;

                        

                        // Display current temp
                        RectangleF CurTempRect = new RectangleF(60, 35 + yOffset, 130, 60);
                        g.DrawString(CurTemp, new Font("Arial", 48), TextBrush, CurTempRect, fmtRight);
                        RectangleF TempLabelRect = new RectangleF(180, 35 + yOffset, 50, 40);
                        g.DrawString("Room" + (char)10 + "°F", new Font("Arial", 8), TextBrush, TempLabelRect, fmtLeft);

                        // Display run state
                        String strCurState = "Cannot read status";
                        switch (CurMode)
                        {
                            case "0":
                                strCurState = "System Idle";
                                break;

                            case "1":
                                strCurState = "System is Heating";
                                break;

                            case "2":
                                strCurState = "System is Cooling";
                                break;

                            case "4":
                                strCurState = "Emergency Heat";
                                break;
                        }
                        Rectangle RunStateRect = new Rectangle(75, 108 + yOffset - yScaleback, 190, 28);
                        Rectangle RunStateShadow = new Rectangle(RunStateRect.X + 1, RunStateRect.Y + 1, RunStateRect.Width, RunStateRect.Height);
                        g.DrawString(strCurState, new Font("Arial", 14), Brushes.Gray, RunStateShadow, fmtLeft);
                        g.DrawString(strCurState, new Font("Arial", 14), TextBrush, RunStateRect, fmtLeft);

                        // Display HOLD set
                        if (HoldSet == "1")
                        {
                            Rectangle HoldSetRect = new Rectangle(260, 110 + yOffset, 25, 28);
                            if (color)
                            {
                                Bitmap HoldLabel = new Bitmap(Properties.Resources._lock);
                                g.DrawImageUnscaled(HoldLabel, HoldSetRect);
                            }
                            else
                            {
                                Pen cPen = new Pen(Brushes.Black, 5);
                                g.DrawEllipse(cPen, 263, 110, 12, 12);
                                g.FillRectangle(Brushes.Black, 260, 118, 19, 17);
                            }
                        }

                        // Display temp set points for mode currently set
                        if (ModeSet == "1" || ModeSet == "3")  // Heat
                        {
                            Rectangle HeatLabelRect = new Rectangle(220, 35 + yOffset, 24, 24);
                            Bitmap HeatLabel = new Bitmap(Properties.Resources.heat);
                            g.DrawImageUnscaled(HeatLabel, HeatLabelRect);

                            //g.DrawString("HEAT", new Font("Arial", 10), TextBrush, HeatLabelRect, fmtCenter);
                            RectangleF HeatSetRect = new RectangleF(242, 32 + yOffset, 44, 28);
                            g.DrawString(HeatSet, new Font("Arial", 22), TextBrush, HeatSetRect, fmtLeft);

                            // Increment yOffset for next item
                            yOffset += 25;
                        }
                        if (ModeSet == "2" || ModeSet == "3")  // Cool
                        {
                            Rectangle CoolLabelRect = new Rectangle(220, 35 + yOffset, 24, 24);
                            Bitmap CoolLabel = new Bitmap(Properties.Resources.cool);
                            g.DrawImageUnscaled(CoolLabel, CoolLabelRect);

                            RectangleF CoolSetRect = new RectangleF(242, 32 + yOffset, 44, 28);
                            g.DrawString(CoolSet, new Font("Arial", 22), TextBrush, CoolSetRect, fmtLeft);

                            // Increment yOffset for next item
                            yOffset += 25;
                        }
                        if (FanSet == "1")
                        {
                            Rectangle FanLabelRect = new Rectangle(220, 35 + yOffset, 64, 24);
                            Bitmap FanOn = new Bitmap(Properties.Resources.fan_on);
                            g.DrawImageUnscaled(FanOn, FanLabelRect);
                        }

                        // Climate Break
                        break;
                    }

                case "CustomAlert":
                    {
                        DrawNewFrame(b, x, y, d);

                        // Process values
                        Bitmap AlertIcon = new Bitmap(65, 65);
                        if (arrParameters.Length < 3)
                            AlertIcon = Properties.Resources.alert_icon;
                        else
                        {
                            switch (arrParameters[3])
                            {
                                case "Notice":
                                    AlertIcon = Properties.Resources.alert_icon;
                                    break;
                                case "Error":
                                    AlertIcon = Properties.Resources.error_icon;
                                    break;
                                case "Information":
                                    AlertIcon = Properties.Resources.information_icon;
                                    break;
                                default:
                                    // In the future, this should attempt to read and scale a file input
                                    break;
                            }
                        }

                        // Set String Formatting
                        StringFormat drawFormat = new StringFormat();
                        drawFormat.Alignment = StringAlignment.Center;
                        drawFormat.LineAlignment = StringAlignment.Near;
                        //drawFormat.FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip;

                        // Draw Alert Icon
                        Rectangle AlertIconRect = new Rectangle(60 + xOffset, 40 + yOffset, 65, 65);
                        g.DrawImageUnscaled(AlertIcon, AlertIconRect);

                        // Setup Alert Text Rectangle
                        Rectangle AlertTextRect = new Rectangle(124 + xOffset, 40 + yOffset, 150, 90);
                        int intFontSize = 24;

                        // Loop until value text fits in the rectangle
                        bool fits = false;
                        do
                        {
                            //Get a new font
                            Font font = new Font("Arial", intFontSize);

                            //Get the size of the text
                            SizeF szText = g.MeasureString(arrParameters[1], font, AlertTextRect.Width, drawFormat);

                            //If the size of text fits in the rectangle, then we'll stick with this font size
                            if (szText.Height <= AlertTextRect.Height)
                                fits = true;

                            // Still too big, decrease font size
                            if (!fits)
                                --intFontSize;

                            // Clean up font
                            if (font != null)
                                font.Dispose();
                        } while (!fits);

                        // Print Text (size and wrap)
                        Font AlertFont = new Font("Arial", intFontSize);
                        g.DrawString(arrParameters[1], AlertFont, TextBrush, AlertTextRect, drawFormat);
                                                
                        break;
                    }
            }

            // Return Bitmap
            return b;
        }

        #endregion


        #region "  Private Methods  "
        private Bitmap DrawNewFrame(Bitmap b, int x, int y, int d)
        {
            // Initialize Graphics
            Graphics g = Graphics.FromImage(b);

            //string text = String.Format("Slate Blue has these ARGB values: Alpha:{0}, " + "red:{1}, green: {2}, blue {3}", new object[] { a, r, g, b });
            
            //g.DrawString(text, new Font(this.Font, FontStyle.Italic), new SolidBrush(slateBlue), new RectangleF(new PointF(0.0F, 0.0F), this.Size));

            if (y > 150 && d > 5)
            {

                // Draw left side pane
                GraphicsPath path = RoundedRectangle.Create(4, 4, 54, y - 4);
                g.FillPath(Brushes.Gray, path);

                path = RoundedRectangle.Create(2, 2, 54, y - 4);
                g.FillPath(Brushes.White, path);
                
            }

            else
            {

                // Create a new pen
                Pen blackMediumPen = new Pen(Brushes.Black);

                // Set the thickness
                blackMediumPen.Width = (2.0F);

                // Set the LineJoin property.
                blackMediumPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Bevel;

                // Begin DrawLine code, enable AntiAlias for all future calls
                //g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                // Draw screen lines
                g.DrawLine(blackMediumPen, 55, 0, 55, y);
                g.DrawLine(blackMediumPen, 55, 32, x, 32);

                //Dispose of the pen.
                blackMediumPen.Dispose();

            }

            // Draw a rectangle.
            //g.DrawRectangle(blackMediumPen, new Rectangle(40, 40, 150, 200));

            // Draw Status Icons
            // Sound Enabled

            // Security Warning

            // HVAC Warning

            

            
            
            // DEBUG: Save Bitmap data to file
            //b.Save("test.png", ImageFormat.Png);

            // Return Bitmap
            return b;
        }

        private Bitmap DrawClock(Bitmap b, String strTimeFormat)
        {

            

            // Return Bitmap
            return b;

        }

        private Bitmap DrawThermostat(Bitmap b, string thermType, string thermDevice)
        {
            

            // Return Bitmap
            return b;

        }

        private Bitmap DrawSidebar(Bitmap b, string strSideBar)
        {
            // Initialize Graphics
            Graphics g = Graphics.FromImage(b);

            try
            {
                /*
                // Look up screen parameters from INI
                string strINIsection = "sidebar-" + strSideBar;
                string strDev1 = m_objApp.ifHSApp.GetINISetting(strINIsection, "Item1", "|", CFG_FILENAME);
                string[] arrDev1 = strDev1.Split('|');
                string strDev2 = m_objApp.ifHSApp.GetINISetting(strINIsection, "Item2", "|", CFG_FILENAME);
                string[] arrDev2 = strDev2.Split('|');
                string strDev3 = m_objApp.ifHSApp.GetINISetting(strINIsection, "Item3", "|", CFG_FILENAME);
                string[] arrDev3 = strDev3.Split('|');
                Array[] arrDevs = { arrDev1, arrDev2, arrDev3 };

                int xv = 0, yv = 0, wv = 55, hv = 34;
                int xl = 0, yl = 34, wl = 55, hl = 14;

                // Set formatting constants
                StringFormat fmtValue = new StringFormat();
                fmtValue.Alignment = StringAlignment.Center;
                fmtValue.LineAlignment = StringAlignment.Far;

                StringFormat fmtLabel = new StringFormat();
                fmtLabel.Alignment = StringAlignment.Center;
                fmtLabel.LineAlignment = StringAlignment.Near;

                foreach (string[] arrDev in arrDevs)
                {
                    // Setup value parameters
                    int intFontSzV = 24;
                    string strValue;
                    RectangleF rectValue = new RectangleF(xv, yv, wv, hv);

                    // Get string from HS based on value type specified
                    switch (arrDev[2])
                    {
                        case "Value":
                            strValue = m_objApp.ifHSApp.DeviceValue(arrDev[0]).ToString();
                            break;

                        case "String":
                            strValue = m_objApp.ifHSApp.DeviceString(arrDev[0]);
                            break;

                        case "Weather":
                             if (arrDev[3] ==

                        default:
                            strValue = "ERROR";
                            break;
                    }

                    // Add suffix string to end of value string
                    strValue = strValue + arrDev[3];

                    // Loop until value text fits in the rectangle
                    while (true)
                    {
                        //Get a new font
                        Font font = new Font("Arial", intFontSzV);

                        //Get the size of the text
                        SizeF szText = g.MeasureString(strValue, font);

                        //If the size of text fits in the rectangle, then we'll stick with this font size
                        if ((szText.Height <= rectValue.Height) && (szText.Width <= rectValue.Width))
                            break;

                        // Still too big, decrease font size
                        --intFontSzV;
                    }

                    // Draw value string
                    Font fntValue = new Font("Arial", intFontSzV);
                    g.DrawString(strValue, fntValue, Brushes.Black, rectValue, fmtValue);

                    // Setup label parameters
                    int intFontSzL = 11;
                    RectangleF rectLabel = new RectangleF(xl, yl, wl, hl);
                    string strLabel = arrDev[1];

                    // Loop until label text fits in the rectangle
                    while (true)
                    {
                        //Get a new font
                        Font font = new Font("Arial", intFontSzL);

                        //Get the size of the text
                        SizeF szText = g.MeasureString(strLabel, font);

                        //If the size of text fits in the rectangle, then we'll stick with this font size
                        if ((szText.Height <= rectLabel.Height) && (szText.Width <= rectLabel.Width))
                            break;

                        // Still too big, decrease font size
                        --intFontSzL;
                    }

                    // Draw label string
                    Font fntLabel = new Font("Arial", intFontSzL);
                    g.DrawString(strLabel, fntLabel, Brushes.Black, rectLabel, fmtLabel);

                    // Move to next item: position for new rectangles
                    yv = yv + 48;
                    yl = yl + 48;

                }
                */

                // Return Bitmap
                return b;
            }

            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "DrawSidebar: Sidebar '"+strSideBar+"' failed to load, check configuration");

                return b;
            }
        }

        private Bitmap DrawAlertIcons(Bitmap b)
        {
            // Initialize Graphics
            Graphics g = Graphics.FromImage(b);

            // Initialize Variables
            int x = b.Width;
            int y = 0;

            // Define initial point for first icon
            Point p = new Point(x, y);
            
            // Define Icon size based on thene for pasting icon
            Size s = new Size(40, 30);

            // Define icons to display
            List<String> iconList = new List<String>();
            
            // Go through configured custom icons
            int iconIndex = 0;
            while (m_objApp.ifHSApp.GetINISetting("screen1", "CustomIcon" + iconIndex, "", clsIPPhoneXMLApp.CFG_FILENAME) != "")
            {
                iconList.Add(m_objApp.ifHSApp.GetINISetting("screen1", "CustomIcon" + iconIndex, "", clsIPPhoneXMLApp.CFG_FILENAME));
                iconIndex++;
            }

            // Define Rectangle for pasting icon into image
            Rectangle r = new Rectangle(p, s);

            // Create icon from file and paste into bitmap
            g.DrawImage(Image.FromFile(iconList.ToString()), r);


            // Return Bitmap
            return b;

        }

        private Bitmap DrawButton3D(Bitmap b, string text)
        {
            // Set button colors
            Color gradientTop = Color.FromArgb(255, 44, 85, 177);
            Color gradientBottom = Color.FromArgb(255, 153, 198, 241);
            
            // Set String Formatting
            StringFormat drawFormat = new StringFormat();
            drawFormat.Alignment = StringAlignment.Center;
            drawFormat.LineAlignment = StringAlignment.Center;

            Graphics g = Graphics.FromImage(b);

            // TODO: This is a static test button
            Rectangle ButtonRect = new Rectangle(190, 50, 50, 40);

            // Fill the background
            using (SolidBrush backgroundBrush = new SolidBrush(Color.Wheat)) {
            g.FillRectangle(backgroundBrush, ButtonRect);
            }
            // Paint the outer rounded rectangle
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle outerRect = new Rectangle(ButtonRect.X, ButtonRect.Y, ButtonRect.Width - 1, ButtonRect.Height - 1);
            using (GraphicsPath outerPath = RoundedRectangle3D(outerRect, 5, 0)) {
            using (LinearGradientBrush outerBrush = new LinearGradientBrush(outerRect, gradientTop, gradientBottom, LinearGradientMode.Vertical)) {
            g.FillPath(outerBrush, outerPath);
            }
            using (Pen outlinePen = new Pen(gradientTop)) {
            g.DrawPath(outlinePen, outerPath);
            }
            }
            // Paint the highlight rounded rectangle
            Rectangle innerRect = new Rectangle(ButtonRect.X, ButtonRect.Y, ButtonRect.Width - 1, ButtonRect.Height / 2 - 1);
            using (GraphicsPath innerPath = RoundedRectangle3D(innerRect, 5, 2)) {
            using (LinearGradientBrush innerBrush = new LinearGradientBrush(innerRect, Color.FromArgb(255, Color.White), Color.FromArgb(0, Color.White), LinearGradientMode.Vertical)) {
            g.FillPath(innerBrush, innerPath);
            }
            }
            // Paint the text
            g.DrawString(text, new Font("Arial", 12),Brushes.Black, outerRect, drawFormat);
            
            // Return Bitmap
            return b;
        }

        private GraphicsPath RoundedRectangle3D(Rectangle boundingRect, int cornerRadius, int margin)
        {
            GraphicsPath roundedRect = new GraphicsPath();
            roundedRect.AddArc(boundingRect.X + margin, boundingRect.Y + margin, cornerRadius * 2, cornerRadius * 2, 180, 90);
            roundedRect.AddArc(boundingRect.X + boundingRect.Width - margin - cornerRadius * 2, boundingRect.Y + margin, cornerRadius * 2, cornerRadius * 2, 270, 90);
            roundedRect.AddArc(boundingRect.X + boundingRect.Width - margin - cornerRadius * 2, boundingRect.Y + boundingRect.Height - margin - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0, 90);
            roundedRect.AddArc(boundingRect.X + margin, boundingRect.Y + boundingRect.Height - margin - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90, 90);
            roundedRect.CloseFigure();
            return roundedRect;
        }
        
        private abstract class RoundedRectangle
        {
            public enum RectangleCorners
            {
                None = 0, TopLeft = 1, TopRight = 2, BottomLeft = 4, BottomRight = 8,
                All = TopLeft | TopRight | BottomLeft | BottomRight
            }

            public static GraphicsPath Create(int x, int y, int width, int height, int radius, RectangleCorners corners)
            {
                int xw = x + width;
                int yh = y + height;
                int xwr = xw - radius;
                int yhr = yh - radius;
                int xr = x + radius;
                int yr = y + radius;
                int r2 = radius * 2;
                int xwr2 = xw - r2;
                int yhr2 = yh - r2;

                GraphicsPath p = new GraphicsPath();
                p.StartFigure();

                //Top Left Corner
                if ((RectangleCorners.TopLeft & corners) == RectangleCorners.TopLeft)
                {
                    p.AddArc(x, y, r2, r2, 180, 90);
                }
                else
                {
                    p.AddLine(x, yr, x, y);
                    p.AddLine(x, y, xr, y);
                }

                //Top Edge
                p.AddLine(xr, y, xwr, y);

                //Top Right Corner
                if ((RectangleCorners.TopRight & corners) == RectangleCorners.TopRight)
                {
                    p.AddArc(xwr2, y, r2, r2, 270, 90);
                }
                else
                {
                    p.AddLine(xwr, y, xw, y);
                    p.AddLine(xw, y, xw, yr);
                }

                //Right Edge
                p.AddLine(xw, yr, xw, yhr);

                //Bottom Right Corner
                if ((RectangleCorners.BottomRight & corners) == RectangleCorners.BottomRight)
                {
                    p.AddArc(xwr2, yhr2, r2, r2, 0, 90);
                }
                else
                {
                    p.AddLine(xw, yhr, xw, yh);
                    p.AddLine(xw, yh, xwr, yh);
                }

                //Bottom Edge
                p.AddLine(xwr, yh, xr, yh);

                //Bottom Left Corner
                if ((RectangleCorners.BottomLeft & corners) == RectangleCorners.BottomLeft)
                {
                    p.AddArc(x, yhr2, r2, r2, 90, 90);
                }
                else
                {
                    p.AddLine(xr, yh, x, yh);
                    p.AddLine(x, yh, x, yhr);
                }

                //Left Edge
                p.AddLine(x, yhr, x, yr);

                p.CloseFigure();
                return p;
            }

            public static GraphicsPath Create(Rectangle rect, int radius, RectangleCorners c)
            { return Create(rect.X, rect.Y, rect.Width, rect.Height, radius, c); }

            public static GraphicsPath Create(int x, int y, int width, int height, int radius)
            { return Create(x, y, width, height, radius, RectangleCorners.All); }

            public static GraphicsPath Create(Rectangle rect, int radius)
            { return Create(rect.X, rect.Y, rect.Width, rect.Height, radius); }

            public static GraphicsPath Create(int x, int y, int width, int height)
            { return Create(x, y, width, height, 5); }

            public static GraphicsPath Create(Rectangle rect)
            { return Create(rect.X, rect.Y, rect.Width, rect.Height); }
        }

        #endregion

    }
}

//function drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$fontcolor) {
//    // Standard Font Setup
//    $font = 'fonts/arial.ttf';
//    $fontangle = 0;
	
//    ### Get exact dimensions of text string
//    $box = @imageTTFBbox($fontsize,$fontangle,$font,$text);
	
//    ### Get width of text from dimensions
//    $textwidth = abs($box[4] - $box[0]);
	
//    ### Get height of text from dimensions
//    $textheight = abs($box[5] - $box[1]);
	
//    ### Get x-coordinate of centered text horizontally using length of the image and length of the text
//    $xcord = ($imagewidth/2)-($textwidth/2)-2 + $adjustright;
	
//    ### Get y-coordinate of centered text vertically using height of the image and height of the text
//    $ycord = ($imageheight/2)+($textheight/2) + $adjustdown;
	
//    ### Declare completed image with colors, font, text, and text location
//    imagettftext ( $im, $fontsize, $fontangle, $xcord, $ycord, $fontcolor, $font, $text );
//}

//// Create the image
//$im = imagecreatetruecolor(294, 140);

//// Create some colors
//$white = imagecolorallocate($im, 255, 255, 255);
//$grey = imagecolorallocate($im, 128, 128, 128);
//$black = imagecolorallocate($im, 0, 0, 0);
//imagefilledrectangle($im, 0, 0, 298, 144, $white);

//// Draw background
//imagesetthickness  ($im, 2);
//imageline($im, 55, 0, 55, 140, $black);
//imageline($im, 55, 32, 294, 32, $black);

//$month = date('F');
//$date = date('j');
//$day = date('l');
//$hours = date('G');
//$minutes = date('i');
//$Length = 132;

//// Abbreviate month if day is 'Wednesday'

//if (date('N') == 3) {
//    if (date('n') == 9 || 11) {
//        $month = date('M') . ".";
//    }
//}
	
//    if ($hours <= 11) {
//        $ampm="a.m.";
       
//        if ($hours == 0) {
//            $hours = 12;
//        }
//    }
    
//    else if ($hours > 11 && $hours < 18) {
//        $ampm="p.m.";

//        if ($hours > 12) {
//            $hours-=12;
//        }
//    }
//    else if ($hours > 17 && $hours < 21) {
//        $ampm="p.m.";
//        $hours-=12;
//    }
//    else if ($hours > 20) {
//        $ampm="p.m.";
//        $hours-=12;
//    }

//// Draw Clock Shadow
//$imagewidth = '250';
//$imageheight = '65';
//$adjustright = '48';
//$adjustdown = '44';
//$text = $hours . ':' . $minutes;
//$fontsize = '72';
//drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$grey);

//// Draw Date Shadow
//$imagewidth = '250';
//$imageheight = '30';
//$adjustright = '51';
//$adjustdown = '109';
//$text = $day .', '. $month .' '. $date;
//$fontsize = '16';
//drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$grey);
    
//// Draw Clock
//$imagewidth = '250';
//$imageheight = '65';
//$adjustright = '44';
//$adjustdown = '40';
//$text = $hours . ':' . $minutes;
//$fontsize = '72';
//drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$black);

//// Draw Date
//$imagewidth = '250';
//$imageheight = '30';
//$adjustright = '50';
//$adjustdown = '108';
//$text = $day .', '. $month .' '. $date;
//$fontsize = '16';
//drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$black);

///****************************************
// *  Weather Data Retrieval and Display  *
// ****************************************/

//// Retrieve XML weather data
//$xmlStr = file_get_contents($xmlurl_weather);
//$xml = simplexml_load_string($xmlStr);

//// Draw Weather Icon
//if (file_exists("icons/Weather-".$xml->icon.".png")) {
//    // Set day or night mode
//    // TODO: Add day/night function
//    $weather_icon = imagecreatefrompng("icons/Weather-".$xml->icon.".png");
//} else {	
//    $weather_icon = imagecreatefrompng("icons/Weather-unknown.png");
//}
//imagecopy($im, $weather_icon, 0, 0, 0, 0, 54, 54);

//// Draw Temp Outdoor
//$imagewidth = '54';
//$imageheight = '50';
//$adjustright = '0';
//$adjustdown = '44';
//$text = $xml->temp_f;
//$fontsize = '24';
//drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$black);

//// Draw Temp Outdoor title
//$imagewidth = '54';
//$imageheight = '14';
//$adjustright = '0';
//$adjustdown = '82';
//$text = 'Outdoor';
//$fontsize = '10';
//drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$black);

///*****************************************
// * Automation Data Retrieval and Display *
// *****************************************/

//// Retrieve HomeSeer XML data
//$xmlStr = file_get_contents($xmlurl_homeseer);
//$xml = simplexml_load_string($xmlStr);

//// Draw Temp Indoor
//$imagewidth = '54';
//$imageheight = '50';
//$adjustright = '0';
//$adjustdown = '88';
//$text = $xml->climate->temperature;
//$fontsize = '24';
//drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$black);

//// Draw Temp Indoor title
//$imagewidth = '54';
//$imageheight = '14';
//$adjustright = '0';
//$adjustdown = '126';
//$text = 'Indoor';
//$fontsize = '10';
//drawtextcenter($im,$imagewidth,$imageheight,$adjustright,$adjustdown,$text,$fontsize,$black);

//// HVAC Alert Display
//if ($xml->climate->mode == 0 || $xml->climate->hold == 1 || $xml->climate->fan == 1) {
//    $alert_icons[] = imagecreatefrompng("icons/Alert-hvac.png");
//}

//// Security Alert Display
//if ($xml->insteon->garagedoor == 3) {
//    $alert_icons[] = imagecreatefrompng("icons/Alert-security.png");
//}


//// Draw Speaker
//$speaker_icon = imagecreatefrompng("icons/30px-Speaker_Icon.png");
//imagecopy($im, $speaker_icon, 260, 0, 0, 0, 30, 30);

//// Draw Alert Icons (if any)
//if (isset($alert_icons)) {
//    $adjustright = 220;
//    foreach ($alert_icons as $icon) {
//        imagecopy($im, $icon, $adjustright, 0, 0, 0, 40, 30);
//        $adjustright -= 40;
//    }
//}

//// Using imagepng() results in clearer text compared with imagejpeg()
//imagepng($im);
//imagedestroy($im);