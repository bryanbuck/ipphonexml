using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using System.Threading;
using Scheduler;
using Scheduler.Classes;

namespace HSPI_IPPHONEXML
{
    [Serializable]
    class clsPhoneDevice
    {
        #region "  Enumerations and Constants  "
        private enum Status
        {
            UNREGISTERED = 0,
            REGISTERED = 1,
            HomeScreen = 2,
            Thermostat = 3
        };
        
        public enum ManufacturerValues
        {
            Uninitialized = -1,
            Cisco = 0,
            Polycom = 1
        };
        
        public enum CapabilitiesValues
        {
            Uninitialized = -1,
            Text = 0,
            Graphics = 1,
            EnhancedGraphics = 2
        };

        public enum SpeechAudioValues
        {
            Uninitialized = -1,
            Off = 0,
            On = 1
        };

        public enum StreamAudioValues
        {
            Uninitialized = -1,
            Off = 0,
            On = 1
        };

        public const string DT_IPPHONE = "IP Phone";

        private const int IOMISC_PHONE_INDEX = 0;

        #endregion

        #region "  Structures  "
        #endregion

        #region "  Members  "
		private string			   m_sPhoneName;
        private int                m_iPhoneDeviceNum = 0;

        private bool               m_bDeviceAttached = false;
        
        private ManufacturerValues m_eManufacturer = ManufacturerValues.Uninitialized;
        private CapabilitiesValues m_eCapabilities = CapabilitiesValues.Uninitialized;
        private SpeechAudioValues  m_eSpeechAudio = SpeechAudioValues.Uninitialized;
        private StreamAudioValues  m_eStreamAudio = StreamAudioValues.Uninitialized;

        private clsIPPhoneXMLApp   m_objApp = clsIPPhoneXMLApp.GetInstance();
        private DeviceClass        m_objAttachedDevice;
        #endregion

        #region "  Accessor Methods for Members  "

        public int PhoneDeviceNum { get; set; }

        public clsPhoneDevice (int devNum, string givenName)
	{
        this.PhoneDeviceNum = devNum;
        this.Phone = givenName;
	}

        public clsPhoneDevice()
        {

        }
		
        public string Phone
		{
			get
			{
				return m_sPhoneName;
			}
			set
			{
				m_sPhoneName = value;
			}
		}
        public string Name
        {
            get
            {
                if (m_bDeviceAttached)
                    return m_objAttachedDevice.Name;
                else
                    return "";
            }
        }
        public string Location
        {
            get
            {
                if (m_bDeviceAttached)
                    return m_objAttachedDevice.location;
                else
                    return "";
            }
        }
       // public string Description
       // {
       //     get
       //     {
       //         if (m_bDeviceAttached)
       //             return m_objAttachedDevice.description;
       //         else
       //             return "";
       //     }
       // }
        
       //  public DescriptionValues SystemState
       // public DeviceModelValues SystemState
       //public DeviceExtensionsValues SystemState
       // public DeviceIPAddressValues SystemState
       // public DeviceStatusValues SystemState
       // public SystemStateValues SystemState

        //public DeviceClass Device
        //{
        //    get
        //    {
        //        return m_objAttachedDevice;
        //    }
        //    set
        //    {
        //        m_objAttachedDevice = value;
        //    }
        //}
        //public bool DeviceAttached
        //{
        //    get
        //    {
        //        return m_bDeviceAttached;
        //    }
        //}
        //public HoldStatusValues HoldStatus
        //{
        //    get
        //    {
        //        return m_eCurrentStatus;
        //    }
        //    set
        //    {
        //        m_eCurrentStatus = value;
        //    }
        //}
        public string DevCode
        {
            get
            {
                if (m_bDeviceAttached == true)
                    return m_objAttachedDevice.dc;
                else
                    return "";
            }
        }

        public string HouseCode
        {
            get
            {
                if (m_bDeviceAttached == true)
                    return m_objAttachedDevice.hc;
                else
                    return "";
            }
        }

        #endregion

        #region "  Public Methods  "

        /* OBSOLETE: This was only being used during creation of new devices, directly acccessing CreateHomeseerPhoneDevice now instead
        public bool AttachHomeseerPhoneDevice(string sFriendlyName)
        {
            DeviceClass dev = FindHomeseerPhoneDevice();
            if (dev != null)
            {
                AttachDevice(dev);
                return true;
            }
            else
            {
                if (!CreateHomeseerPhoneDevice())
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "AttachHomeseerPhoneDevice: Failed to attach homeseer device to IP Phone " + m_sPhoneName);
                return false;
            }
        }
        */
        
        public void AttachDevice(DeviceClass dev)
        {
            m_objAttachedDevice = dev;
            m_objApp.SetUsedDevCode(Convert.ToInt32(m_objAttachedDevice.dc));
            m_bDeviceAttached = true;
            m_objApp.ifHSApp.SetDeviceValue(
                m_objAttachedDevice.hc + m_objAttachedDevice.dc,
                (int)Status.REGISTERED);
        }

        public void DetachDevice()
        {
            m_objApp.ifHSApp.SetDeviceValue(
                m_objAttachedDevice.hc + m_objAttachedDevice.dc,
                (int)Status.UNREGISTERED);
            m_bDeviceAttached = false;
            m_objApp.FreeDevCode(Convert.ToInt32(m_objAttachedDevice.dc));
            m_objAttachedDevice = null;
        }

        public bool CreateHomeseerPhoneDevice(string sIOMisc)
        {
            DeviceClass dev;

            //  Create the device
            dev = m_objApp.ifHSApp.NewDeviceEx(m_sPhoneName);

            //  set all the relevant information
            dev.hc = m_objApp.HouseCode;

            // Propogate through all device codes to find first available sequentially
            for (int i = 1; i < 99; i++)
            {
                if (m_objApp.ifHSApp.DeviceExistsRef(dev.hc + i.ToString()) == -1)
                {
                    dev.dc = i.ToString();
                    break;
                }
            }
            dev.@interface = clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT;
            dev.misc = HomeSeer.MISC_STATUS_ONLY;
            // dev.misc = HomeSeer.MISC_CONTROL_POPUP; <- For HS3, let's try the popup control to direct control the phone
            dev.dev_type_string = DT_IPPHONE;
            dev.iotype = HomeSeer.IOTYPE_CONTROL;
            dev.iomisc = sIOMisc;
            dev.values =
                "~Unregistered" + Convert.ToChar(2) + Convert.ToString((int)Status.UNREGISTERED) + Convert.ToChar(1) +
                "~Registered" + Convert.ToChar(2) + Convert.ToString((int)Status.REGISTERED);
            dev.buttons = clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT + (Char)2 + "Control" + (Char)1 + clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT + (Char)2 + "Reset";

            //	Finally, tell the phone what it's dev code is
            AttachDevice(dev);
            

            return true;
        }

        public bool HomeseerPhoneDeviceExist(string devName)
        {
            /* This function is called whenever we need to determine whether or not a given device exists or not,
             * namely from the Device Management web config page */
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HomeseerPhoneDeviceExist: Looking for device " + devName);

            // Initialize variables
            clsDeviceEnumeration de;
            DeviceClass dev;

            //  Enumerate through all the devices looking for devName
            de = (clsDeviceEnumeration)m_objApp.ifHSApp.GetDeviceEnumerator();
            while (!de.Finished)
            {
                dev = (DeviceClass)de.GetNext();
                if ((dev.dev_type_string == DT_IPPHONE) && (GetDeviceName(dev.iomisc) == devName))
                {
                    // Device has been found
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HomeseerPhoneDeviceExist: Device found at " + dev.hc + dev.dc);
                    return true;
                }
            }
            // Device not found
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "HomeseerPhoneDeviceExist: Device NOT found in database");
            return false;
        }

        public string HomeseerPhoneDeviceGetName(string devName)
        {
            /* This function is called to return the HS Device Name based on the phone system device name
             * NOTE: This function differs from the HSPI EventUI code that has extra processing for duplicate or no matches found*/

            // Initialize variables
            clsDeviceEnumeration de;
            DeviceClass dev;

            // Enumerate through all the devices looking for devName
            de = (clsDeviceEnumeration)m_objApp.ifHSApp.GetDeviceEnumerator();
            while (!de.Finished)
            {
                dev = (DeviceClass)de.GetNext();
                if ((dev.dev_type_string == DT_IPPHONE) && (GetDeviceName(dev.iomisc) == devName))
                {
                    // Return first device found for now (see HSPI.cs for duplicate handling)
                    return dev.Name;
                }
            }
            // Error device not found (function should only be called when HomeseerPhoneDeviceExist has been run)
            return "<font color=\"red\">ERROR</font>";
        }

        public void UpdateDeviceStatus(string device, string screen)
        {
            /* This function should be called whenever the application status for a particular device is updated,
             * such as when the application gains or loses focus.  Device "device" status will be set to "screen" */

            // Initialize variables
            clsDeviceEnumeration de;
            DeviceClass dev;

            // Create class objects for use in function
            //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsPhoneDevice.UpdateDeviceStatus: Creating axlrequest object...");
            //clsAXLAPI axlrequest = new clsAXLAPI();
            //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsPhoneDevice.UpdateDeviceStatus: Creating phoneDetail object...");
            //clsAXLAPI.AXLPhone phoneDetail = new clsAXLAPI.AXLPhone();

            // Get Device Name string by using AXL data / IP address
            //string devName = axlrequest.GetCiscoPhoneByIP(device_ip, m_objApp); --OBSOLETE FUNCTION
            //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsPhoneDevice.UpdateDeviceStatus: Calling axlrequest.GetDeviceDetails(devByIP, " + device_ip + ")...");
            //phoneDetail = axlrequest.GetDeviceDetails("devByIP", device_ip);
            //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsPhoneDevice.UpdateDeviceStatus: Device name returned is " + phoneDetail.DevName);

            try
            {
                //  Enumerate through all the devices looking for devName
                de = (clsDeviceEnumeration)m_objApp.ifHSApp.GetDeviceEnumerator();
                int i = 0;
                while (!de.Finished)
                {
                    dev = (DeviceClass)de.GetNext();
                    if ((dev.dev_type_string == DT_IPPHONE) && (GetDeviceName(dev.iomisc) == device))
                    {
                        string hc = dev.hc;
                        string dc = dev.dc;
                        //m_objApp.ifHSApp.SetDeviceValue(hc + dc, (int)Status.);
                        if (m_objApp.ifHSApp.DeviceString(hc + dc) != screen)
                        {
                            m_objApp.ifHSApp.SetDeviceString(hc + dc, screen);
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "UpdateDeviceStatus: " + device + " changed to \"" + screen + "\"");
                        }
                        i++;
                    }
                }
                if (i == 0)
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Warning, "UpdateDeviceStatus: " + device + " does not exist in HomeSeer. Functionality on this device will be limited.");
            }
            catch
            {
                // If no matching device is found, throw an error
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "UpdateDeviceStatus: Failed to update status for " + device);
            }

        }

        public string GetDeviceStatus(string device)
        {
            /* This function should be called whenever the application status for a particular device is updated,
             * such as when the application gains or loses focus.  When called, the status will be set for the 
             * device param1 for in HS, and the status will be updated with param2 */

            // Initialize variables
            clsDeviceEnumeration de;
            DeviceClass dev;

            //  Enumerate through all the devices looking for devName
            de = (clsDeviceEnumeration)m_objApp.ifHSApp.GetDeviceEnumerator();
            int i = 0;
            while (!de.Finished)
            {
                dev = (DeviceClass)de.GetNext();
                if ((dev.dev_type_string == DT_IPPHONE) && (GetDeviceName(dev.iomisc) == device))
                {
                    return m_objApp.ifHSApp.DeviceString(dev.hc + dev.dc);
                }
            }
            // If no matching device is found, throw an error
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Warning, "GetDeviceStatus: Failed to retrieve status for " + device);
            return "";

        }

        #region "  public Web UI Methods  "
        // Builds this stat's portion of the Configuration HTML page.
        // This page allows the user to specify a status device from a drop down list of all defined HS devices, to select the items that are displayed for 
        // this stat, to select the controls to display for this stat, and to enable or disable this stat

        public string BuildConfigPage()
        {
            StringBuilder p = new StringBuilder();
            string classname = ((m_iPhoneDeviceNum % 2) == 0 ? "tableroweven" : "tablerowodd");

            p.Append("<tr>\n");
            p.Append("<td noWrap class=\"" + classname + "\" align=center valign=middle>" + m_iPhoneDeviceNum + "</td>\n");
            p.Append("<td noWrap class=\"" + classname + "\" align=left valign=middle width='30%%'>\n");	  
            p.Append("<table border='0' width='100%' cellspacing='0' cellpadding='0'><tr>");
            p.Append("<td width='15%' align=right>" + GetStringHTML(Name) + "</td>\n<td width='85%'>");
            p.Append("</td></tr></table></td>");
            
            // Build the table of display and control options
	
            p.Append("<td class=\"" + classname + "\" align=center>\n");
            p.Append("<TABLE cellSpacing=1 cellPadding=1 border=0>\n");

            //	str += m_StatDevice->BuildDisplayOptions(m_ThermoNumber, classname);
            p.Append("</table>\n");	
            p.Append("</td>\n");
            p.Append("<td class=\"" + classname + "\" align=center>\n");
            p.Append("<TABLE cellSpacing=1 cellPadding=1 border=0>\n");

            //	str += m_StatDevice->BuildControlOptions(m_ThermoNumber, classname);
            p.Append("</table>\n");	
            p.Append("</td>\n");

            //	m_StatDevice->get_Enable(&fl);
            p.Append("<td class=\"" + classname + "\" align=center>\n");


            // Finally add the enable checkbox

            p.Append("<INPUT id=\"Enabled" + m_iPhoneDeviceNum + "\" class=\"formcheckbox\" type=\"checkbox\" s=\"Enabled" + m_iPhoneDeviceNum + "\"" + " CHECKED" + ">");
            p.Append("</td>\n</tr>\n");

            return p.ToString();
        }
	

// Builds this stat's portion of the main HTML page. A table with controls and outputs for each item the stat controls like mode, csp, hsp, etc.

        public string BuildPhoneString()
        {
 			StringBuilder	p = new StringBuilder();

            p.Append(GetDeviceNameHTML());
            p.Append(GetDeviceCodeHTML());
            //p.Append(GetDeviceDescHTML());
            //p.Append(GetDeviceModelHTML());
            //p.Append(GetDeviceExtensionsHTML());
            //p.Append(GetDeviceIPAddressHTML());
            //p.Append(GetDeviceStatusHTML());

            p.Append("</tr>\n");

	        return p.ToString();
        }

        // Builds the HTML page that display's this stat's schedule

        //public string BuildSchedulePage()
        //{
        //    StringBuilder p = new StringBuilder();
        //    string classname = ((m_iPhoneDeviceNum % 2) == 0 ? "tableroweven" : "tablerowodd");

        //    // Display the stat's s and have it span 2 rows
	
        //    p.Append("<tr>\n");
        //    p.Append(GetDeviceNameHTML());

        //    // Create a table for each schedule

        //    int rownum = 1;
        //    foreach (clsScheduleDay sd in m_objScheduleDays)
        //    {
        //        p.Append("<td class=\"" + classname + "\" align=center>\n");
        //        p.Append(sd.GenerateHTMLTable(m_iPhoneDeviceNum, rownum));
        //        p.Append("</td>\n");
        //        rownum++;
        //    }
        //    return p.ToString();
        //}
	


        
        #endregion


        #endregion

        #region "  Private Methods    "
        private string GetDeviceName(string sIoMisc)
        {
            return sIoMisc;
        }

        private void SetPhoneDeviceStatus(string sStatus)
        {
            //	Check if we have a homeseer device attached to us
            if (m_bDeviceAttached == true)
            {
                //	Make sure the device still exists in HS (can't figure how to 
                //	get notified if the device gets deleted, so we'll just check on status
                //	changes
                int nRef = m_objApp.ifHSApp.GetDeviceRef(HouseCode + DevCode);
                if (nRef == -1)
                {
                    //	It's been deleted...
                    m_objApp.FreeDevCode(Convert.ToInt32(DevCode));
                    DetachDevice();
                    m_objApp.LogInformation(
                        "clsPhoneDevice::SetPhoneDeviceStatus: Detected phone (" +
                        m_sPhoneName + ":" +
                        Name +
                        ") was deleted in HomeSeer");
                }
            }

            m_objApp.LogInformation(
                "clsPhoneDevice::SetPhoneDeviceStatus: Setting phone (" +
                m_sPhoneName + ":" +
                Name +
                ") status to " + sStatus);

            //	Make sure it is in HomeSeer before notifying it
            if (m_bDeviceAttached == true)
            {
                m_objApp.ifHSApp.SetDeviceString(
                    HouseCode + DevCode,
                    sStatus,
                    true);
                m_objApp.ifHSApp.SetDeviceValue(
                    HouseCode + DevCode,
                    (int)Status.REGISTERED);
            }
        }

        /* OBSOLETE FUNCTION: Device deletion is handled through native HS device management
        private void DeleteHomeseerPhoneDevice()
        {
            
            //	remove the phone from HS and the dev code from IPPhoneXMLApp
            if (m_bDeviceAttached == true)
            {
                int nRef = m_objApp.ifHSApp.GetDeviceRef(HouseCode + DevCode);
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsPhoneDevice.DeleteHomeseerPhoneDevice: Deleting device (" +
                    DevCode + ":" +
                    Name + ")");
                DetachDevice();
                m_objApp.ifHSApp.DeleteDevice(nRef);
            }
        }
        */

        /* OBSOLETE: Can't figure out what value this has, other than preventing duplicate device creation
        private DeviceClass FindHomeseerPhoneDevice()
        {
            clsDeviceEnumeration de;
            DeviceClass dev;
            string sHouseCode = m_objApp.HouseCode;

            //  Enumerate through all the devices looking for one of mine
            de = (clsDeviceEnumeration)m_objApp.ifHSApp.GetDeviceEnumerator();
            while (!de.Finished)
            {
                dev = (DeviceClass)de.GetNext();
                if ((dev.dev_type_string == DT_IPPHONE) && (GetDeviceName(dev.iomisc) == m_sPhoneName))
                {
                    return dev;
                }
            }
            return null;
        }
        */
         
        #region " Private Web UI Methods "
        // The routines below are used in constructing the thermostat's web page setup interface
        private string GetStringHTML(string s)
        {
            return s.Replace(" ", "&nbsp;");
        }

        // Function that formats the thermostat number as a table cell

        private string GetNumberHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + m_iPhoneDeviceNum + "</td>\n";
        }

        // Function that formats the stat device as a table cell

        private string GetDeviceCodeHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + HouseCode + DevCode + "</td>\n";
        }

        // Function that formats the stat name as a table cell

        private string GetDeviceNameHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + Location + "&nbsp;" + Name + "</td>\n";
        }

        // Return the stat mode in HTML

        /*
        private string GetDeviceDescHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + Description + "</td>\n";
        }

        // Return the circulate fan status in HTML

        private string GetDeviceModelHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + DeviceModel.ToString() + "</td>\n";
        }

        // Return the blower fan status in HTML

        private string GetDeviceExtensionsHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + DeviceExtensions + "</td>\n";
        }

        // Return the fan status in HTML

        private string GetDeviceIPAddressHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + DeviceIPAddress.ToString() + "</td>\n";
        }
        
        // Return the current operating status in HTML

        private string GetDeviceStatusHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + DeviceStatus.ToString() + "</td>\n";
        }
        private string GetSystemStateHTML()
        {
            return "<td align=\"center\" class=\"" + (((m_iPhoneDeviceNum % 2) == 0) ? "tablerowodd" : "tableroweven") + "\">" + SystemState.ToString() + "</td>\n";
        }
        */
        

// Return a series of HTML buttons that can be used to control the mode
#if false
        private string GetModeControlHTML()
{
	CString	str;
	CString	str1;
	CString	degstr;
	BOOL	opt[4];
	BOOL	fl;
	BOOL	aux;
	BOOL	hpr;
	int		i;
	int		cnt = 0;
	int		btncnt = 0;

	get_SupportsAux(&aux);
	get_SupportsHPR(&hpr);
	str = _T("");
	str += _T("<td align=\"center\" class=\"");str+=_T("tablerowodd");str+= _T("\">\n");
	m_StatDevice->get_DisplayMode(&fl);
	if (!fl) {
	  str += _T("&nbsp;</td>");
	  return str;
	}
	m_StatDevice->get_HeatControl(&opt[0]);
	m_StatDevice->get_CoolControl(&opt[1]);
	m_StatDevice->get_AutoControl(&opt[2]);
	m_StatDevice->get_OffControl(&opt[3]);
	for (i=0;i<4;i++) if (opt[i]) cnt++;
	if (cnt == 0) {
	  str += _T("&nbsp;</td>");
	  return str;
	}
	if (opt[3]) {
	  str1.Format(_T("<INPUT class=\"formbutton\" id=\"OffButton_%d\" type=\"button\" value=\"Off\" name=\"OffButton_%d\" onclick=\"Action('%d', 'Off')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	  btncnt++;
	}
	if (opt[2]) {
	  str1.Format(_T("<INPUT class=\"formbutton\" id=\"AutoButton_%d\" type=\"button\" value=\"Auto\" name=\"AutoButton_%d\" onclick=\"Action('%d', 'Auto')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	  btncnt++;
	}
	if ((btncnt % 2) == 0) str += _T("<br>");
	if (opt[0]) {
	  str1.Format(_T("<INPUT class=\"formbutton\" id=\"HeatButton_%d\" type=\"button\" value=\"Heat\" name=\"HeatButton_%d\" onclick=\"Action('%d', 'Heat')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	  btncnt++;
	  if (aux) {
	    if ((btncnt % 2) == 0) str += _T("<br>");
	    str1.Format(_T("<INPUT class=\"formbutton\" id=\"AuxButton_%d\" type=\"button\" value=\"Aux\" name=\"AuxButton_%d\" onclick=\"Action('%d', 'Aux')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	    str += str1;
	    btncnt++;
	  }
	  if (hpr) {
	    if ((btncnt % 2) == 0) str += _T("<br>");
	    str1.Format(_T("<INPUT class=\"formbutton\" id=\"HPRButton_%d\" type=\"button\" value=\"HPR\" name=\"HPRButton_%d\" onclick=\"Action('%d', 'HPR')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	    str += str1;
	    btncnt++;
	  }
	}
	if ((btncnt % 2) == 0) str += _T("<br>");
	if (opt[1]) {
	  str1.Format(_T("<INPUT class=\"formbutton\" id=\"CoolButton_%d\" type=\"button\" value=\"Cool\" name=\"CoolButton_%d\" onclick=\"Action('%d', 'Cool')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	  btncnt++;
	}
	str += _T("</td>\n");
	return str;
}
// Return an HTML button that can be used to reset the filter days

        private string GetFilterDaysControlHTML()
{
	CString	str;
	CString	str1;

	str = _T("");
	str += _T("<td align=\"center\" class=\"");str+=_T("tablerowodd");str+= _T("\">\n");
	str1.Format(_T("<INPUT class=\"formbutton\" id=\"FilterButton_%d\" type=\"button\" value=\"Reset\" name=\"FilterButton_%d\" onclick=\"Action('%d', 'FilterReset')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	str += str1;
	str += _T("</td>\n");
	return str;
}

// Return a series of HTML buttons that can be used to control the fan mode

        private string GetFanControlHTML()
{
	CString	str;
	CString	str1;
	BOOL	onflag;
	BOOL	offflag;
	BOOL	fl;

	str = _T("");
	m_StatDevice->get_DisplayFanStatus(&fl);
	m_StatDevice->get_FanOnControl(&onflag);
	m_StatDevice->get_FanOffControl(&offflag);
	str += _T("<td align=\"center\" class=\"");str+=_T("tablerowodd");str+= _T("\">\n");
	if ((!onflag && !offflag) || !fl) {
	  str += _T("&nbsp;</td>");
	  return str;
	}
	if (onflag) {
	  str1.Format(_T("<INPUT class=\"formbutton\" id=\"FanonButton_%d\" type=\"button\" value=\"On\" name=\"FanonButton_%d\" onclick=\"Action('%d', 'Fanon')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	  if (offflag) str += _T("<br>");
	}
	if (offflag) {
	  str1.Format(_T("<INPUT class=\"formbutton\" id=\"FanAutoButton_%d\" type=\"button\" value=\"Auto\" name=\"FanAutoButton_%d\" onclick=\"Action('%d', 'Fanauto')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	}
	str += _T("</td>\n");
	return str;
}

// Return a series of HTML buttons that can be used to control the hold state

        private string GetHoldControlHTML()
{
	CString	str;
	CString	str1;
	BOOL	fl;
	BOOL	fl1;

	str = _T("");
	str += _T("<td align=\"center\" class=\"");str+=_T("tablerowodd");str+= _T("\">\n");
	m_StatDevice->get_DisplayHoldStatus(&fl);
	m_StatDevice->get_ToggleHoldControl(&fl1);
	if (!fl || !fl) {
	  str += _T("&nbsp;</td>");
	  return str;
	}
//	str1.Format(_T("<INPUT class=\"formbutton\" id=\"ToggleButton\" type=\"button\" value=\"Toggle\" name=\"ToggleButton\" onclick=\"Action('%d', 'Togglehold')\">\n"), m_ThermoNumber);
	str1.Format(_T("<INPUT class=\"formbutton\" id=\"HoldOn_%d\" type=\"button\" value=\"On\" name=\"HoldOn_%d\" onclick=\"Action('%d', 'HoldOn')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	str += str1;
	str += _T("<br>\n");
	str1.Format(_T("<INPUT class=\"formbutton\" id=\"HoldOff_%d\" type=\"button\" value=\"Off\" name=\"HoldOff_%d\" onclick=\"Action('%d', 'HoldOff')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	str += str1;
	str += _T("</td>\n");
	return str;
}

// Return a HTML drop down list of temperature for the CSP

        private string GetCSPControlHTML(CString tempStr)
{
	CString	str;
	CString	str1;
	BOOL	fl;
	int		temp;

	str = _T("");
	m_StatDevice->get_DisplayCoolSetpoint(&fl);
	str += _T("<td align=\"center\" class=\"");str+=_T("tablerowodd");str+= _T("\">\n");
	if (!fl) {;
	  str += _T("&nbsp;</td>");
	  return str;
	}
	str1.Format(_T("<SELECT id=\"CSP%d\" name=\"CSP%d\" onchange=\"Action('%d', 'CSPSet')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	str += str1;
	temp = (int) (m_CSP + 0.5);
	str += SelectTemperatureHTML(tempStr, temp, m_IsF);
//	str += GetTemperatureString(temp);
	str += _T("</SELECT></TD>\n");
	return str;
}

// Return a HTML drop down list of temperature for the HSP

        private string GetHSPControlHTML(CString tempStr)
{
	CString	str;
	CString	str1;
	BOOL	fl;
	int		temp;

	str = _T("");
	m_StatDevice->get_DisplayHeatSetpoint(&fl);
	str += _T("<td align=\"center\" class=\"");str+=_T("tablerowodd");str+= _T("\">\n");
	if (!fl) {;
	  str += _T("&nbsp;</td>");
	  return str;
	}
	str1.Format(_T("<SELECT id=\"HSP%d\" name=\"HSP%d\" onchange=\"Action('%d', 'HSPSet')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	str += str1;
	temp = (int) (m_HSP + 0.5);
	str += SelectTemperatureHTML(tempStr, temp, m_IsF);
//	str += GetTemperatureString(temp);
	str += _T("</SELECT></TD>\n");
	return str;
}
#endif
#if false
        private string BuildScheduleCell(CString classname, CTypedPtrList<CPtrList, CString*>* fList)
{
	CString								str;
	CString								str1;

	str = _T("");
	str1.Format(_T("<td class=\"%s\" align=\"center\" valign=\"top\">\n"), LPCTSTR(classname));
	str += str1;
	if (fList->GetCount() > 0) {
	  str += _T("Existing Schedule Files<br>\n");
	  str1.Format(_T("<SELECT id=\"LoadSched%d\" name=\"LoadSched%d\">\n"), m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	  str += LoadTPFFileNames(fList);
	  str += _T("</SELECT><br>\n");
	  str1.Format(_T("<INPUT class=\"formbutton\" id=\"LoadSched%d\" type=\"button\" value=\"Load\" name=\"LoadSched%d\" onclick=\"Action('%d', 'Load')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	  str1.Format(_T("<INPUT class=\"formbutton\" id=\"SaveSched%d\" type=\"button\" value=\"Save\" name=\"SaveSched%d\" onclick=\"Action('%d', 'Save')\">\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	  str += str1;
	}
	else {
	  str += _T("&nbsp;\n");
	}
	str1.Format(_T("</td>\n<td class=\"%s\" align=\"center\" valign=\"top\">\n"), LPCTSTR(classname));
	str += str1;
	str += _T("Save Schedule File As<br>\n");
	str1.Format(_T("<INPUT id=\"SaveFName%d\" type=\"text\" name=\"SaveFName%d\"><br>\n"), m_ThermoNumber, m_ThermoNumber);
	str += str1;
	str1.Format(_T("<INPUT class=\"formbutton\" id=\"SaveAsSched%d\" type=\"button\" value=\"SaveAs\" name=\"SaveAsSched%d\" onclick=\"Action('%d', 'SaveAs')\"><br>\n"), m_ThermoNumber, m_ThermoNumber, m_ThermoNumber);
	str += str1;
	str += _T("</td>\n");
	return str;
}
#endif

        #endregion

        #endregion
                
    }
}
