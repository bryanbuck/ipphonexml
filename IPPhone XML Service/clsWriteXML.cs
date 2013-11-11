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

        #region " Accessor Methods for Configuration "
        private string MessageText
        {
            get
            {
                string sMessageText;
                sMessageText = m_objApp.ifHSApp.GetINISetting("screen1", "MessageText", "", CFG_FILENAME);
                if (sMessageText != "")
                    return sMessageText;
                else
                    return "HomeSeer Automation System";
            }
        }

        #endregion

        #region "  Public Methods  "
        // 

        public string WriteScreenMain()
        {
            /* WriteScreenMain() Formats the XML output required to display the Home Screen, including the
             * URL used to retrieve the PNG formatted screen output */
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsWriteXML.WriteScreenMain: Writing XML Data for Home Screen");
            string xml = "";
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();

            xml = "<CiscoIPPhoneGraphicFileMenu appId=\"BCSTech/ipphonexml\" onAppFocusGained=\"http://" + ipaddr + "/ipphonexml.aspx\" onAppFocusLost=\"Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&amp;param=AppEvent&amp;value=Background\" onAppClosed=\"Notify:http:" + ipaddr + ":80:ipphonexml.aspx?response_type=notify&amp;param=AppEvent&amp;value=Closed\">\n" +
                "<LocationX>-1</LocationX>\n" +
                "<LocationY>-1</LocationY>\n" +
                "<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=png&amp;display_page=main</URL>\n" +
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
                "	<Name>VoiceMail</Name>\n" +
                "	<URL>http://192.168.2.5/voiceview/common/login.do</URL>\n" +
                "	<Position>4</Position>\n" +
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

            // Return XML string
            return xml;
        }

        public string WriteScreenFunctions()
        {
            /* WriteScreenFunctions() Formats the XML output required to display the Functions Screen, and
             * includes the code to Enumerate the Events programmed in HS for this plugin */
            //clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "WriteScreenFunctions(): Writing XML Data for Functions Screen");
            string xml = "";
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();

            // Get Object from HS
            object eventObject = m_objApp.ifHSApp.GetEventEnumerator();
            // Convert Object to proper class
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

            // Return XML string
            return xml;
        }

        public string WriteScreenThermostat(string therm_id)
        {
            /* WriteScreenThermostat() Formats the XML output required to display the Thermostat Screen, including the
             * URL used to retrieve the PNG formatted screen output */
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "WriteScreenThermostat(): Writing XML Data for Thermostat Screen");
            string xml = "";
            string ipaddr = m_objApp.ifHSApp.GetIPAddress();

            xml = "<CiscoIPPhoneGraphicFileMenu appId=\"BCSTech/ipphonexml-thermostat\" onAppFocusGained=\"http://" + ipaddr + "/ipphonexml.aspx\">\n" +
                "<LocationX>-1</LocationX>\n" +
                "<LocationY>-1</LocationY>\n" +
                "<URL>http://" + ipaddr + "/ipphonexml.aspx?response_type=png&amp;display_page=thermostat|" + therm_id + "</URL>\n" +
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
                "	<Name>VoiceMail</Name>\n" +
                "	<URL>http://192.168.2.5/voiceview/common/login.do</URL>\n" +
                "	<Position>4</Position>\n" +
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

            // Return XML string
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
