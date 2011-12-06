using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Timers;
using Scheduler;
using Scheduler.Classes;

namespace HSPI_IPPHONEXML
{
    [Serializable]
	class clsIPPhoneXMLApp
	{
		#region "  Enumerations and Constants   "

        // Summary:
        //     Identifies the type of event that has caused the trace.
        public enum TraceEventType
        {
            // Summary:
            //     Fatal error or application crash.
            Critical = 1,
            //
            // Summary:
            //     Recoverable error.
            Error = 2,
            //
            // Summary:
            //     Noncritical problem.
            Warning = 4,
            //
            // Summary:
            //     Informational message.
            Information = 8,
            //
            // Summary:
            //     Debugging trace.
            Verbose = 16,
        }

        private enum Status
        {
            UNKNOWN = 0,
            CONNECTED = 1,
            EQUIPMENT_FAULT = 2
        };
        //	Public string used for devices to identify them as belonging to 
        //	this plug-in
		public const string		PLUGIN_IN_NAME_SHORT =	"IP Phone XML";

		//	Define configuration filename
		public const string	CFG_FILENAME = "hspi_ipphonexml.ini";

		//	Configuration keys
        public const string     CFG_KEY_LOGLEVEL = "loglevel";
        public const string     CFG_KEY_LOGFILE = "logfile";
        public const string     CFG_KEY_MAXUNITS = "numUnits";
        public const string     CFG_KEY_MSGDELAY = "msgDelay";
        public const string     CFG_KEY_MSGTIMEOUT = "msgTimeOut";
        public const string     CFG_KEY_MSGWAITACK = "msgWaitAck";

		//	Configuration values
		public const string		CFG_LOGLEVEL_NONE =		"0";
		public const string		CFG_LOGLEVEL_CRITICAL =	"1";
		public const string		CFG_LOGLEVEL_ERROR =	"2";
		public const string		CFG_LOGLEVEL_WARNING =	"3";
		public const string		CFG_LOGLEVEL_INFO =		"4";
        public const string     CFG_LOGLEVEL_VERBOSE =  "5";

		//	Private constants
        private const int       IPPX_MAXIMUM_DEVCODE = 99;
        private const string    IPPX_MASTER_TYPE = "IP Phone XML";
        private const string    IPPX_MASTER_NAME = "IP Phone XML Device";
        private const string    IPPX_MASTER_MAGIC = "IP Phone XML Device";
        private const string    IPPX_MASTER_DEVCODE = "99";

        #endregion

		#region "  Members  "
		static clsIPPhoneXMLApp						s_objSingletonInstance = null;
		static readonly object						s_objLock = new object();

        private bool                                m_bDeviceAttached = false;
        private DeviceClass                         m_objAttachedDevice = null;

        private int                                 m_iMsgDelay = 0;
        private int                                 m_iMsgTimeOut = 0;
        private int                                 m_iMsgWaitAck = 0;

        private TraceEventType                      m_eTraceLevel = TraceEventType.Critical;

        private List<clsPhoneDevice>                m_objPhoneList = new List<clsPhoneDevice>();
        private List<clsIconDevice>                 m_objIconList = new List<clsIconDevice>();
        //private Configuration                       m_cfgApp = null;	// Configuration access (simple object)
		//private TraceSource							m_trcApp = null;	// For diagnostic tracing (simple object)
		private clsHSPI								m_ifHSPI = null;	// Interface to HomeSeer HSPI
		private hsapplication						m_ifHSApp = null;	// Interface to HomeSeer Application
        bool[]                                      m_bUsedDevCodes = new bool[IPPX_MAXIMUM_DEVCODE + 1];

		#endregion

		#region "  Accessor Methods for Members  "
		//	Accessor method to get one and only instance of this Singleton object
		static public clsIPPhoneXMLApp GetInstance()
		{
            if (s_objSingletonInstance == null)
                lock (s_objLock)
			    {
                    if (s_objSingletonInstance == null)
                    {
					    s_objSingletonInstance = new clsIPPhoneXMLApp();
				    }
                }

            return s_objSingletonInstance;
        }

        public hsapplication ifHSApp
		{
			get { return m_ifHSApp; }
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

        public int MsgDelay
        {
            get { return m_iMsgDelay; }
        }
        public int MsgTimeOut
        {
            get { return m_iMsgTimeOut; }
        }
        public int MsgWaitAck
        {
            get { return m_iMsgWaitAck; }
        }

        public int NumberOfPhones
        {
            get { return m_objPhoneList.Count; }
        }

        public List<clsPhoneDevice> Phones
        {
            get { return m_objPhoneList; }
        }

        public int NumberOfIcons
        {
            get { return m_objIconList.Count; }
        }

        public List<clsIconDevice> Icons
        {
            get { return m_objIconList; }
        }

        #endregion

		#region "  Constructor and Destructor   "
		//	Static constructor used because this object is a Singleton
		static clsIPPhoneXMLApp()
		{
		}

		//	Primary constructor is private so no one can instantiate this 
		//	Singleton object directly
		private clsIPPhoneXMLApp()
		{
		}

		~clsIPPhoneXMLApp()
		{
		}
		#endregion

		#region "  Public Methods  "

        public bool AttachHomeseerMasterDevice()
        {
            DeviceClass dev = FindHomeseerMasterDevice();
            if (dev != null)
            {
                AttachDevice(dev);
                return true;
            }
            else
            {
                if (!CreateHomeseerMasterDevice())
                {
                    TraceEvent(clsIPPhoneXMLApp.TraceEventType.Critical, "clsIPPhoneXMLApp.AttachHomeseerMasterDevice: Failed to create master device for plugin!");
                }
                return false;
            }
        }

        public void AttachDevice(DeviceClass dev)
        {
            m_objAttachedDevice = dev;
            SetUsedDevCode(Convert.ToInt32(m_objAttachedDevice.dc));
            m_bDeviceAttached = true;
            ifHSApp.SetDeviceValue(
                m_objAttachedDevice.hc + m_objAttachedDevice.dc,
                (int)Status.CONNECTED);
        }

        public void DetachDevice()
        {
            ifHSApp.SetDeviceValue(
                m_objAttachedDevice.hc + m_objAttachedDevice.dc,
                (int)Status.UNKNOWN);
            m_bDeviceAttached = false;
            FreeDevCode(Convert.ToInt32(m_objAttachedDevice.dc));
            m_objAttachedDevice = null;
        }
        

		#region "    Initialization and Cleanup  "
		public void Initialize()
		{
           //	Now that we have the HomeSeer object, open up the configuration - Section can be removed
            //InitConfiguration();

            //	Init our tracing capability				
            InitTrace();
            //InitUnits();

            //	Trace this event after we init the trace (otherwise it won't show up)
            TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::Initialize");
		}

		public void Cleanup()
		{
            TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::Cleanup");

            CleanupPhones();
			/*
            if ( m_trcApp != null )
			{
                m_trcApp.Flush();
				m_trcApp.Close();
				m_trcApp = null;
			}
            */
			m_ifHSApp = null;
			m_ifHSPI = null;
        }

        public void HSEvent(object[] parms)
        {
            int nRefCode;
            DeviceClass dev;

            TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::HSEvent called, params[0]: " + parms[0].ToString() + " params[1]: " + parms[1].ToString() + " params[2]: " + parms[2].ToString() + " params[3]: " + parms[3].ToString());

            try
            {
                //	Check if the object being referenced is from my plug-in
                nRefCode = (int)parms[3];
                dev = ifHSApp.GetDeviceByRef(nRefCode);
                if (dev == null)
                    return;
                if (dev.@interface != clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT)
                    return;
            }
            catch (Exception ex)
            {
                TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::HSEvent exception received: '" + ex.ToString() + "'");
            }
        }


        //public void SendMessageToPanel(int unitno, string szMessage)
        //{
        //    // need to check that we have successfully initialized                if (m_objSACommMgr != null)
        //    {
        //        TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::SendMessageToUnit '" + szMessage + "'");

        //        //	send the message to the correct unit
        //        m_objPhoneList[unitno].SendMessageToUnit(szMessage);

        //    }
        //}
        //public void SendSetTimeMessageToAllPhones()
        //{
        //    foreach (clsPhoneDevice objPhone in m_objPhoneList)
        //    {
        //        if (objPhone.Enabled)
        //            objPhone.SendSetTimeMessageToUnit();
        //    }

        //}
        //public void SendTestMessageToAllPhones()
        //{
        //        send the message to the correct unit
        //    foreach (clsPhoneDevice objPhone in m_objPhoneList)
        //    {
        //        if (objPhone.Enabled)
        //            objPhone.SendTestMessageToUnit();
        //    }
        //}
        #endregion

		#region "    Tracing and Diagnostics  "
        static public void TraceEvent(clsIPPhoneXMLApp.TraceEventType eType, string sMessage)
		{
            GetInstance().InternalTraceEvent(eType, sMessage);
		}

		static public void LogInformation( string sMessage )
		{
            GetInstance().InternalLogInformation(sMessage);
        }

        public void SetTraceLevel(string sLevel)
        {
            //TextWriterTraceListener txt;

            //txt = (TextWriterTraceListener) m_trcApp.Listeners[1];
            switch (sLevel)
            {
                case CFG_LOGLEVEL_NONE:
                    m_eTraceLevel = TraceEventType.Critical;
                    break;
                case CFG_LOGLEVEL_CRITICAL:
                    //txt.Filter = new EventTypeFilter(SourceLevels.Critical);
                    //m_trcApp.Switch.Level = SourceLevels.Critical;
                    m_eTraceLevel = TraceEventType.Critical;
                    break;
                case CFG_LOGLEVEL_ERROR:
                    //txt.Filter = new EventTypeFilter(SourceLevels.Error);
                    //m_trcApp.Switch.Level = SourceLevels.Error;
                    m_eTraceLevel = TraceEventType.Error;
                    break;
                case CFG_LOGLEVEL_WARNING:
                    //txt.Filter = new EventTypeFilter(SourceLevels.Warning);
                    //m_trcApp.Switch.Level = SourceLevels.Warning;
                    m_eTraceLevel = TraceEventType.Warning;
                    break;
                case CFG_LOGLEVEL_INFO:
                    //txt.Filter = new EventTypeFilter(SourceLevels.Information);
                    //m_trcApp.Switch.Level = SourceLevels.Information;
                    m_eTraceLevel = TraceEventType.Information;
                    break;
                case CFG_LOGLEVEL_VERBOSE:
                    //txt.Filter = new EventTypeFilter(SourceLevels.Verbose);
                    //m_trcApp.Switch.Level = SourceLevels.Verbose;
                    m_eTraceLevel = TraceEventType.Verbose;
                    break;
            }
        }

        /* Remove this non-HS configuration code after validated not needed
		public string GetConfig( string sConfig, string sDefault )
		{
			string								sRet = null;
			KeyValueConfigurationElement		kvElem;

			kvElem = m_cfgApp.AppSettings.Settings[sConfig];
			if ( kvElem == null )
				sRet = sDefault;
			else
				sRet = kvElem.Value;

			return sRet;
		}

        public void SetConfig(string sKey, string sVal)
		{
			try
			{
				if ( m_cfgApp.AppSettings.Settings[sKey] != null )
				{
					m_cfgApp.AppSettings.Settings.Remove(
						sKey );
				}
			}
			catch ( Exception )
			{
				//	This happens if it doesn't exist, ignore it
			}
			m_cfgApp.AppSettings.Settings.Add(
				sKey,
				sVal );

			// Save the configuration file.
			m_cfgApp.Save( ConfigurationSaveMode.Modified );

			// Force a reload of a changed section.
			ConfigurationManager.RefreshSection( "appSettings" );

			//	Check if this was the trace level
			if ( sKey == CFG_KEY_LOGLEVEL )
				SetTraceLevel( sVal );
		}
        */

		#endregion

		#region "    HomeSeer access methods  "
		public void SetHomeSeerCallback( clsHSPI objHSPI )
		{
			//	Assign locally 
			m_ifHSPI = objHSPI;
			m_ifHSApp = (hsapplication)m_ifHSPI.GetHSIface();
		}

		public void EnableHomeSeerAccess()
        {
            //	Log the change
            TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::EnableHomeSeerAccess: enabling homeseer interfaces");


            //	First, go out and enable callbacks on config changes from HS, so we can keep our 
            //	object's names in synch
            int nEvent = HomeSeer.EV_TYPE_CONFIG_CHANGE;
            object objMaster = (object)this;
            ifHSApp.RegisterEventCB(ref nEvent, ref objMaster);

            AttachHomeseerMasterDevice();

            //foreach (clsPhoneDevice objPhone in m_objPhoneList)
            //{
            //    if (objPhone.Enabled)
            //        objPhone.EnableHomeSeerAccess();
            //}
        }

		public void DisableHomeSeerAccess()
		{
            //	Log the change
            TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::DisableHomeSeerAccess: disabling homeseer interfaces");

            //foreach (clsPhoneDevice objPhone in m_objPhoneList)
            //{
            //    if (objPhone.Enabled)
            //        objPhone.DisableHomeSeerAccess();
            //}

            foreach (clsPhoneDevice objPhone in m_objPhoneList)
            {
                //DeletePhone(objPhone.Phone);
            }

            //DetachDevice();

            //	Reset the used device codes
			ResetUsedDevCodes();
		}

        public int GetNextFreeDevCode()
        {
            int i = 1;
            bool bTemp = false;

            //	Find one that is free
            for (; i < m_bUsedDevCodes.GetUpperBound(0); i++)
            {
                //	Attempt to get the value
                bTemp = m_bUsedDevCodes[i];
                if (bTemp == false) // lock only if this code is available
                {
                    lock (m_bUsedDevCodes)
                    {
                        bTemp = m_bUsedDevCodes[i];
                        if (bTemp == false) // double check that code still available
                        {
                            //	Reserve this dev code
                            m_bUsedDevCodes[i] = true;
                            break;
                        }
                    }
                }
            }

            LogInformation("clsIPPhoneXMLApp::GetNextFreeDevCode: Returning " + i.ToString());

            if (i > IPPX_MAXIMUM_DEVCODE)
            {
                TraceEvent(clsIPPhoneXMLApp.TraceEventType.Critical, "clsIPPhoneXMLApp::GetnextFreeDevCode: Too many devices");
            }

            return i;
        }

        public int GetLastFreeDevCode()
        {
            int i = m_bUsedDevCodes.GetUpperBound(0);
            bool bTemp = false;

            //	Find one that is free from the top down
            for (; i >= 0; i--)
            {
                //	Attempt to get the value
                bTemp = m_bUsedDevCodes[i];
                if (bTemp == false)
                {
                    lock (m_bUsedDevCodes)
                    {
                        bTemp = m_bUsedDevCodes[i];
                        if (bTemp == false) // double check that code still available
                        {
                            //	Reserve this dev code
                            m_bUsedDevCodes[i] = true;
                            break;
                        }
                    }
                }
            }

            LogInformation("clsIPPhoneXMLApp::GetLastFreeDevCode: Returning " + i.ToString());

            return i;
        }

        public void SetUsedDevCode(int nCode)
		{
			LogInformation("clsIPPhoneXMLApp::SetUsedDevCode: Setting used code of " + nCode.ToString() );

			//	Set this code in our list
            if (nCode <= IPPX_MAXIMUM_DEVCODE)
                lock (m_bUsedDevCodes)
                {
                    m_bUsedDevCodes[nCode] = true;
                }
		}

		public void FreeDevCode( int nCode )
		{
            LogInformation("clsIPPhoneXMLApp::FreeDevCode: Freeing used code of " + nCode.ToString());

            //	Remove this code from our list
            if (nCode <= IPPX_MAXIMUM_DEVCODE)
                lock (m_bUsedDevCodes)
                {
                    m_bUsedDevCodes[nCode] = false;
                }
        }

        public HomeSeer.UserRight GetUserRight(string sUser)
        {
            string[] UserPairs = null;
            SortedList HSUsers = new SortedList();


            try
            {
                string sAllUsers = ifHSApp.GetUsers();
                UserPairs = sAllUsers.Split(',');
            }
            catch (Exception ex)
            {
                TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsIPPhoneXMLApp::GetUserRight: exception " + ex.ToString());
                return HomeSeer.UserRight.User_Invalid;
            }

            try
            {
                HSUsers.Clear();
                for (int idx = 0; idx <= UserPairs.GetUpperBound(0); idx++)
                {
                    string sTemp = UserPairs[idx];
                    string[] User = sTemp.Split('|');
                    sTemp = User[0].Trim().ToUpper();
                    int iRight = Convert.ToInt32(User[1].Trim());
                    HomeSeer.HSUser HSU = new HomeSeer.HSUser();
                    HSU.UserName = sTemp;
                    HSU.Rights = (HomeSeer.UserRight)iRight;
                    try
                    {
                        HSUsers.Add(sTemp, HSU);
                    }
                    catch (Exception ex)
                    {
                        TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsIPPhoneXMLApp::GetUserRight: exception processing HomeSeer users: " + ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsIPPhoneXMLApp::GetUserRight: exception processing HomeSeer users: " + ex.ToString() );
            }

            foreach (DictionaryEntry DE in HSUsers)
            {
                HomeSeer.HSUser HSU = (HomeSeer.HSUser)DE.Value;
                if (HSU.UserName == sUser.Trim().ToUpper())
                {
                    return HSU.Rights;
                }
            }

            return HomeSeer.UserRight.User_Invalid;
        }

		#endregion

        #region "  Message Processing Methods  "

        //public void ProcessZoneManagerMessage(int iUnitNumber,int iZoneManager)
        //{
        //    if (iZoneManager > 0)
        //        m_objPhoneList[iUnitNumber].IsZoneManager = true;

        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingZoneManagerMessage zone manager: " + iZoneManager);
        //}


        //public void ProcessRoomTempMessage(int iUnitNumber,int iZoneNumber, int iTemperature, bool bRoomSensorFault, bool bRoomDegreeCelsius)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber,iZoneNumber)) != null)
        //    {
        //        zone.CurrentTemp = iTemperature;
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingRoomTempMessage for zone: " + iZoneNumber);
        //}

        //public void ProcessRoomHumidityMessage(int iUnitNumber,int iZoneNumber, int iRoomHumidity)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber,iZoneNumber)) != null)
        //    {
        //        zone.CurrentHumidity = iRoomHumidity;
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingRoomHumidityMessage for zone: " + iZoneNumber);
        //}
        
        
        //public void ProcessOutdoorTempMessage(int iUnitNumber,int iZoneNumber, int iOutdoorTemperature)
        //{
        //    float fOutdoorTemperatureC = ((float)(iOutdoorTemperature)) / (float)100;
        //    float fOutdoorTemperatureF = (fOutdoorTemperatureC * ((float)1.8)) + (float)32;


        //    foreach (clsPhoneDevice zone in m_objThermostatList)
        //    {
        //        zone.OutdoorTemp = fOutdoorTemperatureF;
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingOutdoorTempMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessSetPointMessage(int iUnitNumber,int iZoneNumber, int iHeatSetPoint, int iHoldStatus, int iCoolSetPoint, int iUnknown_5, int iRecovery, int iUnknown_7)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber,iZoneNumber)) != null)
        //    {
        //        zone.CoolSetPoint = ConvertTemperatureSetPoint(iCoolSetPoint);
        //        zone.HeatSetPoint = ConvertTemperatureSetPoint(iHeatSetPoint);
        //        switch (iHoldStatus)
        //        {
        //            case 0x00:
        //                zone.HoldStatus = clsPhoneDevice.HoldStatusValues.Program;
        //                break;
        //            case 0x01:
        //                zone.HoldStatus = clsPhoneDevice.HoldStatusValues.Temporary;
        //                break;
        //            case 0x02:
        //                zone.HoldStatus = clsPhoneDevice.HoldStatusValues.Hold;
        //                break;
        //            default:
        //                zone.HoldStatus = clsPhoneDevice.HoldStatusValues.Uninitialized;
        //                TraceEvent(clsIPPhoneXMLApp.TraceEventType.Critical, "clsIPPhoneXMLApp::ProcessSetPointMessage: unexpected value received for hold status: " + iHoldStatus);
        //                break;
        //        }
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingSetPointMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessTimeMessage(int iUnitNumber,int iZoneNumber, int iDayOfWeek, int iMonth, int iDay, int iYear, int iHours, int iMinutes, int iSeconds)
        //{
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingTimeMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessErrorMessage(int iUnitNumber,int iZoneNumber, int iUnknown_0, int iUnknown_1, int iErrorNumber, int iUnknown_3, int iUnknown_4, int iUnknown_5)
        //{
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingErrorMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessSystemSwitchMessage(int iUnitNumber, int iZoneNumber, int iSystemSwitch, int iAutoCurrentMode, int iExtraModeByte, int iAllowedModes)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber, iZoneNumber)) != null)
        //    {
        //        zone.SystemSwitch = (clsPhoneDevice.SystemSwitchValues)(iSystemSwitch);
        //        zone.AutoCurrentMode = (clsPhoneDevice.AutoModeValues)(iAutoCurrentMode);
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingSystemSwitchMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessSystemStateMessage(int iUnitNumber, int iZoneNumber, int iUnknown_0, int iUnknown_1, int iSystemState, int iStageOneState, int iStageTwoState, int iStageThreeState, int iStageFourState)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber, iZoneNumber)) != null)
        //    {
        //        switch (iSystemState)
        //        {
        //            case 0x10:
        //                phone.SystemState = clsPhoneDevice.SystemStateValues.HeatModeInactive;
        //                phone.SystemStateActivity = clsPhoneDevice.StateActivityValues.Off;
        //                break;
        //            case 0x11:
        //                phone.SystemState = clsPhoneDevice.SystemStateValues.HeatModeActive;
        //                phone.SystemStateActivity = clsPhoneDevice.StateActivityValues.Heat;
        //                break;
        //            case 0x20:
        //                phone.SystemState = clsPhoneDevice.SystemStateValues.CoolModeInactive;
        //                phone.SystemStateActivity = clsPhoneDevice.StateActivityValues.Off;
        //                break;
        //            case 0x21:
        //                phone.SystemState = clsPhoneDevice.SystemStateValues.CoolModeActive;
        //                phone.SystemStateActivity = clsPhoneDevice.StateActivityValues.Cool;
        //                break;
        //            default:
        //                phone.SystemState = clsPhoneDevice.SystemStateValues.Uninitialized;
        //                phone.SystemStateActivity = clsPhoneDevice.StateActivityValues.Uninitialized;
        //                TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsIPPhoneXMLApp::ProcessSystemStateMessage: unexpected value received for system state: " + iSystemState);
        //                break;
        //        }
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingSystemStateMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessEquipmentFaultMessage(int iUnitNumber, int iZoneNumber, int iUnknown_0, int iUnknown_1, int iUnknown_2, int iUnknown_3, int iUnknown_4)
        //{
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingEquipmentFaultMessage for phone: " + iZoneNumber);
        //}
        //public void ProcessBlowerFanSpeedMessage(int iUnitNumber, int iBlowerFanSpeed, int iUnknown_1, int iUnknown_2, int iUnknown_3)
        //{
        //    foreach (clsPhoneDevice phone in m_objThermostatList)
        //    {
        //        if (phone.Unit == iUnitNumber)
        //        {
        //            switch (iBlowerFanSpeed)
        //            {
        //                case 0x00:
        //                    phone.BlowerFanStatus = clsPhoneDevice.BlowerFanValues.Off;
        //                    break;
        //                case 0x64:
        //                    phone.BlowerFanStatus = clsPhoneDevice.BlowerFanValues.Slow;
        //                    break;
        //                case 0xC8:
        //                    phone.BlowerFanStatus = clsPhoneDevice.BlowerFanValues.Fast;
        //                    break;
        //                default:
        //                    phone.BlowerFanStatus = clsPhoneDevice.BlowerFanValues.Uninitialized;
        //                    TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsIPPhoneXMLApp::ProcessBlowerFanSpeedMessage: unexpected value received for fan speed: " + iBlowerFanSpeed);
        //                    break;
        //            }
        //            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessBlowerFanSpeedMessage for unit: " + phone.Unit + " phone: " + phone.Zone);
        //        }
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingBlowerFanSpeedMessage");
        //}
        //public void ProcessAuxHeatStatusMessage(int iUnitNumber, int iAuxHeatStatus, int iUnknown_1, int iUnknown_2, int iUnknown_3)
        //{
        //    foreach (clsPhoneDevice phone in m_objThermostatList)
        //    {
        //        if (phone.Unit == iUnitNumber)
        //        {
        //            switch (iAuxHeatStatus)
        //            {
        //                case 0x00:
        //                    zone.AuxHeatStatus = clsPhoneDevice.AuxHeatStatusValues.Off;
        //                    break;
        //                case 0x64:
        //                    zone.AuxHeatStatus = clsPhoneDevice.AuxHeatStatusValues.StageOne;
        //                    break;
        //                case 0xC8:
        //                    zone.AuxHeatStatus = clsPhoneDevice.AuxHeatStatusValues.StageTwo;
        //                    break;
        //                default:
        //                    zone.AuxHeatStatus = clsPhoneDevice.AuxHeatStatusValues.Uninitialized;
        //                    TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsIPPhoneXMLApp::ProcessAuxHeatStatusMessage: unexpected value received for aux heat status: " + iAuxHeatStatus);
        //                    break;
        //            }
        //            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessAuxHeatStatusMessage for unit: " + zone.Unit + " zone: " + zone.Zone);
        //        }
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingAuxHeatStatusMessage");
        //}
        //public void ProcessCoolingHeatPumpStatusMessage(int iUnitNumber, int iCoolingHeatPumpState, int iUnknown_1, int iUnknown_2, int iUnknown_3)
        //{
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingCoolingHeatPumpMessage");
        //}
        //public void ProcessHeatingHeatPumpStatusMessage(int iUnitNumber, int iHeatingHeatPumpState, int iUnknown_1, int iUnknown_2, int iUnknown_3)
        //{
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingHeatingHeatPumpMessage");
        //}
        //public void ProcessCirculateFanMessage(int iUnitNumber, int iZoneNumber, int iUnknown_0, int iCirculateFanStatus)
        //{
        //    if (iZoneNumber == 0)
        //    {
        //        foreach (clsPhoneDevice zone in m_objThermostatList)
        //        {
        //            if (zone.Unit == iUnitNumber)
        //            {
        //                switch (iCirculateFanStatus)
        //                {
        //                    case 0x00:
        //                        zone.CirculateFanStatus = clsPhoneDevice.CirculateFanValues.Off;
        //                        break;
        //                    case 0xC8:
        //                        zone.CirculateFanStatus = clsPhoneDevice.CirculateFanValues.On;
        //                        break;
        //                    default:
        //                        zone.CirculateFanStatus = clsPhoneDevice.CirculateFanValues.Uninitialized;
        //                        TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsIPPhoneXMLApp::ProcessSystemStateMessage: unexpected value received for fan state: " + iCirculateFanStatus);
        //                        break;
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        clsPhoneDevice zone;

        //        //	See if we can find it in our zone list
        //        if ((zone = GetPhone(iUnitNumber, iZoneNumber)) != null)
        //        {
        //            switch (iCirculateFanStatus)
        //            {
        //                case 0x00:
        //                    zone.CirculateFanStatus = clsPhoneDevice.CirculateFanValues.Off;
        //                    break;
        //                case 0xC8:
        //                    zone.CirculateFanStatus = clsPhoneDevice.CirculateFanValues.On;
        //                    break;
        //                default:
        //                    zone.CirculateFanStatus = clsPhoneDevice.CirculateFanValues.Uninitialized;
        //                    TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsIPPhoneXMLApp::ProcessSystemStateMessage: unexpected value received for fan state: " + iCirculateFanStatus);
        //                    break;
        //            }
        //        }
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingCirculateFanMessage for zone: " + iZoneNumber + " value " + iCirculateFanStatus);
        //}
        //public void ProcessDehumidifierStateMessage(int iUnitNumber,int iZoneNumber, int iDehumidifierMode, int iExternalDehumidifierState)
        //{
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingDehumidifierStateMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessHumidifierStateMessage(int iUnitNumber,int iZoneNumber, int iUnknown_0, int iHumidifierState)
        //{
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingHumidifierStateMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessExternalVentilationStateMessage(int iUnitNumber,int iZoneNumber, int iUnknown_0, int iExternalVentilationState)
        //{
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingExternalVentilationStateMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessFanSwitchMessage(int iUnitNumber,int iZoneNumber, int iFanModeOne, int iFanModeTwo)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber, iZoneNumber)) != null)
        //    {
        //        if (iFanModeOne == 0 && iFanModeTwo == 0x20)
        //            zone.FanSwitch = clsPhoneDevice.FanSwitchValues.AutoNormal;
        //        else if (iFanModeOne == 0 && iFanModeTwo == 0xA0)
        //            zone.FanSwitch = clsPhoneDevice.FanSwitchValues.AutoCirculate;
        //        else if (iFanModeOne == 0xC8 && iFanModeTwo == 0x20)
        //            zone.FanSwitch = clsPhoneDevice.FanSwitchValues.OnNormal;
        //        else if (iFanModeOne == 0xC8 && iFanModeTwo == 0xA0)
        //            zone.FanSwitch = clsPhoneDevice.FanSwitchValues.OnCirculate;
        //        else
        //            zone.FanSwitch = clsPhoneDevice.FanSwitchValues.Uninitialized;
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingFanModeMessage for zone: " + iZoneNumber);
        //}

        //public void ProcessDehumidifierSetPointMessage(int iUnitNumber,int iZoneNumber, int iDehumidifySetPoint, int iDehumidifyUpperLimit, int iDehumidifyLowerLimit)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber, iZoneNumber)) != null)
        //    {
        //        zone.DehumiditySetpoint = iDehumidifySetPoint / 2;
        //        zone.MaxDehumiditySetpoint = iDehumidifyUpperLimit / 2;
        //        zone.MinDehumiditySetpoint = iDehumidifyLowerLimit / 2;
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingDehumidifierSetPointMessage for zone: " + iZoneNumber);
        //}
        //public void ProcessHumidifierSetPointMessage(int iUnitNumber,int iZoneNumber, int iHumidifySetPoint, int iHumidifyUpperLimit, int iHumidifyLowerLimit)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber, iZoneNumber)) != null)
        //    {
        //        zone.HumiditySetpoint = iHumidifySetPoint / 2;
        //        zone.MaxHumiditySetpoint = iHumidifyUpperLimit / 2;
        //        zone.MinHumiditySetpoint = iHumidifyLowerLimit / 2;
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingHumidifierSetPointMessage for zone: " + iZoneNumber);
        //}

        //public void ProcessScheduleMessage(int iUnitNumber,int iZoneNumber, int iScheduleDay, int iSchedulePeriod, int iScheduleTime, int iHeatSetPoint, int iCoolSetPoint, int iFanMode)
        //{
        //    clsPhoneDevice zone;

        //    //	See if we can find it in our zone list
        //    if ((zone = GetPhone(iUnitNumber,iZoneNumber)) != null)
        //    {
        //        float fCoolSetPoint = ((((float)(iCoolSetPoint)) / (float)100) * ((float)1.8)) + (float)32;
        //        float fHeatSetPoint = ((((float)(iHeatSetPoint)) / (float)100) * ((float)1.8)) + (float)32;
        //        zone.SetSchedule(iScheduleDay, iSchedulePeriod, iScheduleTime, fHeatSetPoint, fCoolSetPoint, iFanMode);
        //    }
        //    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingScheduleMessage for zone: " + iZoneNumber);
        //}

        //public void ProcessAirFilterMessage(int iUnitNumber,int iZoneNumber, int iRemainingFilterTime, int iTotalFilterTime)
        //{
        //    if (iZoneNumber == 0)
        //    {
        //        foreach (clsPhoneDevice zone in m_objThermostatList)
        //        {
        //            if (zone.Unit == iUnitNumber)
        //            {
        //                zone.RemainingFilterTime = iRemainingFilterTime;
        //                clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingAirFilterMessage for unti: " + zone.Unit + " zone: " + zone.Zone);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        clsPhoneDevice zone;

        //        //	See if we can find it in our zone list
        //        if ((zone = GetPhone(iUnitNumber, iZoneNumber)) != null)
        //        {
        //            zone.RemainingFilterTime = iRemainingFilterTime;
        //            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessingAirFilterMessage for zone: " + iZoneNumber);
        //        }
        //    }
        //}


        #endregion

        #endregion
        
        #region "  Private Methods  "
        #region "    Initialization and cleanup  "
        /* Remove this non-HS configuration code after validated not needed
        private void InitConfiguration()
		{
			string					sCfgLoc;
			ExeConfigurationFileMap	configFile;

			//	Set the location for the config file
            sCfgLoc = m_ifHSApp.GetAppPath() + "\\"+ CFG_FILE;
			configFile = new ExeConfigurationFileMap();
			configFile.ExeConfigFilename = sCfgLoc;
			try
			{
				m_cfgApp = ConfigurationManager.OpenMappedExeConfiguration(configFile, ConfigurationUserLevel.None );

                m_iMsgDelay = Convert.ToInt32(GetConfig(CFG_KEY_MSGDELAY, "1000"));
                m_iMsgTimeOut = Convert.ToInt32(GetConfig(CFG_KEY_MSGTIMEOUT, "2000"));
                m_iMsgWaitAck = Convert.ToInt32(GetConfig(CFG_KEY_MSGWAITACK, "1000"));
            }
			catch ( Exception ex )
			{
				Debug.WriteLine( "clsIPPhoneXMLApp::InitConfiguration : Exception " +
					ex.ToString() );
			}
        }
        */

        //private void InitUnits()
        //{
        //    int Count = Convert.ToInt32(GetConfig(CFG_KEY_MAXUNITS, "1"));

        //    for (int i = 0; i < Count; i++)
        //    {
        //        try
        //        {

        //            string portname = GetConfig(CFG_KEY_UNITPORT + i.ToString("0"), "NOTFOUND");
        //            TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::InitUnits: " + CFG_KEY_UNITPORT + i.ToString("0") + " returned portname: " + portname);
        //            if (portname != "NOTFOUND")
        //            {
        //                clsPhoneDevice objPhone = new clsPhoneDevice();
        //                objPhone.UnitNumber = i;
        //                objPhone.Port = portname;
        //                objPhone.Enabled = true;
        //                m_objPhoneList.Add(objPhone);
        //                objPhone.Initialize();
        //                TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::InitUnits: " + objPhone.Name + " number: " + objPhone.UnitNumber + " on port " + objPhone.Port);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            //	If we get an exception, that is bad, so let everyone know
        //            TraceEvent(clsIPPhoneXMLApp.TraceEventType.Critical, "clsIPPhoneXMLApp::InitUnits: Received exception: " + ex.ToString());
        //        }
        //    }


        //}


		private void InitTrace()
		{
            //	Create the new TraceSource object
            //m_trcApp = new TraceSource(PLUGIN_IN_NAME_SHORT);
			//m_trcApp.Switch.Level = SourceLevels.Verbose;

			//	Load configuration for logging level, and initialize logging mechanism
            string cfg_ipaddr = ifHSApp.GetINISetting("global", CFG_KEY_LOGLEVEL, CFG_LOGLEVEL_VERBOSE, CFG_FILENAME);
            SetTraceLevel(cfg_ipaddr);
		}

        private void CleanupPhones()
        {

            foreach (clsPhoneDevice objPhone in m_objPhoneList)
            {
                try
                {
                    //objPhone.Cleanup();
                }
                catch (Exception ex)
                {
                    //    If we get an exception just trace it for diagnostic purposes
                    TraceEvent(clsIPPhoneXMLApp.TraceEventType.Warning, "clsIPPhoneXMLApp::CleanupPhones: Received exception: " + ex.ToString());
                }
            }
            m_objPhoneList.Clear();
        }


		#endregion

		#region "    HomeSeer access methods  "
		private void ResetUsedDevCodes()
		{
            lock (m_bUsedDevCodes)
            {
                //	Clear the list
                m_bUsedDevCodes = new bool[IPPX_MAXIMUM_DEVCODE + 1];
            }
		}

        private bool CreateHomeseerMasterDevice()
        {
            DeviceClass dev;

            //  Create the device
            dev = ifHSApp.NewDeviceEx(IPPX_MASTER_NAME);
            SetHomeseerMasterDeviceAttributes(dev);
            //	Finally, tell the zone what it's dev code is
            AttachDevice(dev);

            clsIPPhoneXMLApp.LogInformation("clsPhoneDevice::CreateHomeseerMasterDevice: Created IPPhoneXML Master Device at device code " + dev.hc + dev.dc);

            return true;
        }



        private void DeleteHomeseerMasterDevice()
        {

            //	remove the unit from HS and the dev code from IPPhoneXMLApp
            if (m_bDeviceAttached == true)
            {
                int nRef = ifHSApp.GetDeviceRef(HouseCode + DevCode);
                clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsIPPhoneXMLApp::DeleteHomeseerMasterDevice: Deleting device (" +
                    DevCode + ":" +
                    Name + ")");
                DetachDevice();
                ifHSApp.DeleteDevice(nRef);
            }
        }


        private void SetHomeseerMasterDeviceAttributes(DeviceClass dev)
        {
            //  set all the relevant information
            dev.hc = Convert.ToString(Convert.ToChar(m_ifHSPI.GetNextFreeIOCode()));
            dev.dc = Convert.ToString(GetLastFreeDevCode());
            dev.@interface = clsIPPhoneXMLApp.PLUGIN_IN_NAME_SHORT;
            dev.misc = HomeSeer.MISC_STATUS_ONLY;
            dev.dev_type_string = IPPX_MASTER_TYPE;
            dev.iotype = HomeSeer.IOTYPE_CONTROL;
            dev.iomisc = IPPX_MASTER_MAGIC;
            dev.values =
                "Uninitialized" + Convert.ToChar(2) + Convert.ToString((int)Status.UNKNOWN) + Convert.ToChar(1) +
                "Connected" + Convert.ToChar(2) + Convert.ToString((int)Status.CONNECTED) + Convert.ToChar(1) +
                "Fault" + Convert.ToChar(2) + Convert.ToString((int)Status.EQUIPMENT_FAULT);
        }

        private DeviceClass FindHomeseerMasterDevice()
        {
            clsDeviceEnumeration de;
            DeviceClass dev;

            //  Enumerate through all the devices looking for one of mine
            de = (clsDeviceEnumeration)ifHSApp.GetDeviceEnumerator();
            while (!de.Finished)
            {
                dev = (DeviceClass)de.GetNext();
                if ((dev.dev_type_string == IPPX_MASTER_TYPE) && (dev.iomisc == IPPX_MASTER_MAGIC))
                {
                    clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsIPPhoneXMLApp::FindHomeseerMasterDevice: Found Device (" + 
                       dev.location + ":" +
                       dev.Name + ")");
                    return dev;
                }
            }
            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Warning, "clsIPPhoneXMLApp::FindHomeseerMasterDevice: Master Device Not Found");
            return null;
        }

		#endregion

		#region "    Tracing and Diagnostics  "
        private void WriteHomeseerLog(clsIPPhoneXMLApp.TraceEventType eType, string szMessage)
        {
            if (ifHSApp != null)
                ifHSApp.WriteLog(PLUGIN_IN_NAME_SHORT,eType.ToString() + ": " + szMessage);
        }

        private void InternalTraceEvent(clsIPPhoneXMLApp.TraceEventType eType, string sMessage)
        {
            //	Send this to our TraceSource if it is valid
            //if (m_trcApp != null)
            //    m_trcApp.TraceEvent((System.Diagnostics.TraceEventType)eType, 0, sMessage);
            if (eType <= m_eTraceLevel)
                WriteHomeseerLog(eType, sMessage);
        }

        private void InternalLogInformation(string sMessage)
        {
            //	Send this to our TraceSource if it is valid
            //if (m_trcApp != null)
            //    m_trcApp.TraceInformation(sMessage);
            WriteHomeseerLog(clsIPPhoneXMLApp.TraceEventType.Information, sMessage);
        }
        
        #endregion

        #region "    Phone Management Methods  "

        /*
        private void DeletePhone(int nNumber)
        {
            clsPhoneDevice objPhone;

            //	Get the phone
            objPhone = GetPhone(nNumber);

            //	Remove the Phone from the list
            m_objPhoneList.Remove(objPhone);

            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsIPPhoneXMLApp::DeletePhone: Deleting Phone (" +
                nNumber.ToString() + ":" +
                objPhone.Name + ")");

            //	Finally, remove the Phone and dev code from IPPhoneXMLApp
            //if (objPhone.DeviceAttached == true)
            //{
            //    objPhone.DetachDevice();
            //}
        }
        */

        public clsPhoneDevice CreatePhone(string sDevName)
        {
            clsPhoneDevice objPhone;

            objPhone = new clsPhoneDevice();
            objPhone.Phone = sDevName;
            objPhone.PhoneDeviceNum = NumberOfPhones;
            objPhone.AttachHomeseerPhoneDevice();

            //	Add the Phone from the list
            m_objPhoneList.Add(objPhone);

            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "CreatePhone(): Creating Phone (" +
                sDevName + ":" +
                objPhone.Name + ")");

            return objPhone;
        }

        public clsIconDevice CreateIcon(string sDevName)
        {
            clsIconDevice objIcon;

            objIcon = new clsIconDevice();
            objIcon.Icon = sDevName;
            objIcon.IconDeviceNum = NumberOfPhones;
            objIcon.AttachHomeseerIconDevice();

            //	Add the Phone from the list
            m_objIconList.Add(objIcon);

            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "CreateIcon(): Creating Icon (" +
                sDevName + ":" +
                objIcon.Name + ")");

            return objIcon;
        }
        #endregion

        private float ConvertTemperatureSetPoint(int iSetPoint)
        {
            return ((((float)(iSetPoint)) / (float)100) * ((float)1.8)) + (float)32;
        }

        private int ConvertTemperatureSetPoint(float fSetPoint)
        {
            return Convert.ToInt32( (fSetPoint - ((float)32)) / ((float)1.8)) * 100;
        }

        //public bool ProcessPeriodicEvent(object sender, PeriodicListEventArgs<string> args)
        //{
        //    TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsIPPhoneXMLApp::ProcessPeriodicEvent: processing a periodic event: " + args.Work);
        //    return false;
        //}

        #endregion
    }
}
