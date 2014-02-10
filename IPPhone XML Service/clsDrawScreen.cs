using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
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
        public Bitmap DrawScreen(string strScreen)
        {
            // Look up screen parameters from INI
            string strINIsection = "screen-" + strScreen;
            string strScreenType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenType", "", CFG_FILENAME);
            string ScreenTitle = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenTitle", strScreen, CFG_FILENAME);
            string NoticeArea = m_objApp.ifHSApp.GetINISetting(strINIsection, "NoticeArea", "true", CFG_FILENAME);
            string SideBar = m_objApp.ifHSApp.GetINISetting(strINIsection, "SideBar", "default", CFG_FILENAME);

            // Split display parameters
            /*string[] arrDisplay = strDisplay.Split(',');
            int x = Convert.ToInt32(arrDisplay[0]) - 4;   // subtract 4 from x and y values
            int y = Convert.ToInt32(arrDisplay[1]) - 4;
            bool color = false;
            if (arrDisplay[3] == "C")
                color = true;*/
            int x = 294;
            int y = 140;

            // Create new image objects
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "DEBUG: Creating screen (x=" + x.ToString() + ", y=" + y.ToString());
            Bitmap b = new Bitmap(x, y);
            Graphics g = Graphics.FromImage(b);

            // Screen items dependent on type
            switch (strScreenType) {
                case "Clock":
                    {
                        // Screen Specific INI parameters
                        string strTimeFormat = m_objApp.ifHSApp.GetINISetting(strINIsection, "TimeFormat", "0", CFG_FILENAME);

                        DrawNewFrame(b, x, y);
                        DrawClock(b, strTimeFormat);

                        break;
                    }

                case "Climate":
                    {
                        // Screen Specific INI parameters
                        string strThermType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ThermType", "0", CFG_FILENAME);
                        string strThermDevice = m_objApp.ifHSApp.GetINISetting(strINIsection, "ThermDevice", "", CFG_FILENAME);

                        DrawNewFrame(b, x ,y);
                        DrawSidebar(b);
                        DrawThermostat(b, strThermType, strThermDevice);

                        break;
                    }
            }

            // Return Bitmap
            return b;
        }

        #endregion


        #region "  Private Methods  "
        private Bitmap DrawNewFrame(Bitmap b, int x, int y)
        {
            // Initialize Graphics
            Graphics g = Graphics.FromImage(b);

            //string text = String.Format("Slate Blue has these ARGB values: Alpha:{0}, " + "red:{1}, green: {2}, blue {3}", new object[] { a, r, g, b });
            
            //g.DrawString(text, new Font(this.Font, FontStyle.Italic), new SolidBrush(slateBlue), new RectangleF(new PointF(0.0F, 0.0F), this.Size));

            // Create a new pen
            Pen blackMediumPen = new Pen(Brushes.Black);

            // Set the thickness
            blackMediumPen.Width = (2.0F);

            // Set the LineJoin property.
            blackMediumPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Bevel;

            // Begin DrawLine code, enable AntiAlias for all future calls
            //g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            
            // Draw screen lines
            g.DrawLine (blackMediumPen, 55, 0, 55, y);
            g.DrawLine (blackMediumPen, 55, 32, x, 32);

           
            // Draw left side pane


            // Draw a rectangle.
            //g.DrawRectangle(blackMediumPen, new Rectangle(40, 40, 150, 200));

            // Draw Status Icons
            // Sound Enabled

            // Security Warning

            // HVAC Warning

            

            //Dispose of the pen.
            blackMediumPen.Dispose();
            
            // DEBUG: Save Bitmap data to file
            //b.Save("test.png", ImageFormat.Png);

            // Return Bitmap
            return b;
        }

        private Bitmap DrawClock(Bitmap b, String strTimeFormat)
        {
            // Initialize Graphics
            Graphics g = Graphics.FromImage(b);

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
            RectangleF timeRect = new RectangleF(44, 33, 264, 90);
            RectangleF dateRect = new RectangleF(44, 114, 264, 26);
            RectangleF timeRectShadow = new RectangleF(timeRect.X + 3, timeRect.Y + 3, timeRect.Width, timeRect.Height);
            RectangleF dateRectShadow = new RectangleF(dateRect.X + 1, dateRect.Y + 1, dateRect.Width, dateRect.Height);
            g.DrawString(timestr, new Font("Arial", 64), Brushes.Gray, timeRectShadow, drawFormat);
            g.DrawString(datestr, new Font("Arial", 14), Brushes.Gray, dateRectShadow, drawFormat);
            g.DrawString(timestr, new Font("Arial", 64), Brushes.Black, timeRect, drawFormat);
            g.DrawString(datestr, new Font("Arial", 14), Brushes.Black, dateRect, drawFormat);

            // Return Bitmap
            return b;

        }

        private Bitmap DrawThermostat(Bitmap b, string thermType, string thermDevice)
        {
            // Initialize variables for thermostat data
            string CurOper = "0", CurTemp = "0", CurMode = "0", HeatSet = "0", CoolSet = "0", ModeSet = "0", FanSet = "0", HoldSet = "0";

            // Retreive data and validate for Thermostat
            switch (thermType)
            {
                case "Homeseer":
                    // Satisfy crazy HS requirement to use ref for command to send
                    string GetCurrentMode = "GetCurrentMode";
                    string GetTemp = "GetTemp";
                    string GetHeatSet = "GetHeatSet";
                    string GetCoolSet = "GetCoolSet";
                    string GetModeSet = "GetModeSet";
                    string GetFanMode = "GetFanMode";
                    string GetHoldMode = "GetHoldMode";

                    CurOper = m_objApp.ifHSApp.ControlThermostat(thermDevice, ref GetCurrentMode, 0);
                    CurTemp = m_objApp.ifHSApp.ControlThermostat(thermDevice, ref GetTemp, 0);
                    HeatSet = m_objApp.ifHSApp.ControlThermostat(thermDevice, ref GetHeatSet, 0);
                    CoolSet = m_objApp.ifHSApp.ControlThermostat(thermDevice, ref GetCoolSet, 0);
                    ModeSet = m_objApp.ifHSApp.ControlThermostat(thermDevice, ref GetModeSet, 0);
                    FanSet = m_objApp.ifHSApp.ControlThermostat(thermDevice, ref GetFanMode, 0);
                    HoldSet = m_objApp.ifHSApp.ControlThermostat(thermDevice, ref GetHoldMode, 0);
                    break;

                case "Aprilaire":
                    {
                        int thermID = Convert.ToInt32(thermDevice);
                        object[] parameter = new object[2];
                        parameter[0] = thermID;
                        parameter[1] = 1;

                        try
                        {
                            Object thermObj = m_objApp.ifHSApp.Plugin("Aprilaire Thermostats");
                            Type type = thermObj.GetType();

                            CurOper = type.InvokeMember("GetOperating", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CurTemp = type.InvokeMember("GetTemp", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CurMode = type.InvokeMember("GetCurrentMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            HeatSet = type.InvokeMember("GetHeatSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CoolSet = type.InvokeMember("GetCoolSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            ModeSet = type.InvokeMember("GetModeSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            FanSet = type.InvokeMember("GetFanMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            HoldSet = type.InvokeMember("GetHoldMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                        }
                        catch (Exception ex)
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "DrawThermostat(Aprilaire): " + ex);
                        }
                        break;
                    }

                case "HAI":
                    {
                        int thermID = Convert.ToInt32(thermDevice);
                        object[] parameter = new object[2];
                        parameter[0] = thermID;
                        parameter[1] = 1;

                        try
                        {
                            Object thermObj = m_objApp.ifHSApp.Plugin("HAI RC Thermostat");
                            Type type = thermObj.GetType();

                            CurOper = type.InvokeMember("GetOperating", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CurTemp = type.InvokeMember("GetTemp", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CurMode = type.InvokeMember("GetCurrentMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            HeatSet = type.InvokeMember("GetHeatSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CoolSet = type.InvokeMember("GetCoolSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            ModeSet = type.InvokeMember("GetModeSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            FanSet = type.InvokeMember("GetFanMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            HoldSet = type.InvokeMember("GetHoldMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                        }
                        catch (Exception ex)
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "DrawThermostat(HAI): " + ex);
                        }
                        break;
                    }

                case "Proliphix":
                    {
                        int thermID = Convert.ToInt32(thermDevice);
                        object[] parameter = new object[2];
                        parameter[0] = thermID;
                        parameter[1] = 1;

                        try
                        {
                            Object thermObj = m_objApp.ifHSApp.Plugin("Proliphix Thermostats");
                            Type type = thermObj.GetType();

                            CurOper = type.InvokeMember("GetOperating", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CurTemp = type.InvokeMember("GetTemp", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CurMode = type.InvokeMember("GetCurrentMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            HeatSet = type.InvokeMember("GetHeatSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            CoolSet = type.InvokeMember("GetCoolSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            ModeSet = type.InvokeMember("GetModeSet", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            FanSet = type.InvokeMember("GetFanMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                            HoldSet = type.InvokeMember("GetHoldMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter).ToString();
                        }
                        catch (Exception ex)
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "DrawThermostat(Proliphix): " + ex);
                        }
                        break;
                    }

                default:
                    CurOper = "Idle";
                    CurTemp = "Conf";
                    HeatSet = "Err";
                    CoolSet = "or";
                    ModeSet = "Auto";
                    FanSet = "Auto";
                    HoldSet = "Auto";
                    break;
            }

            // Initialize Graphics
            Graphics g = Graphics.FromImage(b);

            // Retrieve Thermostat values based on Thermostat model
            //switch (m_objApp.ifHSApp.GetINISetting("screen1", "TimeFormat", "0", clsIPPhoneXMLApp.CFG_FILENAME))
            
            // Set String Formatting
            StringFormat fmtCenter = new StringFormat();
            fmtCenter.Alignment = StringAlignment.Center;
            fmtCenter.LineAlignment = StringAlignment.Center;
            StringFormat fmtLeft = new StringFormat();
            fmtLeft.Alignment = StringAlignment.Near;
            fmtLeft.LineAlignment = StringAlignment.Center;
            StringFormat fmtRight = new StringFormat();
            fmtRight.Alignment = StringAlignment.Far;
            fmtRight.LineAlignment = StringAlignment.Center;

            // Display current temp
            RectangleF CurTempRect = new RectangleF(60, 34, 130, 60);
            g.DrawString(CurTemp, new Font("Arial", 48), Brushes.Black, CurTempRect, fmtRight);
            RectangleF TempLabelRect = new RectangleF(190, 34, 50, 40);
            g.DrawString("Room" + (char)10 + "°F", new Font("Arial", 12), Brushes.Black, TempLabelRect, fmtLeft);

            // Display temp set points for mode currently set
            switch (ModeSet)
            {
                case "0":  // Off
                    {
                        RectangleF OffModeLabel1 = new RectangleF(110, 94, 100, 18);
                        g.DrawString("Temp Control", new Font("Arial", 9), Brushes.Black, OffModeLabel1, fmtCenter);
                        RectangleF OffModeLabel2 = new RectangleF(110, 112, 100, 28);
                        g.DrawString("OFF", new Font("Arial", 18), Brushes.Black, OffModeLabel2, fmtCenter);
                        break;
                    }

                case "1":  // Heat
                    {
                        RectangleF HeatSetRect = new RectangleF(110, 94, 50, 30);
                        g.DrawString(HeatSet, new Font("Arial", 18), Brushes.Black, HeatSetRect, fmtCenter);
                        RectangleF HeatLabelRect = new RectangleF(110, 120, 50, 20);
                        g.DrawString("HEAT", new Font("Arial", 10), Brushes.Black, HeatLabelRect, fmtCenter);
                        break;
                    }

                case "2":  // Cool
                    {
                        RectangleF CoolSetRect = new RectangleF(175, 94, 50, 30);
                        g.DrawString(CoolSet, new Font("Arial", 18), Brushes.Black, CoolSetRect, fmtCenter);
                        RectangleF CoolLabelRect = new RectangleF(175, 120, 50, 20);
                        g.DrawString("COOL", new Font("Arial", 10), Brushes.Black, CoolLabelRect, fmtCenter);
                        break;
                    }

                case "3":  // Auto
                    {
                        RectangleF HeatSetRect = new RectangleF(110, 94, 50, 30);
                        g.DrawString(HeatSet, new Font("Arial", 18), Brushes.Black, HeatSetRect, fmtCenter);
                        RectangleF HeatLabelRect = new RectangleF(110, 120, 50, 20);
                        g.DrawString("HEAT", new Font("Arial", 10), Brushes.Black, HeatLabelRect, fmtCenter);
                        RectangleF OrLabelRect = new RectangleF(160, 96, 15, 28);
                        g.DrawString("to", new Font("Arial", 8), Brushes.Black, OrLabelRect, fmtCenter);
                        RectangleF CoolSetRect = new RectangleF(175, 94, 50, 30);
                        g.DrawString(CoolSet, new Font("Arial", 18), Brushes.Black, CoolSetRect, fmtCenter);
                        RectangleF CoolLabelRect = new RectangleF(175, 120, 50, 20);
                        g.DrawString("COOL", new Font("Arial", 10), Brushes.Black, CoolLabelRect, fmtCenter);
                        break;
                    }
            }

            if (FanSet == "1")
            {
                RectangleF FanLabelRect = new RectangleF(60, 95, 50, 15);
                g.DrawString("Fan", new Font("Arial", 10), Brushes.Black, FanLabelRect, fmtCenter);
                RectangleF FanSetRect = new RectangleF(60, 110, 50, 28);
                g.DrawString("ON", new Font("Arial", 14), Brushes.Black, FanSetRect, fmtCenter);
            }

            if (HoldSet == "1")
            {
                RectangleF HoldSetRect = new RectangleF(240, 78, 50, 58);
                Pen cPen = new Pen(Brushes.Black, 8);
                g.DrawEllipse(cPen, 248, 84, 32, 32);
                g.FillRectangle(Brushes.Black, 245, 100, 39, 34);
                RectangleF HoldLabelRect = new RectangleF(245, 100, 39, 34);
                g.DrawString("HOLD", new Font("Arial", 9), Brushes.White, HoldLabelRect, fmtCenter);
            }

            // Return Bitmap
            return b;

        }

        private Bitmap DrawSidebar(Bitmap b)
        {
            // Initialize Graphics
            Graphics g = Graphics.FromImage(b);

            // Initialize Variables
            string month, day, datestr, timestr;

            // Set String Formatting
            StringFormat drawFormat = new StringFormat();
            drawFormat.Alignment = StringAlignment.Center;
            drawFormat.LineAlignment = StringAlignment.Center;

            // Draw Clock and Date (draw shadow first so it's behind)
            RectangleF conditionsRect = new RectangleF(0, 0, 55, 48);
            RectangleF outsideTempRect = new RectangleF(0, 48, 55, 38);
            RectangleF outsideTitleRect = new RectangleF(0, 82, 55, 8);
            RectangleF insideTempRect = new RectangleF(0, 94, 55, 38);
            RectangleF insideTitleRect = new RectangleF(0, 128, 55, 8);
            g.DrawString("Sunny", new Font("Arial", 12), Brushes.Black, conditionsRect, drawFormat);
            g.DrawString("46", new Font("Arial", 24), Brushes.Black, outsideTempRect, drawFormat);
            g.DrawString("Outside", new Font("Arial", 10), Brushes.Black, outsideTitleRect, drawFormat);
            g.DrawString("72", new Font("Arial", 24), Brushes.Black, insideTempRect, drawFormat);
            g.DrawString("Inside", new Font("Arial", 10), Brushes.Black, insideTitleRect, drawFormat);

            // Return Bitmap
            return b;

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