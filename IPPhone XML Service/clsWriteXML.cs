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

        public string WriteScreen(String strDisplayScreen, String strParameters)
        {
            // Look up screen parameters from INI
            string strINIsection = "screen-" + strDisplayScreen;
            string ScreenType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenType", "", CFG_FILENAME);
            string ScreenTitle = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenTitle", "", CFG_FILENAME);
            if (ScreenTitle == "")
                ScreenTitle = strDisplayScreen;    
            string MessageText = m_objApp.ifHSApp.GetINISetting(strINIsection, "MessageText", "", CFG_FILENAME);
            if (MessageText == "")
                MessageText = "HomeSeer Automation System";
            string Softkeys = m_objApp.ifHSApp.GetINISetting(strINIsection, "Softkeys", "", CFG_FILENAME);
            string xml = "";
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();
            
            // Compile XML based on screen type
            switch (ScreenType)
            {
                case "Clock":
                    xml = "<CiscoIPPhoneGraphicFileMenu appId=\"BCSTech/ipphonexml\" onAppFocusGained=\"http://" + ipaddr + "/ipphonexml.aspx\" onAppFocusLost=\"Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&amp;param=AppEvent&amp;value=Background\" onAppClosed=\"Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&amp;param=AppEvent&amp;value=Closed\">\n" +
                    "<LocationX>-1</LocationX>\n" +
                    "<LocationY>-1</LocationY>\n" +
                    "<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=png&amp;screen=main</URL>\n" +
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
                    "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=execute&amp;screen=phone&amp;param=keypad&amp;value=5</URL>\n" +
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
                    "</MenuItem>\n";
                    xml += CustomSoftKeys(Softkeys, 1);
                    xml += "</CiscoIPPhoneGraphicFileMenu>";
                    break;

                case "Lighting":
                    // Get devices from HS and convert to proper class
                    object deviceObject = m_objApp.ifHSApp.GetDeviceEnumerator();
                    clsDeviceEnumeration deviceEnum = (clsDeviceEnumeration)deviceObject;

                    // Load elements specific to this screen type
                    string Location1 = m_objApp.ifHSApp.GetINISetting(strINIsection, "Location1", "", CFG_FILENAME);
                    string Location2 = m_objApp.ifHSApp.GetINISetting(strINIsection, "Location2", "", CFG_FILENAME);
                    string GroupBy = m_objApp.ifHSApp.GetINISetting(strINIsection, "GroupBy", "", CFG_FILENAME);
                    string[] arrParameters = strParameters.Split('|');
                    
                    // Initialize and load items for display into list
                    List<DeviceClass> deviceList = new List<DeviceClass>();
                    List<String> groupList = new List <String>();

                    // Make the list for display
                    while (!deviceEnum.Finished)
                    {
                        // Get Next DeviceClass item
                        DeviceClass deviceItem = deviceEnum.GetNext();

                        // Only process if Location field filters match
                        if (Location1 != "" && deviceItem.location != Location1) ;
                        else if (Location2 != "" && deviceItem.location2 != Location2) ;
                        else
                        {
                            // Switch based on screen parameters
                            switch (GroupBy){
                                case "Loc1":
                                    if (arrParameters[0] == "")
                                        if (!groupList.Contains(deviceItem.location))
                                            groupList.Add(deviceItem.location);
                                    else if (deviceItem.location.Contains(arrParameters[0]))
                                        deviceList.Add(deviceItem);
                                    break;

                                case "Loc2":
                                    if (arrParameters[0] == "")
                                        if (!groupList.Contains(deviceItem.location2))
                                            groupList.Add(deviceItem.location2);
                                    else if (deviceItem.location2.Contains(arrParameters[0]))
                                        deviceList.Add(deviceItem);
                                    break;
                                
                                case "Loc12":
                                    if (arrParameters[0] == "")
                                        if (!groupList.Contains(deviceItem.location))
                                            groupList.Add(deviceItem.location);
                                    else if (arrParameters[1] == "")
                                        if (!groupList.Contains(deviceItem.location2))
                                            groupList.Add(deviceItem.location2);
                                    else if (deviceItem.location.Contains(arrParameters[0]) && deviceItem.location2.Contains(arrParameters[1]))
                                        deviceList.Add(deviceItem);
                                    break;

                                case "Loc21":
                                    if (arrParameters[0] == "")
                                        if (!groupList.Contains(deviceItem.location2))
                                            groupList.Add(deviceItem.location2);
                                    else if (arrParameters[1] == "")
                                        if (!groupList.Contains(deviceItem.location))
                                            groupList.Add(deviceItem.location);
                                    else if (deviceItem.location2.Contains(arrParameters[0]) && deviceItem.location.Contains(arrParameters[1]))
                                        deviceList.Add(deviceItem);
                                    break;

                                default:
                                    deviceList.Add(deviceItem);
                                    break;
                            }                            
                        }
                    }

                    xml = "<CiscoIPPhoneMenu>\n" +
                        "<Title>HS Functions</Title>\n" +
                        "<Prompt>Select Function...</Prompt>\n" +
                        "<SoftKeyItem>\n" +
                        "	<Name>Select</Name>\n" +
                        "	<URL>SoftKey:Select</URL>\n" +
                        "	<Position>1</Position>\n" +
                        "</SoftKeyItem>\n" +
                        "<SoftKeyItem>\n" +
                        "	<Name>Cancel</Name>\n" +
                        "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;screen=main</URL>\n" +
                        "	<Position>3</Position>\n" +
                        "</SoftKeyItem>\n";

                    if (groupList.Count > 0)
                    {
                        foreach (string s in groupList)
                        {
                            xml += "<MenuItem>\n" +
                            "	<Name>" + s + "</Name>\n" +
                            "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=action&amp;screen=" + strDisplayScreen + "&amp;param=" + s + "</URL>\n" +
                            "</MenuItem>\n";
                        }
                    }
                    else
                    {
                        foreach (DeviceClass dev in deviceList)
                        {
                            xml += "<MenuItem>\n" +
                                "	<Name>" + dev.Name + "</Name>\n" +
                                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=action&amp;screen=main&amp;param=event&amp;value=" + dev.@ref + "</URL>\n" +
                                "</MenuItem>\n";
                        }
                    }

                    xml += "</CiscoIPPhoneMenu>";
                    break;
                
                case "Events":
                    // Get Event Object from HS and convert to proper class
                    object eventObject = m_objApp.ifHSApp.GetEventEnumerator();
                    clsEventEnumeration eventEnum = (clsEventEnumeration)eventObject;
                    
                    // Define and load elements andspecific to this screen type
                    string EventGroup = m_objApp.ifHSApp.GetINISetting(strINIsection, "Location1", "", CFG_FILENAME);
                    
                    xml = "<CiscoIPPhoneMenu>\n" +
                        "<Title>HS Functions</Title>\n" +
                        "<Prompt>Select Function...</Prompt>\n" +
                        "<SoftKeyItem>\n" +
                        "	<Name>Select</Name>\n" +
                        "	<URL>SoftKey:Select</URL>\n" +
                        "	<Position>1</Position>\n" +
                        "</SoftKeyItem>\n" +
                        "<SoftKeyItem>\n" +
                        "	<Name>Cancel</Name>\n" +
                        "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;screen=main</URL>\n" +
                        "	<Position>3</Position>\n" +
                        "</SoftKeyItem>\n";

                    while (!eventEnum.Finished)
                    {

                        // Get Next EventClass item
                        EventClass eventItem = eventEnum.GetNext();
                        // Add Event Name to Array if matches configured EventGroup
                        if (EventGroup != "" && eventItem.group != EventGroup) ;
                        else 
                        {
                            xml += "<MenuItem>\n" +
                                "	<Name>" + eventItem.Name + "</Name>\n" +
                                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=action&amp;screen=main&amp;param=event&amp;value=" + eventItem.evref + "</URL>\n" +
                                "</MenuItem>\n";
                        }
                    }

                    xml += "</CiscoIPPhoneMenu>";
                    break;

                case "Climate":
                    string therm_id = "1";
                    xml = "<CiscoIPPhoneGraphicFileMenu appId=\"BCSTech/ipphonexml-thermostat\" onAppFocusGained=\"http://" + ipaddr + "/ipphonexml.aspx\">\n" +
                    "<LocationX>-1</LocationX>\n" +
                    "<LocationY>-1</LocationY>\n" +
                    "<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=png&amp;screen=thermostat|" + therm_id + "</URL>\n" +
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
                    "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=execute&amp;screen=phone&amp;param=keypad&amp;value=5</URL>\n" +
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
                    "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;screen=functions</URL>\n" +
                    "	<Position>1</Position>\n" +
                    "</SoftKeyItem>\n" +
                    "<SoftKeyItem>\n" +
                    "	<Name>Climate</Name>\n" +
                    "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;screen=thermostat|0</URL>\n" +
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
                    
                case "Index":
                    // Get list of screens 
                    string strScreens = m_objApp.ifHSApp.GetINISection("screen-Index", CFG_FILENAME);
                    string[] arrScreens = strScreens.Split('\0');
                    xml = "<CiscoIPPhoneMenu>\n" +
                        "<Title>Main Menu</Title>\n" +
                        "<Prompt>HomeSeer Automation System</Prompt>\n" +
                        "<SoftKeyItem>\n" +
                        "	<Name>Select</Name>\n" +
                        "	<URL>SoftKey:Select</URL>\n" +
                        "	<Position>1</Position>\n" +
                        "</SoftKeyItem>\n" +
                        "<SoftKeyItem>\n" +
                        "	<Name>Cancel</Name>\n" +
                        "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;screen=main</URL>\n" +
                        "	<Position>3</Position>\n" +
                        "</SoftKeyItem>\n";

                    foreach (string s in arrScreens)
                    {
                        xml += "<MenuItem>\n" +
                                "	<Name>" + s + "</Name>\n" +
                                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;screen=" + s + "</URL>\n" +
                                "</MenuItem>\n";
                    }

                    xml += "</CiscoIPPhoneMenu>";
                    break;

                default:
                    xml = "<CiscoIPPhoneText>\n" +
                    "<Title>ERROR!</Title>\n" +
                    "<Prompt>Press Exit to continue...</Prompt>\n" +
                    "<Text>Unable to locate screen! Please check configuration</Text>\n" +
                    "</CiscoIPPhoneText>";
                    break;
            }
            return xml;
        }

        public string WriteScreenExecute(string param, string value, string displayPage)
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
        }

        public string CustomAlert(string alert_text, string alert_expire)
        {
            /* CustomAlert() receives a parameter alert_text to be used to display a standard text
             * message on the IP Phone screen with only a close button.  In the future, implement
             * parameters to set the timeout before automatic closure, and possibly priority*/
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsWriteXML.WriteScreenMain: Writing XML Data for Home Screen");
            string xml = "";
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();

            xml = "<CiscoIPPhoneText appId=\"BCSTech/ipphonexml\">\n" +
                "<Title>HomeSeer Alert!</Title>\n" +
                "<Prompt>HomeSeer Event Triggered Alert</Prompt>\n" +
                "<Text>" + alert_text + "</Text>\n" +
                "</CiscoIPPhoneText>";

            // Return XML string
            return xml;
        }

        #endregion

        
        #region "  Private Methods  "

        private string CustomSoftKeys(string softkeys, int position)
        {
            string xml = "";
            string[] arrSoftkeys = softkeys.Split('|');
            try
            {
                foreach (string softkey in arrSoftkeys)
                {
                    string[] arrlistitem = softkey.Split('+');
                    
                    // If URL starts with '?' prepend path to self
                    if (arrlistitem[1].StartsWith("?"))
                        arrlistitem[1] = "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx" + arrlistitem[1];

                    // Construct softkey xml
                    xml += "<SoftKeyItem>\n" +
                    "	<Name>" + arrlistitem[0] + "</Name>\n" +
                    "	<URL>" + arrlistitem[1] + "</URL>\n" +
                    "	<Position>" + position + "</Position>\n" +
                    "</SoftKeyItem>\n";
                    position++;
                }
            }
            catch { }
            return xml;
        }
        
        #endregion

    }
}
