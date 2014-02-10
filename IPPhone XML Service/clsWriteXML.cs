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

        public string WriteScreen(String strScreen, String strParameters)
        {
            // Look up screen parameters from INI
            string strINIsection = "screen-" + strScreen;
            string ScreenType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenType", "", CFG_FILENAME);
            string ScreenTitle = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenTitle", "", CFG_FILENAME);
            if (ScreenTitle == "")
                ScreenTitle = strScreen;    
            string MessageText = m_objApp.ifHSApp.GetINISetting(strINIsection, "MessageText", "", CFG_FILENAME);
            if (MessageText == "")
                MessageText = "HomeSeer Automation System";
            string Softkeys = m_objApp.ifHSApp.GetINISetting(strINIsection, "Softkeys", "", CFG_FILENAME);
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();
            XmlDocument xmlDoc = new XmlDocument();

            // If screen name is an internal screen, then populate appropriate ScreenType since it doesn't exist in ini
            if (strScreen == "index")
                ScreenType = "Index";
            if (strScreen == "^customalert")
                ScreenType = "CustomAlert";

            // Compile XML based on screen type
            switch (ScreenType)
            {
                case "Clock":
                    {
                        // Create XML root object
                        XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneGraphicFileMenu");
                        xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                        //xmlObject.SetAttribute("onAppFocusGained", "http://" + ipaddr + "/ipphonexml.aspx");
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
                        PNGurl.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?png=" + strScreen;
                        xmlObject.AppendChild(PNGurl);

                        XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                        Prompt.InnerText = MessageText;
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

                        // Add Custom SoftKeys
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

                        return xmlObject.OuterXml;
                    }

                case "Climate":
                    {
                        // Create XML root object
                        XmlElement xmlObject = xmlDoc.CreateElement("CiscoIPPhoneGraphicFileMenu");
                        xmlObject.SetAttribute("appId", "BCSTech/ipphonexml");
                        //xmlObject.SetAttribute("onAppFocusGained", "http://" + ipaddr + "/ipphonexml.aspx");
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
                        PNGurl.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?png=" + strScreen;
                        xmlObject.AppendChild(PNGurl);

                        XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                        Prompt.InnerText = MessageText;
                        xmlObject.AppendChild(Prompt);

                        // Add Custom SoftKeys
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

                        return xmlObject.OuterXml;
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
                            Title.InnerText = "Control Device " + deviceItem.Name;
                            xmlObject.AppendChild(Title);

                            XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                            Prompt.InnerText = "Choose control for device...";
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
                                    URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=device|" + devref.ToString() + "|" + v + "|" + d + "|" + t + "&screen=" + strScreen;
                                    x_MenuItem.AppendChild(URL);

                                    xmlObject.AppendChild(x_MenuItem);
                                }
                            }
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
                            Title.InnerText = ScreenTitle;
                            xmlObject.AppendChild(Title);
                            
                            XmlElement x_Prompt = xmlDoc.CreateElement("Prompt");
                            if (groupList.Count > 0)
                            {
                                x_Prompt.InnerText = "Select Group...";
                                xmlObject.AppendChild(x_Prompt);
                                foreach (string s in groupList)
                                {
                                    XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                                    XmlElement Name = xmlDoc.CreateElement("Name");
                                    Name.InnerText = s;
                                    x_MenuItem.AppendChild(Name);

                                    XmlElement URL = xmlDoc.CreateElement("URL");
                                    if (arrParameters[0] == "")
                                        URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&param=" + s;
                                    else
                                        URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&param=" + arrParameters[0] + "|" + s;
                                    x_MenuItem.AppendChild(URL);

                                    xmlObject.AppendChild(x_MenuItem);
                                }
                            }
                            else
                            {
                                x_Prompt.InnerText = "Select Device to Control...";
                                //"<SoftKeyItem>\n" +
                                //"	<Name>Adjust</Name>\n" +
                                //"	<URL>QueryStringParam:message=1</URL>\n" +
                                //"	<Position>2</Position>\n" +
                                //"</SoftKeyItem>\n";
                                xmlObject.AppendChild(x_Prompt);
                                foreach (DeviceClass dev in deviceList)
                                {
                                    CAPIStatus devStatus = m_objApp.ifHSApp.CAPIGetStatus(dev.@ref);
                                    XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                                    XmlElement Name = xmlDoc.CreateElement("Name");
                                    Name.InnerText = dev.Name + " (" + HttpUtility.HtmlDecode(devStatus.Status) + ")";
                                    x_MenuItem.AppendChild(Name);

                                    XmlElement URL = xmlDoc.CreateElement("URL");
                                    URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + strScreen + "&param=||" + dev.@ref;
                                    x_MenuItem.AppendChild(URL);

                                    xmlObject.AppendChild(x_MenuItem);
                                }
                            }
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
                        Title.InnerText = ScreenTitle;
                        xmlObject.AppendChild(Title);

                        XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                        Prompt.InnerText = MessageText;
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
                                URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?action=event|" + eventItem.evref + "&screen=" + strScreen + "&param=" + strParameters;
                                x_MenuItem.AppendChild(URL);

                                xmlObject.AppendChild(x_MenuItem);
                            }
                        }

                        return xmlObject.OuterXml;
                    }

                        /*case "Climate":
                            string therm_id = "1";
                            xml = "<CiscoIPPhoneGraphicFileMenu appId=\"BCSTech/ipphonexml-thermostat\" onAppFocusGained=\"http://" + ipaddr + "/ipphonexml.aspx\">\n" +
                            "<LocationX>-1</LocationX>\n" +
                            "<LocationY>-1</LocationY>\n" +
                            "<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=png&screen=thermostat|" + therm_id + "</URL>\n" +
                            "<Prompt>" + MessageText + "</Prompt>\n" +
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

                case "Index":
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
                        Title.InnerText = "HomeSeer Automation System";
                        xmlObject.AppendChild(Title);

                        XmlElement Prompt = xmlDoc.CreateElement("Prompt");
                        Prompt.InnerText = "Select Screen...";
                        xmlObject.AppendChild(Prompt);

                        // Add a menu item for each screen
                        foreach (string screen in arrScreens)
                        {
                            string[] arrScreenItem = screen.Split('=');
                            XmlElement x_MenuItem = xmlDoc.CreateElement("MenuItem");

                            XmlElement Name = xmlDoc.CreateElement("Name");
                            Name.InnerText = arrScreenItem[1];
                            x_MenuItem.AppendChild(Name);

                            XmlElement URL = xmlDoc.CreateElement("URL");
                            URL.InnerText = "http://" + ipaddr + "/ipphonexml.aspx?screen=" + arrScreenItem[0];
                            x_MenuItem.AppendChild(URL);

                            xmlObject.AppendChild(x_MenuItem);
                        }

                        return xmlObject.OuterXml;
                    }

                case "CustomAlert":
                    {
                        /* CustomAlert() receives a parameter alert_text to be used to display a standard text
                         * message on the IP Phone screen with only a close button.  In the future, implement
                         * parameters to set the timeout before automatic closure, and possibly priority*/
                        return "<CiscoIPPhoneText appId=\"BCSTech/ipphonexml\">\n" +
                            "<Title>HomeSeer Alert!</Title>\n" +
                            "<Prompt>HomeSeer Event Triggered Alert</Prompt>\n" +
                            "<Text>" + strParameters + "</Text>\n" +
                            "</CiscoIPPhoneText>";
                    }

                default:
                    {
                        // Return raw XML string
                        return "<CiscoIPPhoneText appId=\"BCSTech/ipphonexml\">\n" +
                            "<Title>ERROR!</Title>\n" +
                            "<Prompt>Press Exit to continue...</Prompt>\n" +
                            "<Text>Unable to locate screen! Please check configuration</Text>\n" +
                            "</CiscoIPPhoneText>";
                    }
            }
        }

        // TODO: Can't figure out what this was going to do, so let's remove it in a few months (1-20-14)
        /*public string PushExecute(string param, string displayPage)
        {
            string xml = "";
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();

            xml += "<CiscoIPPhoneExecute>\n";
            switch (param)
            {
                case "keypad":
                    //xml += "<ExecuteItem Priority=\"0\" URL=\"Key:KeyPad"+value+"\"/>\n";
                    xml += "<ExecuteItem Priority=\"0\" URL=\"App:Minimize:0::BCSTech/ipphonexml-main\"/>\n";
                    break;
            }
            xml += "</CiscoIPPhoneExecute>\n";

            // Return XML string
            return xml;
        }*/

        #endregion

        
        #region "  Private Methods  "

        private XmlDocument CustomSoftKeys(string strSoftKeys, int position)
        {
            XmlDocument SoftKeys = new XmlDocument();
            XmlElement sk_root = SoftKeys.CreateElement("root");
            string[] arrSoftkeys = strSoftKeys.Split('|');
            try
            {
                foreach (string softkey in arrSoftkeys)
                {
                    string[] arrlistitem = softkey.Split('_');
                    
                    // If URL starts with '?' prepend path to self
                    if (arrlistitem[1].StartsWith("?"))
                        arrlistitem[1] = "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx" + arrlistitem[1];

                    // Construct softkey xml
                    XmlElement x_SoftKeyItem = SoftKeys.CreateElement("SoftKeyItem");

                    XmlElement Name = SoftKeys.CreateElement("Name");
                    Name.InnerText = arrlistitem[0];
                    x_SoftKeyItem.AppendChild(Name);

                    XmlElement URL = SoftKeys.CreateElement("URL");
                    URL.InnerText = arrlistitem[1];
                    x_SoftKeyItem.AppendChild(URL);

                    XmlElement Position = SoftKeys.CreateElement("Position");
                    URL.InnerText = position.ToString();
                    x_SoftKeyItem.AppendChild(URL);

                    sk_root.AppendChild(x_SoftKeyItem);
                    position++;
                }
            }
            catch { }
            return SoftKeys;
        }
        
        #endregion

    }
}
