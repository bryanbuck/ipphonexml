using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Scheduler;
using Scheduler.Classes;

namespace HSPI_IPPHONEXML
{
    [Serializable]
    class clsWriteXML
    {
        #region "  Enumerations and Constants   "
        //	Define configuration filename
        public const string CFG_FILENAME = "hspi_ipphonexml.ini";

        #endregion

        #region "  Members  "
        // Get present instance of clsIPPhoneXMLApp
        private clsIPPhoneXMLApp m_objApp = clsIPPhoneXMLApp.GetInstance();

        #endregion

        #region "  Public Methods  "

        public string WriteScreen(String strScreen, String strParameters, String strDevInfo, String strPrevScreen)
        {
            // Look up screen parameters from INI
            string AppTitle = m_objApp.ifHSApp.GetINISetting("global", "AppTitle", "", CFG_FILENAME);
            string strINIsection = "screen-" + strScreen;
            string ScreenType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenType", "", CFG_FILENAME);
            string ScreenTitle = m_objApp.ifHSApp.GetINISetting("screens", strScreen, strScreen, CFG_FILENAME);
            string CloseDest = m_objApp.ifHSApp.GetINISetting(strINIsection, "CloseDest", "^close", CFG_FILENAME);
            string Softkeys = m_objApp.ifHSApp.GetINISetting(strINIsection, "Softkeys", "", CFG_FILENAME);
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();
            XmlDocument xmlDoc = new XmlDocument();
            int skeyIndex = 1;
            bool bolExit;

            // If screen name is an internal screen, then populate appropriate ScreenType since it doesn't exist in ini
            if (strScreen == "Index")
                ScreenType = "Index";
            if (strScreen == "refresh")
                ScreenType = "Refresh";
            if (strScreen == "^customalert")
            {
                ScreenType = "CustomAlert";
                CloseDest = "^referer";
            }

            // Determine whether or not we need an Exit softkey prior to screen type specific stuff
            if (CloseDest == "^disable")
                bolExit = false;
            else
            {
                bolExit = true;
                if (CloseDest == "^referer")
                {
                    if (strPrevScreen != null && strPrevScreen != strScreen)
                        CloseDest = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strPrevScreen;
                    else if (strScreen != "Index")
                        CloseDest = "http://" + ipaddr + "/ipphonexml.aspx?screen=Index";
                    else
                        CloseDest = "Init:Services";
                }
                else if (!CloseDest.StartsWith("^"))
                    CloseDest = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + CloseDest;
                else
                    CloseDest = "Init:Services";
            }

            // Compile XML based on screen type
            switch (ScreenType)
            {
                case "Index":
                    {
                        try
                        {
                            // Get list of screens 
                            string strScreens = m_objApp.ifHSApp.GetINISection("screens", CFG_FILENAME);
                            string[] arrScreens = strScreens.Split('\0');

                            // Create XML root object
                            XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneMenu");
                            xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                            //xmlObject.SetAttribute("onAppFocusGained", "http://" + ipaddr + "/ipphonexml.aspx");
                            //xmlObject.SetAttribute("onAppFocusLost", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Background");
                            //xmlObject.SetAttribute("onAppClosed", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Closed");

                            // Add object properties
                            XmlElement Title = xmlDoc.CreateElement("Title");
                            Title.InnerText = AppTitle;
                            xmlObject.AppendChild(Title);

                            XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                            Prompt.InnerText = "Screen Index";
                            xmlObject.AppendChild(Prompt);

                            // Add a menu item for each screen
                            foreach (string screen in arrScreens)
                            {
                                string[] arrScreenItem = screen.Split('=');
                                XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                                XmlElement Name = xmlDoc.CreateElement("Name");
                                if (arrScreenItem[1] != "")   // If Screen Title blank, use Screen Name
                                    Name.InnerText = arrScreenItem[1];
                                else
                                    Name.InnerText = arrScreenItem[0];
                                x_MenuItem.AppendChild(Name);

                                XmlElement URL = xmlDoc.CreateElement("URL");
                                URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + arrScreenItem[0] + "&prevscr=Index";
                                x_MenuItem.AppendChild(URL);

                                xmlObject.AppendChild(x_MenuItem);
                            }

                            // Add Select Softkey
                            XmlElement SoftkeyTemp = xmlDoc.CreateElement("SoftKeyItem");
                            XmlElement Name1 = xmlDoc.CreateElement("Name");
                            Name1.InnerText = "Select";
                            SoftkeyTemp.AppendChild(Name1);
                            XmlElement URL1 = xmlDoc.CreateElement("URL");
                            URL1.InnerText = "SoftKey:Select";
                            SoftkeyTemp.AppendChild(URL1);
                            XmlElement Position1 = xmlDoc.CreateElement("Position");
                            Position1.InnerText = "1";
                            SoftkeyTemp.AppendChild(Position1);
                            xmlObject.AppendChild(SoftkeyTemp);
                            skeyIndex++;

                            // Add Exit Softkey
                            XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                            XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                            xmlObject.AppendChild(ExitKey);

                            return xmlObject.OuterXml;
                        }
                        catch
                        {
                            // Return raw XML string
                            return "<CiscoIPPhoneText appId=\"BCSTech/ipphonexml\">\n" +
                                "<Title>" + AppTitle + "</Title>\n" +
                                "<Prompt>Screen Index</Prompt>\n" +
                                "<Text>No screens have been configured. Configure screens in HomeSeer web GUI.</Text>\n" +
                                "</CiscoIPPhoneText>";
                        }
                    }

                case "Clock":
                    {
                        // Create XML root object
                        XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneGraphicFileMenu");
                        xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                        //xmlObject.SetAttribute("onAppFocusGained", "SoftKey:Update");
                        //xmlObject.SetAttribute("onAppFocusLost", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Background");
                        //xmlObject.SetAttribute("onAppClosed", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Closed");

                        // Add object properties
                        XmlElement LocationX = xmlDoc.CreateElement("LocationX");
                        LocationX.InnerText = "-1";
                        xmlObject.AppendChild(LocationX);

                        XmlElement LocationY = xmlDoc.CreateElement("LocationY");
                        LocationY.InnerText = "-1";
                        xmlObject.AppendChild(LocationY);

                        XmlElement PNGurl = xmlDoc.CreateElement("URL");
                        PNGurl.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?png=" + strScreen + "&param=" + strDevInfo;
                        xmlObject.AppendChild(PNGurl);

                        XmlElement Title = xmlDoc.CreateElement("Title");
                        Title.InnerText = AppTitle;
                        xmlObject.AppendChild(Title);

                        XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                        Prompt.InnerText = ScreenTitle;
                        xmlObject.AppendChild(Prompt);
                        
                        // Add KeyPad input handler
                        int i = 0;
                        while (i < 10)
                        {
                            XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                            XmlElement Name = xmlDoc.CreateElement("Name");
                            Name.InnerText = "KeyPad " + i;
                            x_MenuItem.AppendChild(Name);

                            XmlElement URL = xmlDoc.CreateElement("URL");
                            URL.InnerText = "Key:KeyPad" + i;
                            x_MenuItem.AppendChild(URL);

                            xmlObject.AppendChild(x_MenuItem);
                            i++;
                        }
                        
                        // Add Exit Softkey
                        if (bolExit)
                        {
                            XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                            XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                            xmlObject.AppendChild(ExitKey);
                        }

                        // Add Custom Softkeys
                        foreach (XmlNode CustomSoftkey in CustomSoftKeys(Softkeys, skeyIndex, bolExit, strScreen))
                            xmlObject.AppendChild(xmlDoc.ImportNode(CustomSoftkey, true));

                        return xmlObject.OuterXml;
                    }

                case "Climate":
                    {
                        // Load elements specific to this screen type
                        string strThermType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ThermType", "0", CFG_FILENAME);
                        string strThermDevice = m_objApp.ifHSApp.GetINISetting(strINIsection, "ThermDevice", "", CFG_FILENAME);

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

                        // See if we are responding to user action request
                        switch (strParameters)
                        {
                            case "temp":
                            {
                                // Create XML root object
                                XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneInput");
                                xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");

                                // Add object properties
                                XmlElement Title = xmlDoc.CreateElement("Title");
                                Title.InnerText = AppTitle;
                                xmlObject.AppendChild(Title);

                                XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                                Prompt.InnerText = ScreenTitle + ": Set Temperature";
                                xmlObject.AppendChild(Prompt);

                                XmlElement URL = xmlDoc.CreateElement("URL");
                                URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|temp&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                xmlObject.AppendChild(URL);

                                XmlElement x_MenuItem_heat = xmlDoc.CreateElement("InputItem");
                                if (ModeSet == "1" || ModeSet == "3")
                                {
                                    XmlElement Name_heat = xmlDoc.CreateElement("DisplayName");
                                    Name_heat.InnerText = "Heat";
                                    x_MenuItem_heat.AppendChild(Name_heat);
                                    XmlElement URL_heat = xmlDoc.CreateElement("QueryStringParam");
                                    URL_heat.InnerText = "heat";
                                    x_MenuItem_heat.AppendChild(URL_heat);
                                    XmlElement Flags_heat = xmlDoc.CreateElement("InputFlags");
                                    Flags_heat.InnerText = "N";
                                    x_MenuItem_heat.AppendChild(Flags_heat);
                                    xmlObject.AppendChild(x_MenuItem_heat);
                                }

                                if (ModeSet == "2" || ModeSet == "3")
                                {
                                    XmlElement x_MenuItem_cool = xmlDoc.CreateElement("InputItem");
                                    XmlElement Name_cool = xmlDoc.CreateElement("DisplayName");
                                    Name_cool.InnerText = "Cool";
                                    x_MenuItem_cool.AppendChild(Name_cool);
                                    XmlElement URL_cool = xmlDoc.CreateElement("QueryStringParam");
                                    URL_cool.InnerText = "cool";
                                    x_MenuItem_cool.AppendChild(URL_cool);
                                    XmlElement Flags_cool = xmlDoc.CreateElement("InputFlags");
                                    Flags_cool.InnerText = "N";
                                    x_MenuItem_cool.AppendChild(Flags_cool);
                                    xmlObject.AppendChild(x_MenuItem_cool);
                                }

                                // Add Select Softkey
                                XmlElement SoftkeyTemp = xmlDoc.CreateElement("SoftKeyItem");
                                XmlElement Name1 = xmlDoc.CreateElement("Name");
                                Name1.InnerText = "Submit";
                                SoftkeyTemp.AppendChild(Name1);
                                XmlElement URL1 = xmlDoc.CreateElement("URL");
                                URL1.InnerText = "SoftKey:Submit";
                                SoftkeyTemp.AppendChild(URL1);
                                XmlElement Position1 = xmlDoc.CreateElement("Position");
                                Position1.InnerText = "1";
                                SoftkeyTemp.AppendChild(Position1);
                                xmlObject.AppendChild(SoftkeyTemp);
                                skeyIndex++;

                                // Add backspace Softkey
                                XmlElement SoftkeyBkspc = xmlDoc.CreateElement("SoftKeyItem");
                                XmlElement Name2 = xmlDoc.CreateElement("Name");
                                Name2.InnerText = "<<";
                                SoftkeyBkspc.AppendChild(Name2);
                                XmlElement URL2 = xmlDoc.CreateElement("URL");
                                URL2.InnerText = "SoftKey:<<";
                                SoftkeyBkspc.AppendChild(URL2);
                                XmlElement Position2 = xmlDoc.CreateElement("Position");
                                Position2.InnerText = "2";
                                SoftkeyBkspc.AppendChild(Position2);
                                xmlObject.AppendChild(SoftkeyBkspc);
                                skeyIndex++;

                                // Set Close destination to screen
                                CloseDest = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                                XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                                xmlObject.AppendChild(ExitKey);

                                return xmlObject.OuterXml;
                            }

                            case "mode":
                            {
                                // Create XML root object
                                XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneMenu");
                                xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");

                                // Add object properties
                                XmlElement Title = xmlDoc.CreateElement("Title");
                                Title.InnerText = AppTitle;
                                xmlObject.AppendChild(Title);

                                XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                                Prompt.InnerText = ScreenTitle + ": Set Mode";
                                xmlObject.AppendChild(Prompt);

                                XmlElement x_MenuItem_off = xmlDoc.CreateElement("MenuItem");
                                XmlElement Name_off = xmlDoc.CreateElement("Name");
                                Name_off.InnerText = "Off";
                                x_MenuItem_off.AppendChild(Name_off);
                                XmlElement URL_off = xmlDoc.CreateElement("URL");
                                URL_off.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|mode&set=0&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                x_MenuItem_off.AppendChild(URL_off);
                                xmlObject.AppendChild(x_MenuItem_off);

                                XmlElement x_MenuItem_heat = xmlDoc.CreateElement("MenuItem");
                                XmlElement Name_heat = xmlDoc.CreateElement("Name");
                                Name_heat.InnerText = "Heat";
                                x_MenuItem_heat.AppendChild(Name_heat);
                                XmlElement URL_heat = xmlDoc.CreateElement("URL");
                                URL_heat.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|mode&set=1&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                x_MenuItem_heat.AppendChild(URL_heat);
                                xmlObject.AppendChild(x_MenuItem_heat);

                                XmlElement x_MenuItem_cool = xmlDoc.CreateElement("MenuItem");
                                XmlElement Name_cool = xmlDoc.CreateElement("Name");
                                Name_cool.InnerText = "Cool";
                                x_MenuItem_cool.AppendChild(Name_cool);
                                XmlElement URL_cool = xmlDoc.CreateElement("URL");
                                URL_cool.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|mode&set=2&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                x_MenuItem_cool.AppendChild(URL_cool);
                                xmlObject.AppendChild(x_MenuItem_cool);

                                XmlElement x_MenuItem_auto = xmlDoc.CreateElement("MenuItem");
                                XmlElement Name_auto = xmlDoc.CreateElement("Name");
                                Name_auto.InnerText = "Auto";
                                x_MenuItem_auto.AppendChild(Name_auto);
                                XmlElement URL_auto = xmlDoc.CreateElement("URL");
                                URL_auto.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|mode&set=3&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                x_MenuItem_auto.AppendChild(URL_auto);
                                xmlObject.AppendChild(x_MenuItem_auto);

                                // Add Select Softkey
                                XmlElement SoftkeyTemp = xmlDoc.CreateElement("SoftKeyItem");
                                XmlElement Name1 = xmlDoc.CreateElement("Name");
                                Name1.InnerText = "Select";
                                SoftkeyTemp.AppendChild(Name1);
                                XmlElement URL1 = xmlDoc.CreateElement("URL");
                                URL1.InnerText = "SoftKey:Select";
                                SoftkeyTemp.AppendChild(URL1);
                                XmlElement Position1 = xmlDoc.CreateElement("Position");
                                Position1.InnerText = "1";
                                SoftkeyTemp.AppendChild(Position1);
                                xmlObject.AppendChild(SoftkeyTemp);
                                skeyIndex++;

                                // Set Close destination to screen
                                CloseDest = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                                XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                                xmlObject.AppendChild(ExitKey);

                                return xmlObject.OuterXml;
                            }

                            default:
                            {
                                // Create XML root object
                                XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneGraphicFileMenu");
                                xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                                //xmlObject.SetAttribute("onAppFocusGained", "SoftKey:Update");
                                //xmlObject.SetAttribute("onAppFocusLost", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Background");
                                //xmlObject.SetAttribute("onAppClosed", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Closed");

                                // Add object properties
                                XmlElement LocationX = xmlDoc.CreateElement("LocationX");
                                LocationX.InnerText = "-1";
                                xmlObject.AppendChild(LocationX);

                                XmlElement LocationY = xmlDoc.CreateElement("LocationY");
                                LocationY.InnerText = "-1";
                                xmlObject.AppendChild(LocationY);

                                XmlElement PNGurl = xmlDoc.CreateElement("URL");
                                PNGurl.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?png=" + strScreen + "&param=" + strDevInfo;
                                xmlObject.AppendChild(PNGurl);

                                XmlElement Title = xmlDoc.CreateElement("Title");
                                Title.InnerText = AppTitle;
                                xmlObject.AppendChild(Title);

                                XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                                Prompt.InnerText = ScreenTitle;
                                xmlObject.AppendChild(Prompt);

                                // Add Temp Softkey (1)
                                XmlElement SoftkeyTemp = xmlDoc.CreateElement("SoftKeyItem");
                                XmlElement Name1 = xmlDoc.CreateElement("Name");
                                Name1.InnerText = "Set Temp";
                                SoftkeyTemp.AppendChild(Name1);
                                XmlElement URL1 = xmlDoc.CreateElement("URL");
                                if (ModeSet != "0" && HoldSet == "0")  // Only allow temp set if mode active
                                    URL1.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&param=temp&prevscr=" + strPrevScreen;
                                else
                                    URL1.InnerText = "";
                                SoftkeyTemp.AppendChild(URL1);
                                XmlElement Position1 = xmlDoc.CreateElement("Position");
                                Position1.InnerText = skeyIndex.ToString();
                                SoftkeyTemp.AppendChild(Position1);
                                xmlObject.AppendChild(SoftkeyTemp);
                                skeyIndex++;

                                // Add Fan Softkey (2)
                                XmlElement SoftkeyFan = xmlDoc.CreateElement("SoftKeyItem");
                                XmlElement Name2 = xmlDoc.CreateElement("Name");
                                XmlElement URL2 = xmlDoc.CreateElement("URL");
                                if (FanSet == "0")
                                {
                                    Name2.InnerText = "Fan On";
                                    URL2.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|fan&set=1&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                }
                                else
                                {
                                    Name2.InnerText = "Fan Off";
                                    URL2.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|fan&set=0&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                }
                                if (HoldSet == "1")
                                    URL2.InnerText = "";
                                SoftkeyFan.AppendChild(Name2);
                                SoftkeyFan.AppendChild(URL2);
                                XmlElement Position2 = xmlDoc.CreateElement("Position");
                                Position2.InnerText = skeyIndex.ToString();
                                SoftkeyFan.AppendChild(Position2);
                                xmlObject.AppendChild(SoftkeyFan);
                                skeyIndex++;

                                // Skip softkey 3 if Exit enabled
                                if (bolExit)
                                    skeyIndex++;

                                // Add Mode Softkey (3)
                                XmlElement SoftkeyMode = xmlDoc.CreateElement("SoftKeyItem");
                                XmlElement Name3 = xmlDoc.CreateElement("Name");
                                Name3.InnerText = "Mode";
                                SoftkeyMode.AppendChild(Name3);
                                XmlElement URL3 = xmlDoc.CreateElement("URL");
                                URL3.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&param=mode&prevscr=" + strPrevScreen;
                                if (HoldSet == "1")
                                    URL3.InnerText = "";
                                SoftkeyMode.AppendChild(URL3);
                                XmlElement Position3 = xmlDoc.CreateElement("Position");
                                Position3.InnerText = skeyIndex.ToString();
                                SoftkeyMode.AppendChild(Position3);
                                xmlObject.AppendChild(SoftkeyMode);
                                skeyIndex++;

                                // Add Hold Softkey (4)
                                XmlElement SoftKeyHold = xmlDoc.CreateElement("SoftKeyItem");
                                XmlElement Name4 = xmlDoc.CreateElement("Name");
                                XmlElement URL4 = xmlDoc.CreateElement("URL");
                                if (HoldSet == "0")
                                {
                                    Name4.InnerText = "Hold On";
                                    URL4.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|hold&set=1&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                }
                                else
                                {
                                    Name4.InnerText = "Hold Off";
                                    URL4.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=climate|" + strThermType + "|" + strThermDevice + "|hold&set=0&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                }
                                SoftKeyHold.AppendChild(Name4);
                                SoftKeyHold.AppendChild(URL4);
                                XmlElement Position4 = xmlDoc.CreateElement("Position");
                                Position4.InnerText = skeyIndex.ToString();
                                SoftKeyHold.AppendChild(Position4);
                                xmlObject.AppendChild(SoftKeyHold);
                                skeyIndex++;

                                // Add Exit Softkey
                                if (bolExit)
                                {
                                    XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                                    XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                                    xmlObject.AppendChild(ExitKey);
                                }

                                // Add Custom Softkeys
                                foreach (XmlNode CustomSoftkey in CustomSoftKeys(Softkeys, skeyIndex, bolExit, strScreen))
                                    xmlObject.AppendChild(xmlDoc.ImportNode(CustomSoftkey, true));

                                return xmlObject.OuterXml;
                            }
                        }
                    }

                case "Devices":
                    {
                        // Get devices from HS and convert to proper class
                        object deviceObject = m_objApp.ifHSApp.GetDeviceEnumerator();
                        clsDeviceEnumeration deviceEnum = (clsDeviceEnumeration)deviceObject;

                        // Load elements specific to this screen type
                        string Location1 = m_objApp.ifHSApp.GetINISetting(strINIsection, "Location1", "", CFG_FILENAME);
                        string Location2 = m_objApp.ifHSApp.GetINISetting(strINIsection, "Location2", "", CFG_FILENAME);
                        string GroupBy = m_objApp.ifHSApp.GetINISetting(strINIsection, "GroupBy", "", CFG_FILENAME);
                        string[] arrParameters = strParameters.Split('|');

                        // Create XML root object
                        XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneMenu");
                        xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                        //xmlObject.SetAttribute("onAppFocusGained", "http://" + ipaddr + "/ipphonexml.aspx");
                        //xmlObject.SetAttribute("onAppFocusLost", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Background");
                        //xmlObject.SetAttribute("onAppClosed", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Closed");

                        // If we have a device specified in parameters, display device screen
                        if (arrParameters.Length > 2)
                        {
                            // Get CAPI Controls VB Collection (this requires a Microsoft.VisualBasic.dll reference!)
                            int devref = Convert.ToInt32(arrParameters[2]);
                            Microsoft.VisualBasic.Collection col = m_objApp.ifHSApp.CAPIGetControl(devref);
                            DeviceClass deviceItem = m_objApp.ifHSApp.GetDeviceByRef(devref);

                            // Add object properties
                            XmlElement Title = xmlDoc.CreateElement("Title");
                            Title.InnerText = AppTitle;
                            xmlObject.AppendChild(Title);

                            XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                            Prompt.InnerText = deviceItem.location + " " + deviceItem.Name + " controls";
                            xmlObject.AppendChild(Prompt);

                            // Print each CAPI control as menu item
                            foreach (CAPIControl cc in col)
                            {
                                string t = cc.ControlType.ToString();
                                string l = cc.Label;
                                string v, d;
                                if (cc.ControlValue == null)
                                    v = "*";
                                else
                                    v = cc.ControlValue.ToString();
                                if (cc.ControlData == null)
                                    d = "0";
                                else
                                    d = cc.ControlData.ToString();

                                if (t == "Status") // Only display item if control type is "Status"
                                {
                                    XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                                    XmlElement Name = xmlDoc.CreateElement("Name");
                                    Name.InnerText = l;
                                    x_MenuItem.AppendChild(Name);

                                    XmlElement URL = xmlDoc.CreateElement("URL");
                                    URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=device|" + devref.ToString() + "|" + v + "|" + d + "|" + t + "&screen=" + strScreen + "&prevscr=" + strPrevScreen;
                                    x_MenuItem.AppendChild(URL);

                                    xmlObject.AppendChild(x_MenuItem);
                                }
                            }

                            // Add Select Softkey
                            XmlElement SoftkeyTemp = xmlDoc.CreateElement("SoftKeyItem");
                            XmlElement Name1 = xmlDoc.CreateElement("Name");
                            Name1.InnerText = "Select";
                            SoftkeyTemp.AppendChild(Name1);
                            XmlElement URL1 = xmlDoc.CreateElement("URL");
                            URL1.InnerText = "SoftKey:Select";
                            SoftkeyTemp.AppendChild(URL1);
                            XmlElement Position1 = xmlDoc.CreateElement("Position");
                            Position1.InnerText = "1";
                            SoftkeyTemp.AppendChild(Position1);
                            xmlObject.AppendChild(SoftkeyTemp);
                            skeyIndex++;

                            // Set Close destination to deepest layer of device selection
                            CloseDest = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&prevscr=" + strPrevScreen + "&param=" + arrParameters[0] + "|" + arrParameters[1];
                            XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                            XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                            xmlObject.AppendChild(ExitKey);
                        }

                        // Otherwise, Make a list of devices or groups to display
                        else
                        {
                            List<DeviceClass> deviceList = new List<DeviceClass>();
                            List<String> groupList = new List<String>();
                            while (!deviceEnum.Finished)
                            {
                                // Get Next DeviceClass item
                                DeviceClass deviceItem = deviceEnum.GetNext();

                                // Process filters to determine if item should be included in list
                                bool includeItem = false;

                                if (Location1 != "" && deviceItem.location != Location1)
                                {
                                    if (Location1.StartsWith("*"))
                                    {
                                        string sLocation1 = Location1.TrimStart('*');
                                        if (deviceItem.location.EndsWith(sLocation1))
                                            includeItem = true;
                                    }
                                    if (Location1.EndsWith("*"))
                                    {
                                        string sLocation1 = Location1.TrimEnd('*');
                                        if (deviceItem.location.StartsWith(sLocation1))
                                            includeItem = true;
                                    }
                                }
                                else if (Location2 != "" && deviceItem.location2 != Location2)
                                {
                                    if (Location2.StartsWith("*"))
                                    {
                                        string sLocation2 = Location2.TrimStart('*');
                                        if (deviceItem.location2.EndsWith(sLocation2))
                                            includeItem = true;
                                    }
                                    if (Location2.EndsWith("*"))
                                    {
                                        string sLocation2 = Location2.TrimEnd('*');
                                        if (deviceItem.location2.StartsWith(sLocation2))
                                            includeItem = true;
                                    }
                                }
                                else
                                {
                                    includeItem = true;
                                }

                                // Add item if passed filters, Switch based on screen parameters
                                if (includeItem)
                                {
                                    switch (GroupBy)
                                    {
                                        case "Loc1":
                                            if (arrParameters[0] == "")
                                            {
                                                if (!groupList.Contains(deviceItem.location))
                                                    groupList.Add(deviceItem.location);
                                            }
                                            else if (deviceItem.location.Contains(arrParameters[0]))
                                                deviceList.Add(deviceItem);
                                            break;

                                        case "Loc2":
                                            if (arrParameters[0] == "")
                                            {
                                                if (!groupList.Contains(deviceItem.location2))
                                                    groupList.Add(deviceItem.location2);
                                            }
                                            else if (deviceItem.location2.Contains(arrParameters[0]))
                                                deviceList.Add(deviceItem);
                                            break;

                                        case "Loc12":
                                            if (arrParameters.Length == 2)
                                            {
                                                if (arrParameters[1] == "")
                                                {
                                                    if (!groupList.Contains(deviceItem.location2))
                                                        groupList.Add(deviceItem.location2);
                                                }
                                                else if (deviceItem.location.Contains(arrParameters[0]) && deviceItem.location2.Contains(arrParameters[1]))
                                                    deviceList.Add(deviceItem);
                                            }
                                            else if (arrParameters[0] == "")
                                            {
                                                if (!groupList.Contains(deviceItem.location))
                                                    groupList.Add(deviceItem.location);
                                            }
                                            else
                                            {
                                                if (!groupList.Contains(deviceItem.location2))
                                                    groupList.Add(deviceItem.location2);
                                            }
                                            break;

                                        case "Loc21":
                                            if (arrParameters.Length == 2)
                                            {
                                                if (arrParameters[1] == "")
                                                {
                                                    if (!groupList.Contains(deviceItem.location))
                                                        groupList.Add(deviceItem.location);
                                                }
                                                else if (deviceItem.location2.Contains(arrParameters[0]) && deviceItem.location.Contains(arrParameters[1]))
                                                    deviceList.Add(deviceItem);
                                            }
                                            else if (arrParameters[0] == "")
                                            {
                                                if (!groupList.Contains(deviceItem.location2))
                                                    groupList.Add(deviceItem.location2);
                                            }
                                            else
                                            {
                                                if (!groupList.Contains(deviceItem.location))
                                                    groupList.Add(deviceItem.location);
                                            }
                                            break;

                                        default:
                                            deviceList.Add(deviceItem);
                                            break;
                                    }
                                }
                            }

                            // Add object properties
                            XmlElement Title = xmlDoc.CreateElement("Title");
                            Title.InnerText = AppTitle;
                            xmlObject.AppendChild(Title);
                            
                            XmlElement x_Prompt = xmlDoc.CreateElement("Prompt");
                            if (groupList.Count > 0)
                            {
                                x_Prompt.InnerText = ScreenTitle + ((arrParameters.Length > 0) ? ": " + arrParameters[0] : "") + ((arrParameters.Length > 1) ? ", " + arrParameters[1] : "");
                                xmlObject.AppendChild(x_Prompt);
                                foreach (string s in groupList)
                                {
                                    XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                                    XmlElement Name = xmlDoc.CreateElement("Name");
                                    Name.InnerText = s;
                                    x_MenuItem.AppendChild(Name);

                                    XmlElement URL = xmlDoc.CreateElement("URL");
                                    if (arrParameters[0] == "")
                                        URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&prevscr=" + strPrevScreen + "&param=" + s;
                                    else
                                        URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&prevscr=" + strPrevScreen + "&param=" + arrParameters[0] + "|" + s;
                                    x_MenuItem.AppendChild(URL);

                                    xmlObject.AppendChild(x_MenuItem);
                                }
                            }
                            else
                            {
                                x_Prompt.InnerText = ScreenTitle + ((arrParameters.Length > 0) ? ": " + arrParameters[0] : "") + ((arrParameters.Length > 1) ? ", " + arrParameters[1] : "");
                                //"<SoftKeyItem>\n" +
                                //"	<Name>Adjust</Name>\n" +
                                //"	<URL>QueryStringParam:message=1</URL>\n" +
                                //"	<Position>2</Position>\n" +
                                //"</SoftKeyItem>\n";
                                xmlObject.AppendChild(x_Prompt);
                                foreach (DeviceClass dev in deviceList)
                                {
                                    CAPIStatus objStatus = m_objApp.ifHSApp.CAPIGetStatus(dev.@ref);
                                    // Process devStatus: HtmlDecode, Strip length)
                                    string devStatus = HttpUtility.HtmlDecode(objStatus.Status);
                                    if (devStatus.Length > 30)
                                        devStatus = devStatus.Remove(30);

                                    XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                                    XmlElement Name = xmlDoc.CreateElement("Name");
                                    Name.InnerText = dev.Name + " (" + devStatus + ")";   // Trim string to 30 characters to avoid Parse Error
                                    x_MenuItem.AppendChild(Name);

                                    XmlElement URL = xmlDoc.CreateElement("URL");
                                    URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&prevscr=" + strPrevScreen + "&param=" + arrParameters[0] + "|" + ((arrParameters.Length > 1) ? arrParameters[1] : "") + "|" + dev.@ref;
                                    x_MenuItem.AppendChild(URL);

                                    xmlObject.AppendChild(x_MenuItem);
                                }
                            }

                            // Add Select Softkey
                            XmlElement SoftkeyTemp = xmlDoc.CreateElement("SoftKeyItem");
                            XmlElement Name1 = xmlDoc.CreateElement("Name");
                            Name1.InnerText = "Select";
                            SoftkeyTemp.AppendChild(Name1);
                            XmlElement URL1 = xmlDoc.CreateElement("URL");
                            URL1.InnerText = "SoftKey:Select";
                            SoftkeyTemp.AppendChild(URL1);
                            XmlElement Position1 = xmlDoc.CreateElement("Position");
                            Position1.InnerText = "1";
                            SoftkeyTemp.AppendChild(Position1);
                            xmlObject.AppendChild(SoftkeyTemp);
                            skeyIndex++;
                            
                            // Set Close destination based on how many parameters
                            if (arrParameters.Length > 1 && arrParameters[1] != "")
                                CloseDest = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&prevscr=" + strPrevScreen + "&param=" + arrParameters[0];
                            else if (arrParameters.Length > 0 && arrParameters[0] != "")
                                CloseDest = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&prevscr=" + strPrevScreen;

                            // Add Exit Softkey
                            if (bolExit)
                            {
                                XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                                XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                                xmlObject.AppendChild(ExitKey);
                            }

                            // Add Custom Softkeys
                            foreach (XmlNode CustomSoftkey in CustomSoftKeys(Softkeys, skeyIndex, bolExit, strScreen))
                                xmlObject.AppendChild(xmlDoc.ImportNode(CustomSoftkey, true));
                        }

                        return xmlObject.OuterXml;
                    }

                case "Events":
                    {
                        // Get Event Object from HS and convert to proper class
                        object eventObject = m_objApp.ifHSApp.GetEventEnumerator();
                        clsEventEnumeration eventEnum = (clsEventEnumeration)eventObject;

                        // Define and load elements andspecific to this screen type
                        string EventGroup = m_objApp.ifHSApp.GetINISetting(strINIsection, "EventGroup", "", CFG_FILENAME);

                        // Create XML root object
                        XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneMenu");
                        xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                        //xmlObject.SetAttribute("onAppFocusGained", "http://" + ipaddr + "/ipphonexml.aspx");
                        //xmlObject.SetAttribute("onAppFocusLost", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Background");
                        //xmlObject.SetAttribute("onAppClosed", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Closed");

                        // Add object properties
                        XmlElement Title = xmlDoc.CreateElement("Title");
                        Title.InnerText = AppTitle;
                        xmlObject.AppendChild(Title);

                        XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                        Prompt.InnerText = ScreenTitle;
                        xmlObject.AppendChild(Prompt);

                        while (!eventEnum.Finished)
                        {

                            // Get Next EventClass item
                            EventClass eventItem = eventEnum.GetNext();
                            // Add Event Name to Array if matches configured EventGroup
                            if (EventGroup == "" || eventItem.group == EventGroup)
                            {
                                XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                                XmlElement Name = xmlDoc.CreateElement("Name");
                                Name.InnerText = eventItem.Name;
                                x_MenuItem.AppendChild(Name);

                                XmlElement URL = xmlDoc.CreateElement("URL");
                                URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=event|" + eventItem.evref + "&screen=" + strScreen;
                                x_MenuItem.AppendChild(URL);

                                xmlObject.AppendChild(x_MenuItem);
                            }
                        }

                        // Add Select Softkey
                        XmlElement SoftkeyTemp = xmlDoc.CreateElement("SoftKeyItem");
                        XmlElement Name1 = xmlDoc.CreateElement("Name");
                        Name1.InnerText = "Select";
                        SoftkeyTemp.AppendChild(Name1);
                        XmlElement URL1 = xmlDoc.CreateElement("URL");
                        URL1.InnerText = "SoftKey:Select";
                        SoftkeyTemp.AppendChild(URL1);
                        XmlElement Position1 = xmlDoc.CreateElement("Position");
                        Position1.InnerText = "1";
                        SoftkeyTemp.AppendChild(Position1);
                        xmlObject.AppendChild(SoftkeyTemp);
                        skeyIndex++;

                        // Add Exit Softkey
                        if (bolExit)
                        {
                            XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                            XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                            xmlObject.AppendChild(ExitKey);
                        }

                        // Add Custom Softkeys
                        foreach (XmlNode CustomSoftkey in CustomSoftKeys(Softkeys, skeyIndex, bolExit, strScreen))
                            xmlObject.AppendChild(xmlDoc.ImportNode(CustomSoftkey, true));

                        return xmlObject.OuterXml;
                    }

                        /*case "Climate":
                            string therm_id = "1";
                            xml = "<CiscoIPPhoneGraphicFileMenu appId=\"BCSTech/ipphonexml-thermostat\" onAppFocusGained=\"http://" + ipaddr + "/ipphonexml.aspx\">\n" +
                            "<LocationX>-1</LocationX>\n" +
                            "<LocationY>-1</LocationY>\n" +
                            "<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=png&screen=thermostat|" + therm_id + "</URL>\n" +
                            "<Prompt>" + ScreenTitle + "</Prompt>\n" +
                            "<MenuItem>\n" +
                            "	<Name>KeyPad 1</Name>\n" +
                            "	<URL>Key:KeyPad1</URL>\n" +
                            "</MenuItem>\n" +
                            "<MenuItem>\n" +
                            "	<Name>KeyPad 2</Name>\n" +
                            "	<URL>Key:KeyPad2</URL>\n" +
                            "</MenuItem>\n" +
                            "<MenuItem>\n" +
                            "	<Name>KeyPad 3</Name>\n" +
                            "	<URL>Key:KeyPad3</URL>\n" +
                            "</MenuItem>\n" +
                            "<MenuItem>\n" +
                            "	<Name>KeyPad 4</Name>\n" +
                            "	<URL>Key:KeyPad4</URL>\n" +
                            "</MenuItem>\n" +
                            "<MenuItem>\n" +
                            "	<Name>KeyPad 5</Name>\n" +
                            "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=execute&screen=phone&param=keypad&value=5</URL>\n" +
                            "</MenuItem>\n" +
                                "<MenuItem>\n" +
                            "	<Name>KeyPad 6</Name>\n" +
                            "	<URL>Key:KeyPad6</URL>\n" +
                            "</MenuItem>\n" +
                            "<MenuItem>\n" +
                            "	<Name>KeyPad 7</Name>\n" +
                            "	<URL>Key:KeyPad7</URL>\n" +
                            "</MenuItem>\n" +
                            "<MenuItem>\n" +
                            "	<Name>KeyPad 8</Name>\n" +
                            "	<URL>App:Minimize:0</URL>\n" +
                            "</MenuItem>\n" +
                            "<MenuItem>\n" +
                            "	<Name>KeyPad 9</Name>\n" +
                            "	<URL>Key:KeyPad9</URL>\n" +
                            "</MenuItem>\n" +
                            "<SoftKeyItem>\n" +
                            "	<Name>Functon</Name>\n" +
                            "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&screen=functions</URL>\n" +
                            "	<Position>1</Position>\n" +
                            "</SoftKeyItem>\n" +
                            "<SoftKeyItem>\n" +
                            "	<Name>Climate</Name>\n" +
                            "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&screen=thermostat|0</URL>\n" +
                            "	<Position>2</Position>\n" +
                            "</SoftKeyItem>\n" +
                            "<SoftKeyItem>\n" +
                            "	<Name>Phone</Name>\n" +
                            "	<URL>Init:Services</URL>\n" +
                            "	<Position>3</Position>\n" +
                            "</SoftKeyItem>\n";
                            xml += CustomSoftKeys(Softkeys, 4);
                            xml += "</CiscoIPPhoneGraphicFileMenu>";
                            break;
                         */

                case "CustomAlert":
                    {
                        /* CustomAlert() receives a parameter alert_text to be used to display a standard text
                         * message on the IP Phone screen with only a close button.  In the future, implement
                         * parameters to set the timeout before automatic closure, and possibly priority*/
                        string[] arrParameters = new string[10];

                        if (strParameters.Contains("|"))
                            arrParameters = strParameters.Split('|');
                        else
                            arrParameters[0] = strParameters;

                        // Create XML root object
                        XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneGraphicFileMenu");
                        xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                        //xmlObject.SetAttribute("onAppFocusGained", "SoftKey:Update");
                        //xmlObject.SetAttribute("onAppFocusLost", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Background");
                        //xmlObject.SetAttribute("onAppClosed", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Closed");

                        // Add object properties
                        XmlElement LocationX = xmlDoc.CreateElement("LocationX");
                        LocationX.InnerText = "-1";
                        xmlObject.AppendChild(LocationX);

                        XmlElement LocationY = xmlDoc.CreateElement("LocationY");
                        LocationY.InnerText = "-1";
                        xmlObject.AppendChild(LocationY);

                        XmlElement PNGurl = xmlDoc.CreateElement("URL");
                        PNGurl.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?png=^customalert&param=" + strDevInfo + "|" + strParameters;
                        xmlObject.AppendChild(PNGurl);

                        // Add object properties
                        XmlElement Title = xmlDoc.CreateElement("Title");
                        Title.InnerText = AppTitle;
                        xmlObject.AppendChild(Title);

                        XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                        if (arrParameters[1] != null && arrParameters[1] != "")
                            Prompt.InnerText = arrParameters[1];
                        else
                            Prompt.InnerText = "Alert";
                        xmlObject.AppendChild(Prompt);

                        // Add Exit Softkey
                        XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                        XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                        xmlObject.AppendChild(ExitKey);

                        return xmlObject.OuterXml;

                        /*try
                        {
                            // Create XML root object
                            XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneGraphicFileMenu");
                            xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                            //xmlObject.SetAttribute("onAppFocusGained", "SoftKey:Update");
                            //xmlObject.SetAttribute("onAppFocusLost", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Background");
                            //xmlObject.SetAttribute("onAppClosed", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Closed");

                            // Add object properties
                            XmlElement LocationX = xmlDoc.CreateElement("LocationX");
                            LocationX.InnerText = "-1";
                            xmlObject.AppendChild(LocationX);

                            XmlElement LocationY = xmlDoc.CreateElement("LocationY");
                            LocationY.InnerText = "-1";
                            xmlObject.AppendChild(LocationY);

                            XmlElement PNGurl = xmlDoc.CreateElement("URL");
                            PNGurl.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?png=" + strScreen + "&param=" + strDevInfo;
                            xmlObject.AppendChild(PNGurl);

                            XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                            Prompt.InnerText = ScreenTitle;
                            xmlObject.AppendChild(Prompt);
                            // TODO: INSERT SOME SMART CODE!
                            
                            // Add Exit Softkey
                            XmlNode ExitSoftkeyNode = xmlDoc.ImportNode(ExitSoftKey(CloseDest), true);
                            XmlNode ExitKey = ExitSoftkeyNode.FirstChild;
                            xmlObject.AppendChild(ExitKey);

                            return;
                        } */
                    }

                case "Intercom":
                    {
                        /* Intercom allows the requesting device to stream audio to one or multiple phones in
                         * Homeseer. A menu displays all groups and individual devices, and when selected an
                         * intercom screen allows push to talk and receiving phones can push to respond*/

                        // Create XML root object
                        XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneExecute");
                        xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                        //xmlObject.SetAttribute("onAppFocusGained", "http://" + ipaddr + "/ipphonexml.aspx");
                        //xmlObject.SetAttribute("onAppFocusLost", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Background");
                        //xmlObject.SetAttribute("onAppClosed", "Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&param=AppEvent&value=Closed");

                        // Exit current screen, if enabled
                        if (strParameters == "close")
                        {
                            // Close current Screen
                            XmlElement ExecuteClose = xmlDoc.CreateElement("ExecuteItem");
                            ExecuteClose.SetAttribute("URL", "SoftKey:Exit");
                            xmlObject.AppendChild(ExecuteClose);
                        }

                        // Refresh Screen
                        XmlElement ExecuteRefresh = xmlDoc.CreateElement("ExecuteItem");
                        ExecuteRefresh.SetAttribute("URL", "Play:chime.raw");
                        xmlObject.AppendChild(ExecuteRefresh);

                        return xmlObject.OuterXml;
                    }

                default:
                    {
                        // Return raw XML string
                        return "<CiscoIPPhoneText appId=\"BCSTech/ipphonexml\">\n" +
                            "<Title>" + AppTitle + "</Title>\n" +
                            "<Prompt>" + ScreenTitle + "</Prompt>\n" +
                            "<Text>Unable to locate screen! Please check configuration</Text>\n" +
                            "</CiscoIPPhoneText>";
                    }
            }

            // Add Custom SoftKeys
            /*
            int p = 1;
            string[] arrSoftkeys = Softkeys.Split('|');
            try
            {
                foreach (string softkey in arrSoftkeys)
                {
                    string[] arrlistitem = softkey.Split('_');

                    // If URL starts with '?' prepend path to self
                    if (arrlistitem[1].StartsWith("?"))
                        arrlistitem[1] = "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx" + arrlistitem[1];

                    // Construct softkey xml
                    XmlElement x_SoftKeyItem = xmlDoc.CreateElement("SoftKeyItem");

                    XmlElement Name = xmlDoc.CreateElement("Name");
                    Name.InnerText = arrlistitem[0];
                    x_SoftKeyItem.AppendChild(Name);

                    XmlElement URL = xmlDoc.CreateElement("URL");
                    URL.InnerText = arrlistitem[1];
                    x_SoftKeyItem.AppendChild(URL);

                    XmlElement Position = xmlDoc.CreateElement("Position");
                    Position.InnerText = p.ToString();
                    x_SoftKeyItem.AppendChild(Position);

                    xmlObject.AppendChild(x_SoftKeyItem);
                    p++;
                }
            }
            catch { }
            */

        }

        #endregion

        
        #region "  Private Methods  "

        private XmlElement ExitSoftKey(string CloseDest)
        {
            XmlDocument SoftKey = new XmlDocument();
            XmlElement sk_root = SoftKey.CreateElement("root");
            XmlElement SoftkeyExit = SoftKey.CreateElement("SoftKeyItem");
            XmlElement ExitName = SoftKey.CreateElement("Name");
            ExitName.InnerText = "Exit";
            SoftkeyExit.AppendChild(ExitName);
            XmlElement ExitURL = SoftKey.CreateElement("URL");
            ExitURL.InnerText = CloseDest;
            SoftkeyExit.AppendChild(ExitURL);
            XmlElement Position3 = SoftKey.CreateElement("Position");
            Position3.InnerText = "3";
            SoftkeyExit.AppendChild(Position3);
            sk_root.AppendChild(SoftkeyExit);
            return sk_root;
        }

        private XmlElement CustomSoftKeys(string strSoftKeys, int position, bool skip3, string strScreen)
        {
            XmlDocument SoftKeys = new XmlDocument();
            XmlElement sk_root = SoftKeys.CreateElement("root");
            string[] arrSoftkeys = strSoftKeys.Split('|');
            try
            {
                foreach (string softkey in arrSoftkeys)
                {
                    if (position == 3 && skip3)
                        position++;
                    string[] arrlistitem = softkey.Split('_');
                    
                    // If URL starts with '?' prepend path to self
                    if (arrlistitem[1].StartsWith("?"))
                        arrlistitem[1] = "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx" + arrlistitem[1] + "&prevscr=" + strScreen;

                    // Construct softkey xml
                    XmlElement x_SoftKeyItem = SoftKeys.CreateElement("SoftKeyItem");

                    XmlElement Name = SoftKeys.CreateElement("Name");
                    Name.InnerText = arrlistitem[0];
                    x_SoftKeyItem.AppendChild(Name);

                    XmlElement URL = SoftKeys.CreateElement("URL");
                    URL.InnerText = arrlistitem[1];
                    x_SoftKeyItem.AppendChild(URL);

                    XmlElement Position = SoftKeys.CreateElement("Position");
                    Position.InnerText = position.ToString();
                    x_SoftKeyItem.AppendChild(Position);

                    sk_root.AppendChild(x_SoftKeyItem);
                    position++;
                }
            }
            catch { }
            return sk_root;
        }
        
        #endregion

    }
}
