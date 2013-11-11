using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace HSPI_IPPHONEXML
{
    class clsHSWeb
    {
        //	Public members required by HomeSeer
		public string	link;
		public string	linktext;
		public string	page_title;
        private clsIPPhoneXMLApp                m_objApp = clsIPPhoneXMLApp.GetInstance();

		public clsHSWeb()
		{
			link =			"ipphonexml_config";
			linktext =		"IPPhoneXML Config";
			page_title =	"IP Phone XML Interface Configuration";
		}
                
		public string GenPage(ref string lnk)
		{
			StringBuilder	p = new StringBuilder();

            p.Append(GenLinksMenu());

            if (lnk.Contains("page=1") == true)
            {
                p.Append(BuildStatusPage());
            }
            else if (lnk.Contains("page=2") == true)
            {
                p.Append(BuildSetupPage());
            }
            else if (lnk.Contains("page=3") == true)
            {
                p.Append(BuildDevicesPage());
            }
            else if (lnk.Contains("page=4") == true)
            {
                p.Append(BuildDisplayPage());
            }
            else
            {
                p.Append(BuildStatusPage());
            }
			return p.ToString();
		}
        public string BuildStatusPage()
        {
            StringBuilder p = new StringBuilder();
            
            p.Append("<form method=\"post\" s=\"form1\">");

            // Build the table that shows the configuration of each thermostat and provides controls to operate the stat
            // The items and controls displayed are determined by what options are set in the status device object

            p.Append("<table border=\"1\" cellspacing = \"0\" cellpadding = \"5\">\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=\"18\">IP&nbsp;Phone&nbsp;Status</td></tr>");
            p.Append("<td class=\"tablecolumn\">Device</td>\n");
            p.Append("<td class=\"tablecolumn\">Homeseer<br>Device</td>\n");
            p.Append("<td class=\"tablecolumn\">Description</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Model</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Extensions</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>IP&nbsp;Address</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Status</td>\n");
            p.Append("</tr>");

            // Let each phone object build its own row in the table
            foreach (clsPhoneDevice phone in m_objApp.Phones)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.BuildStatusPage: calling clsPhoneDevice.BuildPhoneString for phone " + phone.Phone);
                p.Append(phone.BuildPhoneString());
            }

            p.Append("</table>");

            // Configure the hidden data values

            p.Append("<input type=\"hidden\" s=\"ref_page\" value=\"" + link + "\">\n");
            p.Append("<input type=\"hidden\" s=\"special_info\" value=\"3\">\n");
            p.Append("<input type=\"hidden\" s=\"action\" value=\"\">\n");
            p.Append("<input type=\"hidden\" s=\"Thermostat\" value=\"\">\n");
            p.Append("</form>\n");

            // Functions used by the web page to add, delete and update thermostats

            // Script
            p.Append("<script language=\"JavaScript\">\n");
            p.Append("function Action(thermo, doaction) {\n");
            p.Append("document.form1.action.value = doaction;\n");
            p.Append("document.form1.Thermostat.value = thermo;\n");
            p.Append("document.form1.submit();\n");
            p.Append("}\n");
            p.Append("</script>\n");

            return p.ToString();
        }
        public string BuildSetupPage()
        {
            StringBuilder p = new StringBuilder();
            p.Append("<form method=\"post\" s=\"form1\">");

            // Get configuration data from HS
            string cfg_loglevel = m_objApp.ifHSApp.GetINISetting("global", clsIPPhoneXMLApp.CFG_KEY_LOGLEVEL, clsIPPhoneXMLApp.CFG_LOGLEVEL_VERBOSE, clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_sTimeFormat = m_objApp.ifHSApp.GetINISetting("global", "TimeFormat", "0", clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_sDateFormat = m_objApp.ifHSApp.GetINISetting("global", "DateFormat", "0", clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_hosttype = m_objApp.ifHSApp.GetINISetting("phonesystem0", "hosttype", "", "hspi_ipphonexml.ini");
            string cfg_ipaddr = m_objApp.ifHSApp.GetINISetting("phonesystem0", "ipaddr", "", "hspi_ipphonexml.ini");
            string cfg_username = m_objApp.ifHSApp.GetINISetting("phonesystem0", "username", "", "hspi_ipphonexml.ini");
            string cfg_password = m_objApp.ifHSApp.GetINISetting("phonesystem0", "password", "", "hspi_ipphonexml.ini");

            // Get Weather Configurations
            string cfg_curtempcode = m_objApp.ifHSApp.GetINISetting("weather0", "curtempcode", "", "hspi_ipphonexml.ini");
            string cfg_curcondcode = m_objApp.ifHSApp.GetINISetting("weather0", "curcondcode", "", "hspi_ipphonexml.ini");
            string cfg_curhumidcode = m_objApp.ifHSApp.GetINISetting("weather0", "curhumidcode", "", "hspi_ipphonexml.ini");

            // Retrieve list of plugins
            Object plugins = m_objApp.ifHSApp.GetPlugins();

            // Retrieve DateTime value for Now
            DateTime dt = DateTime.Now;
            
            // If no units exist, provide a button to add a unit and then return
            /*
            if (m_objApp.NumberOfUnits < 1)
            {
                p.Append("<P>\n<table cellSpacing=\"0\" cellPadding=\"0\" width=\"0%\" border=\"0\">\n<tr>");
                p.Append("<td align=\"center\" width=\"50%\" rowSpan=\"1\"><font color=\"red\">No HVAC units defined</font><br>&nbsp;</td>\n");
                p.Append("</tr><tr>\n");
                p.Append("<td align=\"center\">\n");
                p.Append("<input class=\"formbutton\" id=\"AddUnit\" onclick=\"Action('0', 'AddUnit')\" type=\"button\" value=\"Add Hvac Unit\" s=\"AddUnit\">\n &nbsp;&nbsp; \n");
                p.Append("</td></tr>\n");
                p.Append("</table>\n</P>\n");
                p.Append("<input type=\"hidden\" s=\"Action\" value=\"\">\n");
                p.Append("<input type=\"hidden\" s=\"Unit\" value=\"\">\n");
                p.Append("<input type=\"hidden\" s=\"ref_page\" value=\"" + link + "\">");
                p.Append("</form>\n");
                p.Append("\n<script language=\"JavaScript\">\n");
                p.Append("function Action(unit, doaction) {\n");
                p.Append("document.form1.action.value = doaction;\n");
                p.Append("document.form1.Unit.value = unit;\n");
                p.Append("document.form1.submit();\n");
                p.Append("}\n");
                p.Append("</script>\n");
                return p.ToString();
            }
            */

            // Build the table that shows the configuration of each thermostat and provides controls to operate the stat
            // The items and controls displayed are determined by what options are set in the status device object

            p.Append("<table border=\"0\" cellspacing = \"0\" cellpadding = \"4\">\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=\"2\">System Setup</td></tr>");

            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>Settings</td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">Logging Level</td>\n");
            p.Append("<td class=\"tablerowodd\"><select name=\"loglevel\">\n");
            p.Append("<option value=\"0\""+ (cfg_loglevel == "0" ? "selected" : "") +">NONE</option>");
            p.Append("<option value=\"1\""+ (cfg_loglevel == "1" ? "selected" : "") +">CRITICAL</option>");
            p.Append("<option value=\"2\""+ (cfg_loglevel == "2" ? "selected" : "") +">ERROR</option>");
            p.Append("<option value=\"3\""+ (cfg_loglevel == "3" ? "selected" : "") +">WARNING</option>");
            p.Append("<option value=\"4\""+ (cfg_loglevel == "4" ? "selected" : "") +">INFO</option>");
            p.Append("<option value=\"5\""+ (cfg_loglevel == "5" ? "selected" : "") +">VERBOSE</option>");
            p.Append("</select></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Time Format</td>\n");
            p.Append("<td class=\"tableroweven\"><select name=\"TimeFormat\">\n");
            p.Append("<option value=\"0\"" + (cfg_sTimeFormat == "0" ? "selected" : "") + ">12 Hour</option>");
            p.Append("<option value=\"1\"" + (cfg_sTimeFormat == "1" ? "selected" : "") + ">24 Hour</option>");
            p.Append("</select></td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">Date Format:</td>\n");
            p.Append("<td class=\"tablerowodd\"><select name=\"DateFormat\">\n");
            p.Append("<option value=\"0\"" + (cfg_sTimeFormat == "0" ? "selected" : "") + ">" + dt.ToString("dddd") + ", " + dt.ToString("MMMM") + " " + dt.ToString("%d") + "</option>");
            p.Append("</select></td></tr>\n");

            /*
            p.Append("<tr><td class=\"tablerowodd\">Dummy Option 2</td>\n");
            p.Append("<td class=\"tablerowodd\"><input type=\"checkbox\"></td></tr>\n");
            */

            // AXL Configuration
            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>AXL Configuration</td></tr>\n");

            p.Append("<td class=\"tablerowodd\">Host Type</td>\n");
            p.Append("<td class=\"tablerowodd\"><select name=\"hosttype\">\n");
            p.Append("<option value=\"CME\"" + (cfg_hosttype == "CME" ? "selected" : "") + ">Cisco CME</option>");
            p.Append("<option value=\"UCM\"" + (cfg_hosttype == "UCM" ? "selected" : "") + ">Cisco CallManager</option>");
            p.Append("</select></td>\n");

            p.Append("<tr><td class=\"tableroweven\">IP Address</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"ipaddr\" type=\"text\" value=\"" + cfg_ipaddr + "\"></td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">Username</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"username\" type=\"text\" value=\"" + cfg_username + "\"></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Password</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"password\" type=\"password\" value=\"" + cfg_password + "\"></td></tr>\n");

            // Plugin Integration Sections
            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>Thermostat Plug-in</td></tr>\n");

            p.Append("<td class=\"tableroweven\">Thermostat Plugin</td>\n");
            p.Append("<td class=\"tableroweven\"><select name=\"thermostat-1_\">\n");
            p.Append("<option value=\"0\">HomeSeer Native</option>");
            p.Append("<option value=\"1\">Aprilaire Thermostat</option>");
            /*
            p.Append("<option value=\"3\">HAI Thermostat</option>");
            p.Append("<option value=\"4\">Proliphix</option>");
            p.Append("<option value=\"5\">RCS Serial Thermostat</option>");
            p.Append("<option value=\"6\">RCS X-10 Thermostat</option>");
            p.Append("<option value=\"7\">Z-Wave Thermostat</option>");
            */
            p.Append("</select></td></tr>\n");

            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>Weather Plug-in</td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Outside Temperature Device Code</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"temp\" type=\"text\" size=\"2\" maxlength=\"3\" value=\"" + cfg_curtempcode + "\"></td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">Conditions Device Code</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"conditions\" type=\"text\" size=\"2\" maxlength=\"3\" value=\"" + cfg_curcondcode + "\"></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Humidity Device Code</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"humidity\" type=\"text\" size=\"2\" maxlength=\"3\" value=\"" + cfg_curhumidcode + "\"></td></tr>\n");

            p.Append("</table>");

            // Let each stat object build its own row in the table
            //foreach (clsPhoneDevice ctrlr in m_objApp.Units)
            //{
            //    p.Append(ctrlr.BuildUnitPage());
            //}

            // Configure the hidden data values

            p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
            p.Append("<p><input class=\"formbutton\" type=\"submit\" value=\"Submit\" s=\"Submit\"></p>\n");
            p.Append("<input type=\"hidden\" s=\"action\" value=\"\">\n");
            p.Append("</form>\n");

            // Validate AXL connection and display result
            p.Append("<br>AXL Status: <br>\n");
            try
            {
                clsAXLAPI axlrequest = new clsAXLAPI();
                int axltest = axlrequest.GetDeviceList().Count;
                p.Append("<pre>");
                if (axltest > 0)
                    p.Append("<font color=\"green\"><b>Success! " + axltest.ToString() + " devices found</b></font>\n");
                else
                    p.Append("<font color=\"orange\"><b>Query succeeded, but no devices found. Have any phones been provisioned?</b></font>\n");
                p.Append("</pre><br>\n");
            }
            catch
            {
                p.Append("<pre><font color=\"red\"><b>Query failed! Check username and password, and that the user has sufficient privileges in the phone system</b></font>\n");
            }

            /*
            // Add controls to add a new unit or delete the last unit

            p.Append("<tr>\n");
            p.Append("<td colspan=\"5\" class=\"" + ((m_objApp.NumberOfUnits % 2) == 1 ? "tableroweven" : "tablerowodd") + "\" align=\"center\">");
            p.Append("<input class=\"formbutton\" id=\"AddUnit\" onclick=\"DoAddUnit('" + m_objApp.NumberOfUnits + "', 'AddUnit')\" type=\"button\" value=\"Add New Unit\" s=\"AddUnit\">\n &nbsp;&nbsp; \n");
            p.Append("<input class=\"formbutton\" id=\"DelUnit\" onclick=\"DoDelUnit('" + (m_objApp.NumberOfUnits - 1) + "', 'DelUnit')\" type=\"button\"value=\"Remove Unit # " + (m_objApp.NumberOfUnits - 1) + "\" s=\"DelUnit\">\n");
            p.Append("</td></tr>\n");
            p.Append("</table>");

            p.Append("<p><input class=\"formbutton\" id=\"SavUnit\" onclick=\"DoSavUnit('" + m_objApp.NumberOfUnits + "', 'SavUnit')\" type=\"button\" value=\"Save Unit Settings\" s=\"SavUnit\">\n &nbsp;&nbsp; \n");

            // Config the hidden data values

            p.Append("<input type=\"hidden\" s=\"ref_page\" value=\"" + link + "\">\n");
            p.Append("<input type=\"hidden\" s=\"Action\" value=\"\">\n");
            p.Append("<input type=\"hidden\" s=\"Unit\" value=\"\">\n");
            p.Append("</form>\n");

            // Script

            p.Append("<script language=\"JavaScript\">\n");
            p.Append("function DoAddUnit(unit, doaction) {\n");
            p.Append("  document.form1.Action.value = doaction;\n");
            p.Append("  document.form1.Unit.value = unit;\n");
            p.Append("  document.form1.submit();\n");
            p.Append("}\n\n");
            p.Append("function DoSavUnit(unit, doaction) {\n");
            p.Append("  document.form1.Action.value = doaction;\n");
            p.Append("  document.form1.Unit.value = unit;\n");
            p.Append("  document.form1.submit();\n");
            p.Append("}\n\n");
            p.Append("function DoDelUnit(unit, doaction) {\n");
            p.Append("  if (confirm(\"Are you sure you want to delete the unit - " + m_objApp.Units[m_objApp.NumberOfUnits - 1].Name + "?\")) {\n");
            p.Append("    document.form1.Action.value = doaction;\n");
            p.Append("    document.form1.Unit.value = unit;\n");
            p.Append("    document.form1.submit();\n");
            p.Append("  }\n");
            p.Append("}\n");
            p.Append("</script>\n");
            */
            return p.ToString();
        }
        public string BuildDevicesPage()
        {
            StringBuilder p = new StringBuilder();
            
            // Create Class Object for AXL Request
            clsAXLAPI axlrequest = new clsAXLAPI();
            clsPhoneDevice phonedevice = new clsPhoneDevice();

            // Get saved configuration parameters
            string cfg_username = m_objApp.ifHSApp.GetINISetting("phone", "username", "", "hspi_ipphonexml.ini");
            string cfg_password = m_objApp.ifHSApp.GetINISetting("phone", "password", "", "hspi_ipphonexml.ini");

            p.Append("<form method=\"post\" s=\"form1\">");

            // Build the table that show all registered 
            p.Append("<table border=\"1\" cellspacing = \"0\" cellpadding = \"5\">\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=\"8\">Phones found</td></tr>");
            p.Append("<td class=\"tablecolumn\" colspan=\"2\">HomeSeer</td><td class=\"tablecolumn\" colspan=\"6\">Phone System</td></tr>\n<tr>\n");
            p.Append("<td class=\"tablecolumn\" align=center><input type=\"checkbox\"></td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Name</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Device</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Description</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Type</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>IP Address</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Status</td>\n");
            p.Append("</tr>\n");

            //// Let each stat object build its own row in the table
            //foreach (clsPhoneDevice phone in m_objApp.Thermostats)
            //{
            //    p.Append(phone.BuildSchedulePage());
            //    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::BuildSchedulePage calling clsPhoneDevice::BuildSchedulePage phone " + phone.Phone);
            //}

            // Get and diplay list of all devices in phone system
            List<string> PhoneList = new List<string>();
            try
            {
                // Retreive phones from AXL interface
                PhoneList = axlrequest.GetDeviceList();

                // Initialize i for table formatting (odd /even)
                int i = 0;

                // List Phones, one per row, and check to see if they are alreaday in HS
                foreach (string device in PhoneList)
                {
                    clsAXLAPI.AXLPhone phoneDetail = axlrequest.GetDeviceDetails("devByName", device);
                    p.Append("<tr>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\"><input name=\"device" + device
                        + "\" type=\"checkbox\" value=\"" + device + "\"");
                    if (phonedevice.HomeseerPhoneDeviceExist(device))
                    {
                        p.Append("checked disabled");
                        p.Append("></td>\n");
                        p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + phonedevice.HomeseerPhoneDeviceGetName(device) + "</td>\n");
                    }
                    else
                    {
                        p.Append("></td>\n");
                        p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\"><input name=\"name" + device
                            + "\"></td>\n");
                    }
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + device + "</td>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + phoneDetail.Description + "</td>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + phoneDetail.DevType + "</td>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + phoneDetail.IPAddress + "</td>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + phoneDetail.Status + "</td>\n");
                    p.Append("</tr>");
                    i++;  // Increment i for formatting
                }
                p.Append("</table>");
            }
            catch
            {
                p.Append("<tr><td colspan=\"7\"><b><font color=\"red\">ERROR: Unable to retrieve device list from server. Check username and password, and that the user has sufficient privileges in the phone system</font></b></td></tr>\n");
                p.Append("</table>");
            }
            p.Append("<table border=\"0\" cellspacing = \"0\" cellpadding = \"4\">\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=\"2\">Device Setup</td></tr>");

            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>IP Phone Configuration</td></tr>\n");


            p.Append("<tr><td class=\"tablerowodd\">Username</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"username\" type=\"text\" value=\"" + cfg_username + "\"></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Password</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"password\" type=\"password\" value=\"" + cfg_password + "\"></td></tr>\n");

            // Configure the hidden data values
            p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
            p.Append("<input type=\"hidden\" s=\"special_info\" value=\"3\">\n");
            p.Append("<p><input class=\"formbutton\" type=\"submit\" value=\"Import Selected Devices\" s=\"Submit\"></p>\n");
            p.Append("<input type=\"hidden\" s=\"action\" value=\"\">\n");
            p.Append("</form>\n");

            // Functions used by the web page to add, delete and update thermostats
            /*
            p.Append("<script language=\"JavaScript\">\n");
            p.Append("function Action(thermo, doaction) {\n");
            p.Append("  if (doaction != \"SaveAs\") {\n");
            p.Append("      document.form1.action.value = doaction;\n");
            p.Append("      document.form1.Thermostat.value = thermo;\n");
            p.Append("      document.form1.submit();\n");
            p.Append("  } else {\n");
            p.Append("	    d2 = \"SaveFName\" + thermo;\n");
            p.Append("	    if (document.form1.elements(d2).value == \"\") {\n");
            p.Append("	        alert(\"You must specify a file s to save the schedule to.\");\n");
            p.Append("	    } else {\n");
            p.Append("	        document.form1.action.value = doaction;\n");
            p.Append("	        document.form1.Thermostat.value = thermo;\n");
            p.Append("	        document.form1.submit();\n");
            p.Append("	    }\n");
            p.Append("  }\n");
            p.Append("}\n");
            p.Append("</script>\n");
            */

            return p.ToString();
        }
        public string BuildDisplayPage()
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::BuildDisplayPage");
            // Get configuration data from HS
            string cfg_sMessageText = m_objApp.ifHSApp.GetINISetting("screen1", "MessageText", "", clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_sEventGroup = m_objApp.ifHSApp.GetINISetting("screen1", "EventGroup", "IPPhoneXML", clsIPPhoneXMLApp.CFG_FILENAME);

            // Initialze StringBuilder
            StringBuilder p = new StringBuilder();

            p.Append("<form method=\"post\" s=\"form1\">");
            p.Append("<table border=\"0\" cellspacing = \"0\" cellpadding = \"4\">\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=\"2\">System Setup</td></tr>");

            // Global Settings
            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>Global Settings</td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">Default Message:</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"MessageText\" type=\"text\" maxlength=\"30\"value=\"" + cfg_sMessageText + "\"></td></tr>\n");

            /*
            p.Append("<tr><td class=\"tablerowodd\">Dummy Option 1</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"opt1\" type=\"checkbox\"></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Dummy Option 2</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"opt2\" type=\"checkbox\"></td></tr>\n");
            */

            // Main Menu Options
            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>Configured Softkeys</td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">Climate</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"ClimateEnable\" type=\"checkbox\" disabled></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Lighting</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"LightingEnable\" type=\"checkbox\"></td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">Security</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"SecurityEnable\" type=\"checkbox\" disabled></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Weather</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"WeatherEnable\" type=\"checkbox\" disabled></td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">VoiceMail</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"VoicemailEnable\" type=\"checkbox\" disabled></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Function Event Group</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"EventGroup\" type=\"text\" maxlength=\"30\"value=\"" + cfg_sEventGroup + "\"></td></tr>\n");

            p.Append("</table>");

            // Let each stat object build its own row in the table
            //foreach (clsPhoneDevice ctrlr in m_objApp.Units)
            //{
            //    p.Append(ctrlr.BuildUnitPage());
            //}

            // Configure the hidden data values

            p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
            p.Append("<p><input class=\"formbutton\" type=\"submit\" value=\"Submit\" s=\"Submit\"></p>\n");
            p.Append("<input type=\"hidden\" s=\"action\" value=\"\">\n");
            p.Append("</form>\n");

            /* Old Code
             * 
            p.Append("<input type=\"hidden\" s=\"ref_page\" value=\"" + link + "\">\n");
            p.Append("<input type=\"hidden\" s=\"special_info\" value=\"3\">\n");
            p.Append("<input type=\"hidden\" s=\"action\" value=\"\">\n");
            p.Append("<input type=\"hidden\" s=\"Thermostat\" value=\"\">\n");
            p.Append("<P><INPUT class=\"formbutton\" type=\"submit\" value=\"Save\" s=\"Submit\"></P>\n");
            p.Append("</form>\n");
            // Script
            p.Append("<script language=\"JavaScript\">\n");
            p.Append("function OptionChecked(flag, number) {\n");
            p.Append("  d1 = \"StatDev\" + number;\n");
            p.Append("  d2 = \"StatName\" + number;\n");
            p.Append("  d3 = \"StatLoc\" + number;\n");
            p.Append("  if (flag == \"true\") {\n");
            p.Append("    document.form1.elements(d1).disabled = false;\n");
            p.Append("    document.form1.elements(d2).disabled = true;\n");
            p.Append("    document.form1.elements(d3).disabled = true;\n");
            p.Append("  } else {\n");
            p.Append("    document.form1.elements(d1).disabled = true;\n");
            p.Append("    document.form1.elements(d2).disabled = false;\n");
            p.Append("    document.form1.elements(d3).disabled = false;\n");
            p.Append("  }\n");
            p.Append(" }\n\n");
            p.Append("function Action(thermo, doaction) {\n");
            p.Append("document.form1.action.value = doaction;\n");
            p.Append("document.form1.Thermostat.value = thermo;\n");
            p.Append("document.form1.submit();\n");
            p.Append("}\n");
            if (m_objApp.NumberOfPhones > 0)
            {
                p.Append("\nfunction DoDelThermo(thermo, doaction) {\n");
                p.Append("if (confirm(\"Are you sure you want to delete Thermostat - " + m_objApp.Thermostats[m_objApp.NumberOfPhones - 1].Name + "?\")) {\n");
                p.Append("document.form1.action.value = doaction;\n");
                p.Append("document.form1.Thermostat.value = thermo;\n");
                p.Append("document.form1.submit();\n");
                p.Append("}\n");
            }
            p.Append("}\n");
            p.Append("</script>\n");
            * 
            */
            return p.ToString();
        }
        
        public void PagePut(ref string sFieldList)
        {
            string[] sList = sFieldList.Split('&');
            string pg;
            Dictionary<string,string> dctParams = new Dictionary<string,string>();

            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PagePut '" + sFieldList + "'");
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PagePut sList count '" + sList.GetUpperBound(0) + "'");

            foreach (string sl in sList)
            {
                string[] sListParams = sl.Split('=');
                if (!dctParams.ContainsKey(sListParams[0]))
                {
                    dctParams.Add(sListParams[0], sListParams[1]);
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PagePut adding key: '" + sListParams[0] + "' value: '" + sListParams[1] + "'");
                }
                else
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PagePut duplicate key: '" + sListParams[0] + "' value: '" + sListParams[1] + "'");
            }


            if (dctParams.TryGetValue("page", out pg) == true)
            {
                switch (pg)
                {
                    case "1":
                        PutStatusPage(dctParams);
                        break;
                    case "2":
                        PutSetupPage(dctParams);
                        break;
                    case "3":
                        PutDevicesPage(dctParams);
                        break;
                    case "4":
                        PutDisplayPage(dctParams);
                        break;
                    default:
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PagePut invalid page value: '" + pg + "'");
                        break;
                }
            }
            else
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PagePut page parameter not found");
            }
        }

        public void PutStatusPage(Dictionary<string, string> dctParams)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PutStatusPage (" + dctParams.ToString() + ")");

        }
        public void PutSetupPage(Dictionary<string, string> dctParams)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "Executing: PutSetupPage(" + dctParams.ToString() + ")");

            // Save settings submitted in requesting page
            SaveSettings(dctParams, "global", "loglevel");
            SaveSettings(dctParams, "global", "TimeFormat");
            SaveSettings(dctParams, "global", "DateFormat");
            SaveSettings(dctParams, "phonesystem0", "hosttype");
            SaveSettings(dctParams, "phonesystem0", "ipaddr");
            SaveSettings(dctParams, "phonesystem0", "username");
            SaveSettings(dctParams, "phonesystem0", "password");
            SaveSettings(dctParams, "weather0", "curtempcode");
            SaveSettings(dctParams, "weather0", "curcondcode");
            SaveSettings(dctParams, "weather0", "curhumidcode");

            // Redraw requesting page
            BuildSetupPage();

        }
        public void PutDevicesPage(Dictionary<string, string> dctParams)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.PutDevicesPage: Starting...");

            // Create devices in HS that were checked by user
            foreach (KeyValuePair<string, string> kvp in dctParams)
            {
                if (kvp.Key.StartsWith("device"))
                {
                    string newname;
                    foreach (KeyValuePair<string, string> kvp2 in dctParams)
                    {
                        if (kvp2.Key.StartsWith("name") && kvp2.Key.EndsWith(kvp.Value))
                            newname = kvp2.Value;
                    }
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.PutDevicesPage: Executing CreatePhone(" + kvp.Value + ")");
                    // Do add phone
                    m_objApp.CreatePhone(kvp.Value);
                }
                else
                {
                    // KKey in kvp does not contain "device"
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.PutDevicesPage: KeyValuePair \"" + kvp.Key + "=>" + kvp.Value + "\" ignored.");
                }
            }
            // Redraw requesting page
            BuildDevicesPage();
            
        }
        public void PutDisplayPage(Dictionary<string, string> dctParams)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.PutDisplayPage: '" + dctParams.ToString() + "'");

            // Save settings submitted in requesting page
            SaveSettings(dctParams, "profile0", "Name");
            SaveSettings(dctParams, "profile0", "MessageText");
            SaveSettings(dctParams, "profile0", "DefaultScreen");
            SaveSettings(dctParams, "profile0", "EventGroup");
            SaveSettings(dctParams, "profile0", "Thermostat");

            // Redraw requesting page
            BuildDisplayPage();

        }



        // Create the in-line HTML menu that lets the user select which attirbute will be set-up
        private string GenLinksMenu()
        {
            StringBuilder p = new StringBuilder();

            p.Append(@"<p>");
            p.Append(@"<A href=""/" + link + @"?page=1"">Status</A>");
            p.Append(@"&nbsp;| <A href=""/" + link + @"?page=2"">System Setup</A>");
            p.Append(@"&nbsp;| <A href=""/" + link + @"?page=3"">Device Management</A>");
            p.Append(@"&nbsp;| <A href=""/" + link + @"?page=4"">Configure Displays</A>");
            p.Append(@"</p>");

            return p.ToString();
        }

        private void SaveSettings(Dictionary<string, string> dctParams, string inisec, string inikey)
        {
            // Define destination string for retrieval of POST values
            string inival;
            if (dctParams.TryGetValue(inikey, out inival) == true)
            {
                // Convert HTML Encoded Characters back to ASCII
                inival = Uri.UnescapeDataString(inival);
                // Log Event
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.SaveSettings: Saving setting " + inikey + "=>" + inival);
                // Convert inival to Object for HS
                object inival_o = (object)inival;
                // Save inival to INI File
                m_objApp.ifHSApp.SaveINISetting(inisec, inikey, ref inival_o, "hspi_ipphonexml.ini");
            }
            else
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.SaveSettings: parameter " + inikey + " not found!");
            }
        }
    }
}
