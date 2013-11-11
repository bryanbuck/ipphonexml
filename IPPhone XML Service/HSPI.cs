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
            sbAUI.Append("Refresh Home Screen\t");
            sbAUI.Append("Send Alert Message\t");
            sbAUI.Append("Play Audio File\t");
            sbAUI.Append("Backlight Functions\t");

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
                    case "Send Alert Message":
                        sbAUI.Append("\r\t\t");
                        sbAUI.Append(HomeSeer.TRIG_UI_TEXT + "\t" + sAttributes + "\t");
                        sbAUI.Append("Alert text:\t");
                        sbAUI.Append("\r\t\t");
                        sbAUI.Append(HomeSeer.TRIG_UI_DROP_LIST + "\t" + sAttributes + "\t");
                        sbAUI.Append("Expiration:\t");
                        sbAUI.Append("Disable\t");
                        sbAUI.Append("10 sec\t");
                        sbAUI.Append("15 sec\t");
                        sbAUI.Append("20 sec\t");
                        sbAUI.Append("30 sec\t");
                        sbAUI.Append("45 sec\t");
                        sbAUI.Append("60 sec\t");
                        sbAUI.Append("90 sec\t");
                        sbAUI.Append("2 min\t");
                        sbAUI.Append("3 min\t");
                        sbAUI.Append("5 min\t");
                        sbAUI.Append("10 min\t");
                        sbAUI.Append("15 min\t");
                        sbAUI.Append("20 min\t");
                        sbAUI.Append("30 min\t");
                        sbAUI.Append("45 min\t");
                        sbAUI.Append("60 min\t");
                        break;

                    case "Play Audio File":
                        sbAUI.Append("\r\t\t");
                        sbAUI.Append(HomeSeer.TRIG_UI_TEXT + "\t" + sAttributes + "\t");
                        sbAUI.Append("File Name:\t");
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
                case "Play Audio File":
                    sbAUIFmt.Append("Play " + values[4] + " on " + devname);
                    break;

                case "Send Alert Message":
                    if (values[5] != "Disable")
                        sbAUIFmt.Append("Display message on " + devname + " for " + values[5]);
                    else
                        sbAUIFmt.Append("Display message on " + devname);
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
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): device=" + device);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "TriggerAction(): No target device specified in event action");
                return;
            }

            string action = "";
            try
            {
                action = values[3];
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): action=" + action);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "TriggerAction(): Event action parameter has not been configured");
                return;
            }

            string param1 = "";
            try
            {
                param1 = values[4];
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): param1=" + param1);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): param1=NULL");
            }

            string param2 = "";
            try
            {
                param2 = values[5];
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): param2=" + param2);
            }
            catch
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): param2=NULL");
            }

            // Process the results
            switch (device)
            {
                case "--All Phones--":
                    // Some Code Here to extrapolate what "All Phones" means

                    break;

                /*
                case 1:
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): Trigger->1");
                    break;

                case 2:
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): Trigger->2");
                    break;
                */

                default:
                    // Some Code Here
                    break;
            }

            // Process the action
            switch (action)
            {
                case "Refresh Home Screen":
                    phonerequest.PushToCiscoPhone(device, "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx", 1);
                    //phonerequest.PushToCiscoPhone("App:RequestFocus:0:BCSTech/ipphonexml-main", 0);  this function does not work as documented - cisco bug?
                    break;

                case "Send Alert Message":
                    //clsDrawScreen screen = new clsDrawScreen();
                    //screen.DrawScreenMain();
                    int expiry;
                    switch (param2)
                    {
                        case "10 sec":
                            expiry = 10;
                            break;
                        case "15 sec":
                            expiry = 15;
                            break;
                        case "20 sec":
                            expiry = 20;
                            break;
                        case "30 sec":
                            expiry = 30;
                            break;
                        case "45 sec":
                            expiry = 45;
                            break;
                        case "60 sec":
                            expiry = 60;
                            break;
                        case "90 sec":
                            expiry = 90;
                            break;
                        case "2 min":
                            expiry = 120;
                            break;
                        case "3 min":
                            expiry = 180;
                            break;
                        case "5 min":
                            expiry = 300;
                            break;
                        case "10 min":
                            expiry = 600;
                            break;
                        case "15 min":
                            expiry = 900;
                            break;
                        case "20 min":
                            expiry = 1200;
                            break;
                        case "30 min":
                            expiry = 1800;
                            break;
                        case "45 min":
                            expiry = 2700;
                            break;
                        case "60 min":
                            expiry = 3600;
                            break;
                        default:
                            expiry = 0;
                            break;
                    }
                    phonerequest.PushToCiscoPhone(device, "http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx?response_type=execute&amp;display_page=CustomAlert&amp;param1=" + param1 + "&amp;refresh_cmd=close&amp;refresh_in=" + expiry, 0);
                    break;

                case "Play Audio File":
                    phonerequest.PushToCiscoPhone(device, "Play:" + param1, 0);
                    //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "TriggerAction(): Action->2");
                    break;

                default:
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "TriggerAction(): Action specified was not found.");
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

        public string GetXMLOutput(string device_ip, string displayPage)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.GetXMLOutput: Calling axlrequest.GetDeviceDetails(devByIP, " + device_ip + ")...");
            clsAXLAPI.AXLPhone phoneDetail = m_objAXL.GetDeviceDetails("devByIP", device_ip);
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.GetXMLOutput: Device name returned is " + phoneDetail.DevName);
            string[] ui_params = displayPage.Split('|');
            switch (ui_params[0])
            {
                case "functions":
                    return m_objXMLWriter.WriteScreenFunctions();
                case "thermostat":
                    // Set application active status in HS
                    try
                    {
                        m_objPhoneDev.UpdateDeviceStatus(phoneDetail.DevName, "Climate");
                    }
                    catch (Exception e)
                    {
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "HSPI.GetXMLOutput(" + device_ip + ", Climate): Update status failed ["+ e +"]");
                    }

                    // Return XML data for application display
                    return m_objXMLWriter.WriteScreenThermostat(ui_params[1]);

                case "main":
                default:
                    // Set application active status in HS
                    try
                    {
                        m_objPhoneDev.UpdateDeviceStatus(phoneDetail.DevName, "Main");
                    }
                    catch (Exception e)
                    {
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "HSPI.GetXMLOutput(" + device_ip + ", Main): Update status failed ["+ e +"]");
                    }

                    // Return XML data for application display
                    return m_objXMLWriter.WriteScreenMain();

            }

        }

        public Bitmap GetPNGOutput(string displayPage)
        {
            string[] ui_params = displayPage.Split('|');
            switch (ui_params[0])
            {
                case "thermostat":
                    return m_objScreen.DrawScreenThermostat(ui_params[1]);
                case "main":
                default:
                    return m_objScreen.DrawScreenMain();
            }
        }

        public void SubmitXMLAction(string param, int value)
        {
            switch (param)
            {
                case "event":
                    EventClass eventItem = m_objApp.ifHSApp.GetEventByRef(value);
                    m_objApp.ifHSApp.TriggerEvent(eventItem.Name);
                    break;
            }
        }

        public string SubmitXMLExecute(string displayPage, string param1, string param2, string param3)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.SubmitXMLExecute: Starting with parameters (" + displayPage + ", " + param1 + ", " + param2 + ", " + param3 + ")");

            // If we can capture an action here, do it and process the rest, otherwise send to legacy WriteScreenExecute function
            switch (displayPage)
            {
                case "CustomAlert":
                    return m_objXMLWriter.CustomAlert(param1,param2);

                default:
                    // Send Execute Request and return Execute XML - REMOVE/REPLACE?
                    return m_objXMLWriter.WriteScreenExecute(param1, param2, displayPage);
            }
        }
        public void SubmitNotify(string device_ip, string param, string value)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.SubmitNotify: Starting with parameters (" + device_ip + ", " + param + ", " + value + ")");

            // This function can support a large number of Notify requests, or requests that do not require a return response
            switch (param)
            {
                case "AppEvent":
                    // Get AXL Device information for updating the HS device (IP -> DevName)
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HSPI.SubmitNotify: Calling axlrequest.GetDeviceDetails(devByIP, " + device_ip + ")...");
                    clsAXLAPI.AXLPhone phoneDetail = m_objAXL.GetDeviceDetails("devByIP", device_ip);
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
