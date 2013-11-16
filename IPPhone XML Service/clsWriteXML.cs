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
        // 

        public string WriteScreen(String DisplayScreen)
        {
            // Look up screen parameters from INI
            string strINIsection = "screen-" + DisplayScreen;
            string ScreenType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenType", "", CFG_FILENAME);
            string ScreenTitle = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenTitle", "", CFG_FILENAME);
            if (ScreenTitle == "")
                ScreenTitle = DisplayScreen;    
            string StatusText = m_objApp.ifHSApp.GetINISetting(strINIsection, "StatusText", "", CFG_FILENAME);
            if (StatusText == "")
                StatusText = "HomeSeer Automation System";
            string xml = "";
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();
            
            // Compile XML based on screen type
            switch (ScreenType)
            {
                case "Clock":
                    xml = "<CiscoIPPhoneGraphicFileMenu appId=\"BCSTech/ipphonexml\" onAppFocusGained=\"http://" + ipaddr + "/ipphonexml.aspx\" onAppFocusLost=\"Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&amp;param=AppEvent&amp;value=Background\" onAppClosed=\"Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&amp;param=AppEvent&amp;value=Closed\">\n" +
                "<LocationX>-1</LocationX>\n" +
                "<LocationY>-1</LocationY>\n" +
                "<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=png&amp;display_page=main</URL>\n" +
                "<Prompt>" + StatusText + "</Prompt>\n" +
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
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=execute&amp;display_page=phone&amp;param=keypad&amp;value=5</URL>\n" +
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
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=functions</URL>\n" +
                "	<Position>1</Position>\n" +
                "</SoftKeyItem>\n" +
                "<SoftKeyItem>\n" +
                "	<Name>Climate</Name>\n" +
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=thermostat|0</URL>\n" +
                "	<Position>2</Position>\n" +
                "</SoftKeyItem>\n" +
                "<SoftKeyItem>\n" +
                "	<Name>Phone</Name>\n" +
                "	<URL>Init:Services</URL>\n" +
                "	<Position>3</Position>\n" +
                "</SoftKeyItem>\n" +
                "<SoftKeyItem>\n" +
                "	<Name>Lighting</Name>\n" +
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=lighting</URL>\n" +
                "	<Position>5</Position>\n" +
                "</SoftKeyItem>\n" +
                "<SoftKeyItem>\n" +
                "	<Name>Security</Name>\n" +
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=security</URL>\n" +
                "	<Position>6</Position>\n" +
                "</SoftKeyItem>\n" +
                "</CiscoIPPhoneGraphicFileMenu>";
                    break;

                case "Events":
                    // Get Event Object from HS and convert to proper class
                    object eventObject = m_objApp.ifHSApp.GetEventEnumerator();
                    clsEventEnumeration eventEnum = (clsEventEnumeration)eventObject;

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
                        "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=main</URL>\n" +
                        "	<Position>3</Position>\n" +
                        "</SoftKeyItem>\n";

                    while (!eventEnum.Finished)
                    {
                        // Get Next EventClass item
                        EventClass eventItem = eventEnum.GetNext();
                        // Add Event Name to Array if matches configured EventGroup
                        if (eventItem.group == m_objApp.ifHSApp.GetINISetting("screen1", "EventGroup", "IPPhoneXML", clsIPPhoneXMLApp.CFG_FILENAME))
                            xml += "<MenuItem>\n" +
                                "	<Name>" + eventItem.Name + "</Name>\n" +
                                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=action&amp;display_page=main&amp;param=event&amp;value=" + eventItem.evref + "</URL>\n" +
                                "</MenuItem>\n";
                    }

                    xml += "</CiscoIPPhoneMenu>";
                    break;

                case "Climate":
                    string therm_id = "1";
                    xml = "<CiscoIPPhoneGraphicFileMenu appId=\"BCSTech/ipphonexml-thermostat\" onAppFocusGained=\"http://" + ipaddr + "/ipphonexml.aspx\">\n" +
                "<LocationX>-1</LocationX>\n" +
                "<LocationY>-1</LocationY>\n" +
                "<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=png&amp;display_page=thermostat|" + therm_id + "</URL>\n" +
                "<Prompt>" + StatusText + "</Prompt>\n" +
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
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=execute&amp;display_page=phone&amp;param=keypad&amp;value=5</URL>\n" +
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
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=functions</URL>\n" +
                "	<Position>1</Position>\n" +
                "</SoftKeyItem>\n" +
                "<SoftKeyItem>\n" +
                "	<Name>Climate</Name>\n" +
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=thermostat|0</URL>\n" +
                "	<Position>2</Position>\n" +
                "</SoftKeyItem>\n" +
                "<SoftKeyItem>\n" +
                "	<Name>Phone</Name>\n" +
                "	<URL>Init:Services</URL>\n" +
                "	<Position>3</Position>\n" +
                "</SoftKeyItem>\n" +
                "<SoftKeyItem>\n" +
                "	<Name>Lighting</Name>\n" +
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=lighting</URL>\n" +
                "	<Position>5</Position>\n" +
                "</SoftKeyItem>\n" +
                "<SoftKeyItem>\n" +
                "	<Name>Security</Name>\n" +
                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=security</URL>\n" +
                "	<Position>6</Position>\n" +
                "</SoftKeyItem>\n" +
                "</CiscoIPPhoneGraphicFileMenu>";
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
                        "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=main</URL>\n" +
                        "	<Position>3</Position>\n" +
                        "</SoftKeyItem>\n";

                    foreach (string s in arrScreens)
                    {
                        xml += "<MenuItem>\n" +
                                "	<Name>" + s + "</Name>\n" +
                                "	<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=xml&amp;display_page=" + s + "</URL>\n" +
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

    }
}
