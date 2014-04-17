using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Drawing;
using Scheduler;
using Scheduler.Classes;
using Microsoft.VisualBasic;

namespace HSPI_IPPHONEXML
{
    /// <summary>
    /// Summary description for HSPI.
    /// </summary>
    [Serializable]
    public class HSPI
    {
        /*
         * NOTE:  HSPI is the interface used by HomeSeer to get into our application.
         * The HSPI object may be instantiated multiple times from HomeSeer and a 
         * Singleton Pattern is really desired, so I used the Singleton Pattern on 
         * my clsIPPhoneXMLApp object and the HSPI object passes everything through to that
         * object.
         */
        #region "  ENUMS and constants  "

        //	Define configuration filename
        public const string CFG_FILENAME = "hspi_ipphonexml.ini";

        #endregion

        #region "  Members  "
        private clsIPPhoneXMLApp                m_objApp = clsIPPhoneXMLApp.GetInstance();
        private clsDrawScreen                   m_objScreen = new clsDrawScreen();
        private clsWriteXML                     m_objXMLWriter = new clsWriteXML();
        private clsAXLAPI                       m_objAXL = new clsAXLAPI();
        private clsPhoneDevice                  m_objPhoneDev = new clsPhoneDevice();

        #endregion

        #region "  Accessor Methods for Members  "
        #endregion

        #region "  Constructors and Destructors   "
        public HSPI()
        {
        }

        ~HSPI()
        {
        }
        #endregion

        #region "  Initialization and Cleanup   "
        #endregion

        /*
		 *	This section is for the shared procedures that are common
		 *	to all types of interfaces
		 */
        #region	"  Common Plug-In Interface Procedures  "
        public string Name()
        {
            //	Short m_sUnitName for this plugin
            return clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT;
        }

        public int Capabilities()
        {
            //	OR the capabilities together to let HS know what this plug-in
            //	is capable of doing
            return HomeSeer.CA_IO;
        }

        public int AccessLevel()
        {
            //	Return the type of licensing that the plug-in uses
            return HomeSeer.AL_FREE;
        }

        public bool HSCOMPort()
        {
            //	TRUE if plug-in uses COM ports and you want to use HS pages 
            //	for configuration, FALSE otherwise
            return false;
        }

        public bool SupportsHS2()
        {
            // Before SetIO is called in your plug-in, the procedure SupportsHS2
            // is called.  If your plug-in has it and True is returned from that
            // procedure, then SetIOEx is called instead of SetIO.
            return true;
        }

        public bool SupportsConfigDevice2()
        {
            // Indicates that this plug-in uses the new config device feature enabling the
            // addition of controls to the device properties.
            return true;
        }

        public bool SupportsTriggerUI()
        {
            // Return True from this procedure to indicate to HomeSeer that your plug-in has
            // custom triggers, and thus has a TriggerUI procedure.
            return true;
        }

        public string TriggerUI(string sTrigger)
        {
            // Initialize device items for DeviceEnumeration
            clsDeviceEnumeration de;
            DeviceClass dev;

            // Input string processing
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "Entering TriggerUI(" + sTrigger +")");

            // Build output string
            StringBuilder sbTUI = new StringBuilder();
            
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerUI: Building Trigger Entry");
            string sAttributes = "0";
            sbTUI.Append("IP Phone XML Trigger\t");

            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerUI: Adding Control: Select Phone");
            sbTUI.Append(HomeSeer.TRIG_UI_DROP_LIST + "\t" + sAttributes + "\t");
            sbTUI.Append("Trigger Type:\t");
            sbTUI.Append("Functions List\t");
            sbTUI.Append("Device State Change\t");

            sbTUI.Append("\r");

            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerUI: Adding Control: Select Action");
            sbTUI.Append("\t\t");
            sbTUI.Append(HomeSeer.TRIG_UI_DROP_LIST + "\t" + sAttributes + "\t");
            sbTUI.Append("Triggering Event:\t");
            sbTUI.Append("--All Phones--\t");
            //  Enumerate through all the devices and display in drop down
            de = (clsDeviceEnumeration)m_objApp.ifHSApp.GetDeviceEnumerator();
            while (!de.Finished)
            {
                dev = (DeviceClass)de.GetNext();
                if (dev.dev_type_string == clsPhoneDevice.DT_IPPHONE)
                {
                    sbTUI.Append(dev.Name + "\t");
                }
            }

            /* If decide to implement multiple trigger definitions later
            sbTUI.Append("\r");
            sbTUI.Append((Char)1 + clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT + "\t");
            sbTUI.Append("Panel Trigger2");
            sbTUI.Append("\t" + HomeSeer.TRIG_UI_DROP_LIST + "\t" + sAttributes + "\t");
            sbTUI.Append("Select Trigger:");
            sbTUI.Append("\t" + "Item 1\tItem2\t");
            */
           
            return sbTUI.ToString();
        }

        public string TriggerUIFormat(String sTrigger)
        {            
            // Input string processing
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "Entering TriggerUIFormat(" + sTrigger + ")");

            int i;
            if (sTrigger.Length == 0)
                return "Error: No trigger string passed to TriggerUIFormat.";
            if (sTrigger.Contains(Convert.ToString(2)))
                return "Error: Bad trigger string passed to TriggerUIFormat.";

            string[] values = sTrigger.Split((Char)2);

            // index
            // 0 = plugin name (not used here, but used in HS to identify owner of trigger)
            // 1 = trigger name (not needed here)
            // 2 = value of first control in trigger tab
            // 3 = value of second, etc.

            /* If decide to implement multiple trigger definitions later
            if (values[1] == "Panel Trigger2")
                return "Motion status: " + values[2];
            else
            */

            //i = values[2].ToString;
            return "Phone detects " + values[3] + " Notes: " + values[5];

        }
        
        public string ValidateTriggerUI(String trigstr)
        {
            string[] items;
            int i;
            string s;
            if (trigstr == "")
                return "Invalid trigger string passed to ValidateTriggerUI";
            if (trigstr == "")
                return "Invalid trigger string passed to ValidateTriggerUI";
            if (trigstr.Trim() == "")
                return "Invalid trigger string passed to ValidateTriggerUI";
            //if (trigstr.Contains(Convert.ToChar(2))
            //    return "Invalid trigger string passed to ValidateTriggerUI";
            
            items = trigstr.Split((Char)2);
            
            // The below test will vary depending upon how many controls are in YOUR trigger string.
            //if (items.GetUpperBound < 2)
            //    return "Invalid trigger string passed to ValidateTriggerUI";

            s = trigstr.Replace(Convert.ToString(2),"-/-");

            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSPI::ValidateTriggerUI: trigstr: " + s);

            /*
        ' simulate and error if the user selects "Kitchen" as the zone
        i = Convert.ToInt32(items[2].Trim);
        If gZoneNames(i) = "Kitchen" Then
            Return "Invalid entry, Kitchen"
        Else
            Return ""
        End If
             */
            return "";
        }

        public bool SupportsActionUI()
        {
            // Return True from this procedure to indicate to HomeSeer that your plug-in has
            // custom actions, and thus has a ActionUI procedure.
            return true;
        }

        public string ActionUI(string sAction)
        {
            // Initialize device items for DeviceEnumeration
            clsDeviceEnumeration de;
            DeviceClass dev;

            // Build output string
            StringBuilder sbAUI = new StringBuilder();

            string sAttributes = "0";
            sbAUI.Append("IPPhoneXML Action\t");

            //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "ActionUI: Adding Control: Select Phone");
            sbAUI.Append(HomeSeer.TRIG_UI_DROP_LIST + "\t" + sAttributes + "\t");
            sbAUI.Append("Select Device:\t");
            sbAUI.Append("--All Phones--\t");

            //  Enumerate through all the devices and display in drop down
            de = (clsDeviceEnumeration)m_objApp.ifHSApp.GetDeviceEnumerator();
            while (!de.Finished)
            {
                dev = (DeviceClass)de.GetNext();
                if (dev.dev_type_string == clsPhoneDevice.DT_IPPHONE)
                {
                    sbAUI.Append(dev.Name + (Char)5 + dev.iomisc + "\t");
                }
            }
            sbAUI.Append("\r");

            //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "ActionUI: Display action controls");
            sbAUI.Append("\t\t");
            sbAUI.Append(HomeSeer.TRIG_UI_DROP_LIST + "\t" + sAttributes + "\t");
            sbAUI.Append("Select Action:\t");
            sbAUI.Append("Push Screen\t");
            sbAUI.Append("Push Custom Alert\t");
            //sbAUI.Append("Speak Message\t");
            //sbAUI.Append("Backlight Functions\t");

            // Based on action selected, display optional parameters
            try
            {
                // Split Action String
                string[] values = sAction.Split((Char)2);

                // index 0 = plugin name
                // index 1 = not used
                // index 2 = first action
                // index 3 = second action, etc.

                // Process actions array to get string values
                //string device = values[2];
                string action = values[3];
                //string param1 = values[4];
                switch (action)
                {
                    case "Push Custom Alert":
                        sbAUI.Append("\r\t\t");
                        sbAUI.Append(HomeSeer.TRIG_UI_TEXT + "\t" + sAttributes + "\t");
                        sbAUI.Append("Alert text:\t");
                        sbAUI.Append("\r\t\t");
                        sbAUI.Append(HomeSeer.TRIG_UI_DROP_LIST + "\t" + sAttributes + "\t");
                        sbAUI.Append("Expire In:\t");
                        sbAUI.Append("Disable" + (Char)5 + "0\t");
                        sbAUI.Append("10 sec" + (Char)5 + "10\t");
                        sbAUI.Append("15 sec" + (Char)5 + "15\t");
                        sbAUI.Append("20 sec" + (Char)5 + "20\t");
                        sbAUI.Append("30 sec" + (Char)5 + "30\t");
                        sbAUI.Append("45 sec" + (Char)5 + "45\t");
                        sbAUI.Append("60 sec" + (Char)5 + "60\t");
                        sbAUI.Append("90 sec" + (Char)5 + "90\t");
                        sbAUI.Append("2 min" + (Char)5 + "120\t");
                        sbAUI.Append("3 min" + (Char)5 + "180\t");
                        sbAUI.Append("5 min" + (Char)5 + "300\t");
                        sbAUI.Append("10 min" + (Char)5 + "600\t");
                        sbAUI.Append("15 min" + (Char)5 + "900\t");
                        sbAUI.Append("20 min" + (Char)5 + "1200\t");
                        sbAUI.Append("30 min" + (Char)5 + "1800\t");
                        sbAUI.Append("45 min" + (Char)5 + "2700\t");
                        sbAUI.Append("60 min" + (Char)5 + "3600\t");
                        sbAUI.Append("\r\t\t");
                        sbAUI.Append(HomeSeer.TRIG_UI_TEXT + "\t" + sAttributes + "\t");
                        sbAUI.Append("Alert tone:\t");
                        break;

                    case "Push Screen":
                        sbAUI.Append("\r\t\t");
                        sbAUI.Append(HomeSeer.TRIG_UI_DROP_LIST + "\t" + sAttributes + "\t");
                        sbAUI.Append("Screen:\t");

                        // Get INI section "screens" and list for event action drop list
                        string[] arrScreens = m_objApp.ifHSApp.GetINISection("screens", clsIPPhoneXMLApp.CFG_FILENAME).Split('\0');
                        foreach (string screen in arrScreens)
                        {
                            string[] screenSplit = screen.Split('=');
                            sbAUI.Append(screenSplit[1] + " (" + screenSplit[0] + ")" + (Char)5 + screenSplit[0] + "\t");
                        }
                        break;

                    default:
                        // No action control selected yet, no parameters to display
                        break;
                }
            }
            catch
            {
                // Do Nothing
            }
            return sbAUI.ToString();
        }

        public string ActionUIFormat(String sAction)
        {
            // Initialize device items for DeviceEnumeration
            clsDeviceEnumeration de;
            DeviceClass dev;

            // Build output string
            StringBuilder sbAUIFmt = new StringBuilder();

            if (sAction.Length == 0)
                return "Error: No trigger string passed to ActionUIFormat.";
            
            //if (sAction.Contains(Convert.ToString(2)))
            //    return "Error: Bad trigger string passed to ActionUIFormat.";
            //  ^^ need to complete validation, above code errors if the string contains "2"

            // Split Action String
            string[] values = sAction.Split((Char)2);

            // index
            // 0 = plugin name (not used here, but used in HS to identify owner of trigger)
            // 1 = not used
            // 2 = value of first control in trigger tab
            // 3 = value of second, etc.

            /* If decide to implement multiple trigger definitions later
            if (values[1] == "Panel Trigger2")
                return "Motion status: " + values[2];
            else
            */

            //  Enumerate through all the devices to find given name of device
            String devname = "";
            de = (clsDeviceEnumeration)m_objApp.ifHSApp.GetDeviceEnumerator();
            while (!de.Finished)
            {
                dev = (DeviceClass)de.GetNext();
                if (dev.iomisc == values[2])
                {
                    if (devname == "")
                        devname = "\"" + dev.Name + "\"";
                    else
                        devname = values[2];
                }
            }

            if ( devname == "" )
                devname = values[2] + " <font color=\"red\"><i>(MISSING)</i></font>";

            switch (values[3])
            {
                case "Push Screen":
                    sbAUIFmt.Append("Push screen " + values[4] + " to " + devname);
                    break;

                case "Push Custom Alert":
                    if (values[5] != "Disable")
                        sbAUIFmt.Append("Push alert to " + devname + " for " + values[5]);
                    else
                        sbAUIFmt.Append("Push alert to " + devname);
                    break;

                default:
                    sbAUIFmt.Append(values[3] + " on " + devname);
                    break;
            }

            /*
             * Refresh home screen on (All Phones | Bryan's Office)
             * Send Alert Message to (All Phones | Bryan's Office)
             * Play Audio File (%filename%) on (All Phones |  Bryan's Office)
             * Set Backlight (off | on) on (All Phones | Bryan's Office)
             * Place call to (%number) from (Bryan's Office)  // Only allow 1 device here
             */

            return sbAUIFmt.ToString();
        }

        public void TriggerAction(String sAction)
        {
            // Write the debug message
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "Entering TriggerAction(" + sAction + ")");

            // Initialize device for accessing Phone Internal URIs
            clsAXLAPI phonerequest = new clsAXLAPI();

            // Get the actions

            // Split Action String
            string[] values = sAction.Split((Char)2);

            // index 0 = plugin name
            // index 1 = not used
            // index 2 = first action
            // index 3 = second action, etc.

            // Process actions array to get string values
            string device = "";
            try
            {
                device = values[2];
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: device=" + device);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "TriggerAction: No target device specified in event action");
                return;
            }

            string action = "";
            try
            {
                action = values[3];
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: action=" + action);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "TriggerAction: Event action parameter has not been configured");
                return;
            }

            string param1 = "";
            try
            {
                param1 = values[4];
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: param1=" + param1);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: param1=NULL");
            }

            string param2 = "";
            try
            {
                param2 = values[5];
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: param2=" + param2);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: param2=NULL");
            }

            string param3 = "";
            try
            {
                param3 = values[6];
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: param3=" + param3);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: param3=NULL");
            }

            // Process the results
            switch (device)
            {
                case "--All Phones--":
                    // Some Code Here to extrapolate what "All Phones" means

                    break;

                /*
                case 1:
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: Trigger->1");
                    break;

                case 2:
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: Trigger->2");
                    break;
                */

                default:
                    // Some Code Here
                    break;
            }

            // Process the action
            switch (action)
            {
                case "Push Screen":
                    phonerequest.PushToCiscoPhone(device, "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx?screen=" + param1, "", 0);
                    //phonerequest.PushToCiscoPhone("App:RequestFocus:0:BCSTech/ipphonexml-main", 0);  this function does not work as documented - cisco bug?
                    break;

                case "Push Custom Alert":
                    //clsDrawScreen screen = new clsDrawScreen();
                    //screen.DrawScreenMain();
                    phonerequest.PushToCiscoPhone(device, "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx?screen=^customalert&amp;param=" + param1 + "&amp;refresh=" + param2 + ",Key:Exit", "Play:" + param3, 0);
                    break;

                case "Speak Message":
                    phonerequest.PushToCiscoPhone(device, "Play:" + param1, "", 0);
                    //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction: Action->2");
                    break;

                default:
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "TriggerAction: Action specified was not found.");
                    break;
            }
        }

        public void RegisterCallback(ref object frm)
        {
            //	Set the global information for the HS interfaces here now that we have them
            m_objApp.SetHomeSeerCallback((clsHSPI)frm);
            m_objApp.Initialize();
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSPI::RegisterCallback");
        }

        public short InterfaceStatus()
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSPI::InterfaceStatus");
            //	TODO ... get the real interface status (if I have any)
            return HomeSeer.IS_ERR_NONE;
        }

        #endregion

        /*
		 *	This section is for the procedures that are necessary for an I/O
		 *	device.  This is known as an Other type in the capabilities method.
		 */
        #region "  I/O - Other Plug-In Related Procedures  "
        public string InitIO(long port)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSPI::InitIO");
            try
            {

                //	Register the config link here
                object cfg = new clsHSWeb();
                m_objApp.ifHSApp.RegisterConfigLink(ref cfg, clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT);
                m_objApp.ifHSApp.RegisterLinkEx(ref cfg, clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT);

                //	Initialize IPPhoneXML Application and connect to devices
                m_objApp.EnableHomeSeerAccess();
            }
            catch (Exception ex)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Critical, "clsHSPI::InitIO: Failed to init: Exception: " + ex.ToString());
                return "HSPI::InitIO: Failed to init: Exception: " + ex.ToString();
            }

            return null;
        }

        public void ShutdownIO()
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSPI::ShutdownIO");
            try
            {

                //	Tell the hvac controller to disable HomeSeer access
                m_objApp.DisableHomeSeerAccess();
            }
            catch (Exception ex)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Critical, "clsHSPI::ShutdownIO: Failed to shutdown: Exception: " + ex.ToString());
            }
        }

        public void ConfigIO()
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSPI::ConfigIO");
        }

        #endregion

        #region "  HTTP / Phone Interface Procedures  "

        //public void SendSetTimeMessageToPhones()
        //{
        //    m_objApp.SendSetTimeMessageToAllPhones();
        //}

        //public void SendTestMessageToAllPhones()
        //{
        //    m_objApp.SendTestMessageToAllPhones();
        //}

        public string GetXMLOutput(string device_ip, string strScreen, string strParameters)
        {
            // Get phone details based on connecting client IP address
            clsAXLAPI.AXLPhone phoneDetail = m_objAXL.GetDeviceDetails(device_ip);
            
            // Use name of phone to tell HS what screen is open on device
            m_objPhoneDev.UpdateDeviceStatus(phoneDetail.DevName, strScreen);

            // Execute XML WriteScreen and return XML to requester
            string strDevInfo = phoneDetail.Model;
            return m_objXMLWriter.WriteScreen(strScreen, strParameters, strDevInfo);
        }

        public string[] GetRefresh(string strScreen)
        {
            string[] refresh = new string[2];

            // Get screen parameters from INI
            string strINIsection = "screen-" + strScreen;
            string ScreenType = m_objApp.ifHSApp.GetINISetting(strINIsection, "ScreenType", "", CFG_FILENAME);
            string ExpireTime = m_objApp.ifHSApp.GetINISetting(strINIsection, "ExpireTime", "", CFG_FILENAME);
            string ExpireDest = m_objApp.ifHSApp.GetINISetting(strINIsection, "ExpireDest", "", CFG_FILENAME);

            // Set screen type specific refreshes
            switch (ScreenType)
            {
                case "Clock":
                    // Set screen to refresh on the next minute tick, does not support user defined refresh
                    int intRefresh = Convert.ToInt32((TimeSpan.FromMinutes(Math.Ceiling(DateTime.Now.TimeOfDay.TotalMinutes)) - DateTime.Now.TimeOfDay).TotalSeconds + 1);
                    refresh[0] = intRefresh.ToString();
                    break;

                default:
                    // Get screen expire time and validate
                    try
                    {
                        if (Convert.ToInt32(ExpireTime) > 9999)
                            refresh[0] = "9999";
                        else
                            refresh[0] = ExpireTime;
                    }
                    catch
                    {
                        refresh[0] = "0";
                    }
                    // Check for internal refresh actions first
                    if (ExpireDest == "^referer")
                        refresh[1] = "SoftKey:Exit";
                    else if (ExpireDest == "^close")
                        refresh[1] = "Init:Services";
                    else
                        // Not internal URI, send screen to load
                        refresh[1] = "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx?screen=" + ExpireDest;
                    break;
            }

            return refresh;
        }

        public Bitmap GetPNGOutput(string strScreen, string strDisplayParam)
        {
            // Execute GetPNGOutput DrawScreen and return bitmap to requester
            return m_objScreen.DrawScreen(strScreen, strDisplayParam);
        }

        public void SubmitXMLAction(string strAction, System.Collections.Specialized.NameValueCollection QueryString)
        {
            // Split action request into parameters
            string[] arrAction = strAction.Split('|');
            string strActionType = arrAction[0];

            // What action type are we executing?
            switch (strActionType)
            {
                case "event":
                {
                    int intActionItemRef = Convert.ToInt32(arrAction[1]);
                    EventClass eventItem = m_objApp.ifHSApp.GetEventByRef(intActionItemRef);
                    m_objApp.ifHSApp.TriggerEvent(eventItem.Name);
                    break;
                }

                case "device":
                {
                    int intActionItemRef = Convert.ToInt32(arrAction[1]);
                    DeviceClass deviceItem = m_objApp.ifHSApp.GetDeviceByRef(intActionItemRef);
                    m_objApp.ifHSApp.CAPIHandleStatus(intActionItemRef, arrAction[2], Convert.ToInt32(arrAction[3]));
                    break;
                }

                case "climate":
                {
                    string strThermType = arrAction[1];
                    string strThermDevice = arrAction[2];
                    string strThermAction = arrAction[3];
                    
                    // Initialize variables for thermostat data
                    string CurOper = "0", CurTemp = "0", CurMode = "0", HeatSet = "0", CoolSet = "0", ModeSet = "0", FanSet = "0", HoldSet = "0";

                    // Submit action to HomeSeer and/or Plugin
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
                        /*CurOper = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetCurrentMode, 0);
                        CurTemp = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetTemp, 0);
                        HeatSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetHeatSet, 0);
                        CoolSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetCoolSet, 0);
                        ModeSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetModeSet, 0);
                        FanSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetFanMode, 0);
                        HoldSet = m_objApp.ifHSApp.ControlThermostat(strThermDevice, ref GetHoldMode, 0);*/
                    }
                    else
                    {
                        int thermID = Convert.ToInt32(strThermDevice);
                        object[] parameter = new object[3];
                        parameter[0] = thermID;
                        parameter[2] = 1;
                        Object thermObj = m_objApp.ifHSApp.Plugin(strThermType);
                        Type type = thermObj.GetType();

                        // Determine which parameter we are writing, and process through HSPI
                        switch (strThermAction)
                        {
                            case "temp":
                                {
                                    parameter[1] = Convert.ToInt32(QueryString.Get("cool"));
                                    type.InvokeMember("CmdSetCool", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter);
                                    parameter[1] = Convert.ToInt32(QueryString.Get("heat"));
                                    type.InvokeMember("CmdSetHeat", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter);

                                    break;
                                }

                            case "mode":
                                {
                                    parameter[1] = Convert.ToInt32(QueryString.Get("set"));
                                    type.InvokeMember("CmdSetMode", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter);
                                     //CmdSetMode(int Therm, int Mode, int Partition = 1, bool ASPX = false)
                                    break;
                                }

                            case "fan":
                                {
                                    parameter[1] = Convert.ToInt32(QueryString.Get("set"));
                                    type.InvokeMember("CmdSetFan", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter);
                                    //CmdSetFan(int Therm, int Mode, int Partition = 1, bool ASPX = false)

                                    break;
                                }

                            case "hold":
                                {
                                    parameter[1] = Convert.ToInt32(QueryString.Get("set"));
                                    type.InvokeMember("CmdSetHold", System.Reflection.BindingFlags.InvokeMethod, null, thermObj, parameter);
                                    //CmdSetHold(int Therm, int Mode, int Partition = 1, bool ASPX = false)
                                    break;
                                }
                        }
                    }

                    break;
                }
            }
        }

        // TODO: Can't figure out what this was going to do, so let's remove it in a few months (1-20-14)
        /*public string PushXMLExecute(string displayPage, string param)
        {
            // This function was created to allow input from phone to submit an "Execute" request from the plugin to itself
            // example: user presses keypad number while in application and we want to send that digit to the phone for dialing
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.SubmitXMLExecute: Starting with parameters (" + displayPage + ", " + param + ")");
            return m_objXMLWriter.PushExecute(param, displayPage);
        }*/

        public void SubmitNotify(string device_ip, string param, string value)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.SubmitNotify: Starting with parameters (" + device_ip + ", " + param + ", " + value + ")");

            // This function can support a large number of Notify requests, or requests that do not require a return response
            switch (param)
            {
                case "AppEvent":
                    // Get AXL Device information for updating the HS device (IP -> DevName)
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.SubmitNotify: Calling axlrequest.GetDeviceDetails(devByIP, " + device_ip + ")...");
                    clsAXLAPI.AXLPhone phoneDetail = m_objAXL.GetDeviceDetails(device_ip);
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.SubmitNotify: Device name returned is " + phoneDetail.DevName);

                    // Update HS Device status based on Notify received
                    try
                    {
                        m_objPhoneDev.UpdateDeviceStatus(phoneDetail.DevName, value);
                    }
                    catch (Exception e)
                    {
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "HSPI.SubmitNotify(" + device_ip + ", " + value + "): Update status failed [" + e + "]");
                    }
                    break;

            }

            /* OLD CODE for sending digits to phone directly, use later for dialing while in app?
            // Initialize device for accessing Phone Internal URIs
            clsAXLAPI phonerequest = new clsAXLAPI();

            // Send UserInput request
            phonerequest.PushUserInput(param,value,device);
            */
        }

        #endregion


        internal hsapplication GetHSIface()
        {
            throw new NotImplementedException();
        }
    }

}
