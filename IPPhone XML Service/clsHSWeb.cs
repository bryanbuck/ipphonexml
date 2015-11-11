using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
            StringBuilder p = new StringBuilder();

            p.Append(GenLinksMenu());

            // Split URL into usable parameters
            string param = "";
            if (lnk.Contains("?"))
                param = lnk.Split('?')[1];
            else
            {
                p.Append(BuildSetupPage());
                return p.ToString();
            }
            string[] sList = param.Split('&');
            string pg;
            Dictionary<string, string> dctParams = new Dictionary<string, string>();

            foreach (string sl in sList)
            {
                string[] sListParams = sl.Split('=');
                if (!dctParams.ContainsKey(sListParams[0]))
                {
                    dctParams.Add(sListParams[0], sListParams[1]);
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "GenPage: adding key '" + sListParams[0] + "', value '" + sListParams[1] + "'");
                }
                else
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "GenPage: duplicate key '" + sListParams[0] + "', value '" + sListParams[1] + "'");
            }


            if (dctParams.TryGetValue("page", out pg) == true)
            {
                switch (pg)
                {
                    case "1":
                        p.Append(BuildSetupPage());
                        break;

                    case "2":
                        p.Append(BuildDevicesPage());
                        break;

                    case "3":
                        p.Append(BuildScreensPage());
                        break;

                    case "4":
                        string screen;
                        dctParams.TryGetValue("screen", out screen);
                        p.Append(BuildScreenDetailPage(screen));
                        break;

                    case "5":
                        string sidebar = "";
                        if (!dctParams.TryGetValue("sidebar", out sidebar))
                            sidebar = "";
                        p.Append(BuildSidebarPage(sidebar));
                        break;

                    default:
                        p.Append(BuildSetupPage());
                        break;
                }
                return p.ToString();
            }
            else
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "GenPage: page parameter not found!");
                p.Append("<b><font color\"red\">ERROR! Page parameter not provided</font></b>");
                p.Append(BuildSetupPage());
                return p.ToString();
            }
        }

        public string BuildSetupPage()
        {
            StringBuilder p = new StringBuilder();
            p.Append("<form method=\"post\" s=\"form1\">");

            // Get configuration data from HS
            string cfg_loglevel = m_objApp.ifHSApp.GetINISetting("global", clsIPPhoneXMLApp.CFG_KEY_LOGLEVEL, clsIPPhoneXMLApp.CFG_LOGLEVEL_WARNING, clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_sAppTitle = m_objApp.ifHSApp.GetINISetting("global", "AppTitle", "", clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_hosttype = m_objApp.ifHSApp.GetINISetting("phonesystem0", "hosttype", "", clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_ipaddr = m_objApp.ifHSApp.GetINISetting("phonesystem0", "ipaddr", "", clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_username = m_objApp.ifHSApp.GetINISetting("phonesystem0", "username", "", clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_password = m_objApp.ifHSApp.GetINISetting("phonesystem0", "password", "", clsIPPhoneXMLApp.CFG_FILENAME);

            // Retrieve list of plugins
            Object plugins = m_objApp.ifHSApp.GetPlugins();

            // Test phone system configuration and format result for display
            string strPhoneSystemTest;
            try
            {
                clsAXLAPI axlrequest = new clsAXLAPI();
                int axltest = axlrequest.GetDeviceList().Count;
                p.Append("<pre>");
                if (axltest > 0)
                    strPhoneSystemTest = "<font color=\"green\"><b>Connected to phone system! " + axltest.ToString() + " devices found</b></font>";
                else
                    strPhoneSystemTest = "<font color=\"orange\"><b>Connection succeeded, but no devices found.<br>Have phones been provisioned in phone system?</b></font>";
            }
            catch
            {
                strPhoneSystemTest = "<font color=\"red\"><b>Connection failed! Check username and password, and<br>that the user has sufficient privileges in the phone system</b></font>";
            }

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

            p.Append("<table border=\"0\" cellspacing = \"1\" cellpadding = \"8\">\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=\"2\">System Setup</td></tr>");

            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>Settings</td></tr>\n");


            p.Append("<tr><td class=\"tableroweven\">Application Title:</td>");
            p.Append("<td class=\"tableroweven\"><input name=\"AppTitle\" type=\"text\" maxlength=\"30\" placeholder=\"HomeSeer for IP Phone\" value=\"" + cfg_sAppTitle + "\"></td></tr>\n"); 
            p.Append("<tr><td class=\"tablerowodd\">Logging Level</td>\n");
            p.Append("<td class=\"tablerowodd\"><select name=\"loglevel\">\n");
            p.Append("<option value=\"0\""+ (cfg_loglevel == "0" ? "selected" : "") +">NONE</option>");
            p.Append("<option value=\"1\""+ (cfg_loglevel == "1" ? "selected" : "") +">CRITICAL</option>");
            p.Append("<option value=\"2\""+ (cfg_loglevel == "2" ? "selected" : "") +">ERROR</option>");
            p.Append("<option value=\"3\""+ (cfg_loglevel == "3" ? "selected" : "") +">WARNING</option>");
            p.Append("<option value=\"4\""+ (cfg_loglevel == "4" ? "selected" : "") +">INFO</option>");
            p.Append("<option value=\"5\""+ (cfg_loglevel == "5" ? "selected" : "") +">VERBOSE</option>");
            p.Append("</select></td></tr>\n");

            /*
            p.Append("<tr><td class=\"tablerowodd\">Dummy Option 2</td>\n");
            p.Append("<td class=\"tablerowodd\"><input type=\"checkbox\"></td></tr>\n");
            */

            // Phone System Configuration
            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=2>Phone System Configuration</td></tr>\n");

            p.Append("<td class=\"tableroweven\">Host Type</td>\n");
            p.Append("<td class=\"tableroweven\"><select name=\"hosttype\">\n");
            p.Append("<option value=\"CME\"" + (cfg_hosttype == "CME" ? "selected" : "") + ">Cisco CME</option>");
            p.Append("<option value=\"UCM\"" + (cfg_hosttype == "UCM" ? "selected" : "") + ">Cisco CallManager</option>");
            p.Append("</select></td>\n");

            p.Append("<tr><td class=\"tablerowodd\">IP Address</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"ipaddr\" type=\"text\" value=\"" + cfg_ipaddr + "\"></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Username</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"username\" type=\"text\" value=\"" + cfg_username + "\"></td></tr>\n");

            p.Append("<tr><td class=\"tablerowodd\">Password</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"password\" type=\"password\" value=\"" + cfg_password + "\"></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\" colspan=2>" + strPhoneSystemTest + "</td></tr>\n");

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
            string cfg_username = m_objApp.ifHSApp.GetINISetting("phone", "username", "", clsIPPhoneXMLApp.CFG_FILENAME);
            string cfg_password = m_objApp.ifHSApp.GetINISetting("phone", "password", "", clsIPPhoneXMLApp.CFG_FILENAME);

            p.Append("<form method=\"post\" s=\"form1\">");

            // Build the table that show all registered 
            p.Append("<table border=0 cellspacing=1 cellpadding=8>\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=\"8\">Device Management</td></tr>");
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
                int i = 1;

                // List Phones, one per row, and check to see if they are alreaday in HS
                foreach (string device in PhoneList)
                {
                    AXLPhone phoneDetail = axlrequest.GetDeviceDetails(device, true);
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
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + phoneDetail.Model + "</td>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + phoneDetail.IPAddress + "</td>\n");
                    if (phoneDetail.Status != "" && phoneDetail.Status != null)
                        p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + phoneDetail.Status + "</td>\n");
                    else
                        p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">Unknown</td>\n");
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
        public string BuildScreensPage()
        {
            StringBuilder p = new StringBuilder();

            p.Append("<form method=\"get\" s=\"form1\">");

            // Build the table for configured screens 
            p.Append("<table border=\"0\" cellspacing=\"1\" cellpadding=\"8\">\n<tr>\n");
            p.Append("<td class=\"tableheader\" colspan=3>Configure Screens</td></tr>\n<tr>\n");
            //p.Append("<td class=\"tablecolumn\" align=center><input type=\"checkbox\"></td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Screen</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Type</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>URL</td>\n");
            p.Append("</tr>\n");

            // List Index first, and use default URL format
            string strIndexTitle = m_objApp.ifHSApp.GetINISetting("screens", "Index", "", clsIPPhoneXMLApp.CFG_FILENAME);
            p.Append("<tr>");
            p.Append("<td class=\"tableroweven\"><a href=\"/" + link + "?page=4&screen=Index\">");
            if (strIndexTitle == "")
                p.Append("Index");
            else
                p.Append("Index" + " (" + strIndexTitle + ")");
            p.Append("</td>\n");
            p.Append("<td class=\"tableroweven\">Menu</td>\n");
            p.Append("<td class=\"tableroweven\">http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx</td>\n");
            p.Append("</tr>");

            try
            {
                // Initialize i for table formatting (start with 2 since we've already listed "Index")
                int i = 2;

                // Get INI section "screens"
                string strScreens = m_objApp.ifHSApp.GetINISection("screens", clsIPPhoneXMLApp.CFG_FILENAME);
                string[] arrScreens = strScreens.Split('\0');
                Array.Sort(arrScreens);

                // List screens one per row, provide link for user to use in external system such as for CUCM idle
                foreach (string screen in arrScreens)
                {
                    // Get details for this screen
                    string[] screenSplit = screen.Split('=');
                    string scrName = screenSplit[0];
                    // If we have somehow run across "Index", which we shouldn't, skip this entry
                    if (scrName == "Index")
                        continue;
                    string scrTitle = screenSplit[1];
                    string type = m_objApp.ifHSApp.GetINISetting("screen-" + screenSplit[0], "ScreenType", "", clsIPPhoneXMLApp.CFG_FILENAME);
                    p.Append("<tr>");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\"><a href=\"/" + link + @"?page=4&screen=" + scrName + "\">");
                    if (scrTitle == "")
                        p.Append(scrName);
                    else
                        p.Append(scrName + " (" + scrTitle + ")");
                    p.Append("</td>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">" + type + "</td>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\">http://" + m_objApp.ifHSApp.GetIPAddress() + "/ipphonexml.aspx?screen=" + scrName + "</td>\n");
                    p.Append("</tr>");
                    i++;  // Increment i for formatting
                }
                p.Append("</table>");
            }
            catch
            {
                p.Append("<tr><td colspan=3><b>No screens have been configured yet! Let's get started:</b></td></tr>\n");
                p.Append("</table>");
            }

            // Configure the hidden data values
            //p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
            p.Append("<input type=\"hidden\" name=\"page\" value=\"4\">\n");
            p.Append("<input type=\"hidden\" name=\"screen\" value=\"\"> \n");
            p.Append("<input type=\"hidden\" s=\"special_info\" value=\"3\">\n");
            p.Append("<p><input class=\"formbutton\" type=\"submit\" value=\"Add New\" s=\"Submit\"></p>\n");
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
        public string BuildScreenDetailPage(String screen)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::BuildDisplayPage");

            // Initialize config variables
            string section = "screen-" + screen;  // Generate config section value
            string cfg_sScreenTitle = "";
            string cfg_sScreenType = "";
            string cfg_sExpireTime = "";
            string cfg_sExpireDest = "";
            string cfg_sCloseDest = "";
            string cfg_sKeypadFunction = "";
            string cfg_sSoftkeys = "";
            string[] arrScreens = null;

            // Get configuration data from HS if screen exists, or populate default values if new
            if (screen != "" && screen != null)
            {
                cfg_sScreenTitle = m_objApp.ifHSApp.GetINISetting("screens", screen, "", clsIPPhoneXMLApp.CFG_FILENAME);
                cfg_sScreenType = m_objApp.ifHSApp.GetINISetting(section, "ScreenType", "", clsIPPhoneXMLApp.CFG_FILENAME);
                cfg_sExpireTime = m_objApp.ifHSApp.GetINISetting(section, "ExpireTime", "", clsIPPhoneXMLApp.CFG_FILENAME);
                cfg_sExpireDest = m_objApp.ifHSApp.GetINISetting(section, "ExpireDest", "", clsIPPhoneXMLApp.CFG_FILENAME);
                cfg_sCloseDest = m_objApp.ifHSApp.GetINISetting(section, "CloseDest", "", clsIPPhoneXMLApp.CFG_FILENAME);
                cfg_sKeypadFunction = m_objApp.ifHSApp.GetINISetting(section, "KeypadFunction", "hs", clsIPPhoneXMLApp.CFG_FILENAME);
                cfg_sSoftkeys = m_objApp.ifHSApp.GetINISetting(section, "Softkeys", "", clsIPPhoneXMLApp.CFG_FILENAME);
            }

            // Get list of existing screens for various uses on this page
            try
            {
                string strScreens = m_objApp.ifHSApp.GetINISection("screens", clsIPPhoneXMLApp.CFG_FILENAME);
                arrScreens = strScreens.Split('\0');
            }
            catch
            {
                // Can't setup array of screens if no screens exist!
            }
            
            // Initialze StringBuilder
            StringBuilder p = new StringBuilder();

            // Convert list of screens to comma separated list for Javascript use
            string strScreenList = "\"Index\"";
            foreach (string listitem in arrScreens)
            {
                string[] arrlistitem = listitem.Split('=');
                strScreenList += ",\"" + arrlistitem[0] + "\"";
            }

            // JavaScript
            string js;
            js = @"<SCRIPT language=""javascript"">
            function addRow(tableID) {
 
                var table = document.getElementById(tableID);
 
                var rowCount = table.rows.length;
                var row = table.insertRow(rowCount);
                var index = rowCount - 2;

                if (index > 9) {
                    alert(""Cannot add more than 9 custom softkeys"");
                    return;
                }
 
                var cell1 = row.insertCell(0);
                if ((index % 2) == 1)
                    cell1.className = ""tableroweven"";
                else
                    cell1.className = ""tablerowodd"";
                var element1 = document.createElement(""input"");
                element1.type = ""checkbox"";
                element1.name = ""softkey_delete_"" + index;
                cell1.appendChild(element1);
     
                var cell2 = row.insertCell(1);
                if ((index % 2) == 1)
                    cell2.className = ""tableroweven"";
                else
                    cell2.className = ""tablerowodd"";
                var element2 = document.createElement(""input"");
                element2.type = ""text"";
                element2.name = ""softkey_label_"" + index;
                cell2.appendChild(element2);
     
                var cell3 = row.insertCell(2);
                if ((index % 2) == 1)
                    cell3.className = ""tableroweven"";
                else
                    cell3.className = ""tablerowodd"";
                var element3 = document.createElement(""input"");
                element3.type = ""text"";
                element3.name = ""softkey_action_"" + index;
                cell3.appendChild(element3);

            }
 
            function deleteRow(tableID) {
                try {
                    var table = document.getElementById(tableID);
                    var rowCount = table.rows.length;
 
                    for(var i=2; i<rowCount; i++) {
                        var row = table.rows[i];
                        var chkbox = row.cells[0].childNodes[0];
                        if(null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                                i--;
                        }
                    }
                }
                catch(e) {
                    alert(e);
                }
            }

            function validateEmpty(fld) {
                var error = """";
 
                if (fld.value.length == 0) {
                    fld.style.background = 'Yellow'; 
                    error = ""Screen name cannot be blank\n""
                }
                return error;  
            }

            function validateIllegalChars(fld) {
                var error = """";
                var illegalChars = /\W/;  // allow letters, numbers, and underscores
 
                if (illegalChars.test(fld.value)) {
                    fld.style.background = 'Yellow'; 
                    error = ""Screen name contains illegal characters.\n"";
                }
                return error;
            }

            function validateExisting(fld) {
                var error = """";

                if ([" + strScreenList + @"].indexOf(fld.value) > -1) {
                    fld.style.background = 'Yellow'; 
                    error = ""A screen with this name already exists.\n"";
                }
                return error;
            }

            function validateFormOnSubmit(theForm) {
            var reason = """";
              
              reason += validateEmpty(theForm.NewScreenName);
              reason += validateIllegalChars(theForm.NewScreenName);
              reason += validateExisting(theForm.NewScreenName);
      
              if (reason != """") {
                alert(""Errors on Page:\n"" + reason);
                return false;
              }

              return true;
            }

            </SCRIPT>";
            p.Append(js);

            // Start Build Settings Screen
            p.Append("<form method=\"post\" s=\"form1\" onsubmit=\"return validateFormOnSubmit(this)\">");
            p.Append("<table border=0 cellspacing=1 cellpadding=8>\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=4>Screen Setup</td></tr>");

            // Display Global Settings
            p.Append("<tr><td class=\"tablecolumn\" align=center colspan=4>General</td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Screen Name:</td>");
            if (screen == "")
                p.Append("<td class=\"tableroweven\"><input name=\"NewScreenName\" type=\"text\" maxlength=\"16\">");
            else
                p.Append("<td class=\"tableroweven\">" + screen);

            p.Append("</td></tr>\n<tr><td class=\"tablerowodd\">Screen Type:</td>");
            if (screen == "")
            {
                p.Append("<td class=\"tablerowodd\"><select name=\"ScreenType\">");
                p.Append("<option value=\"Climate\" " + (cfg_sScreenType == "Climate" ? "selected" : "") + ">Climate</option>");
                p.Append("<option value=\"Clock\" " + (cfg_sScreenType == "Clock" ? "selected" : "") + ">Clock</option>");
                p.Append("<option value=\"Devices\" " + (cfg_sScreenType == "Devices" ? "selected" : "") + ">Devices</option>");
                p.Append("<option value=\"Events\" " + (cfg_sScreenType == "Events" ? "selected" : "") + ">Events</option>");
                p.Append("<option value=\"Custom\" " + (cfg_sScreenType == "Custom" ? "selected" : "") + ">Custom</option>");
                p.Append("</select>");
            }
            else if (screen == "Index")
                p.Append("<td class=\"tablerowodd\">Menu");
            else
                p.Append("<td class=\"tablerowodd\">" + cfg_sScreenType);

            p.Append("</td></tr>\n<tr><td class=\"tableroweven\">Screen Title:</td><td class=\"tableroweven\">");
            if (screen == "")
                p.Append("<input name=\"NewScreenTitle\" type=\"text\" maxlength=\"30\">");
            else
                p.Append("<input name=\"" + screen + "\" type=\"text\" maxlength=\"30\" value=\"" + cfg_sScreenTitle + "\">");
            
            // Display expiration settings
            p.Append("<tr><td class=\"tablerowodd\" colspan=2>Expire screen after \n");
            p.Append("<select name=\"ExpireTime\">\n");
            p.Append("<option value=\"0\" " + (cfg_sExpireTime == "0" ? "selected" : "") + ">Disable</option>");
            p.Append("<option value=\"10\" " + (cfg_sExpireTime == "10" ? "selected" : "") + ">10 sec</option>");
            p.Append("<option value=\"15\" " + (cfg_sExpireTime == "15" ? "selected" : "") + ">15 sec</option>");
            p.Append("<option value=\"20\" " + (cfg_sExpireTime == "20" ? "selected" : "") + ">20 sec</option>");
            p.Append("<option value=\"30\" " + (cfg_sExpireTime == "30" ? "selected" : "") + ">30 sec</option>");
            p.Append("<option value=\"45\" " + (cfg_sExpireTime == "45" ? "selected" : "") + ">45 sec</option>");
            p.Append("<option value=\"60\" " + (cfg_sExpireTime == "60" ? "selected" : "") + ">60 sec</option>");
            p.Append("<option value=\"90\" " + (cfg_sExpireTime == "90" ? "selected" : "") + ">90 sec</option>");
            p.Append("<option value=\"120\" " + (cfg_sExpireTime == "120" ? "selected" : "") + ">2 min</option>");
            p.Append("<option value=\"180\" " + (cfg_sExpireTime == "180" ? "selected" : "") + ">3 min</option>");
            p.Append("<option value=\"300\" " + (cfg_sExpireTime == "300" ? "selected" : "") + ">5 min</option>");
            p.Append("<option value=\"600\" " + (cfg_sExpireTime == "600" ? "selected" : "") + ">10 min</option>");
            p.Append("<option value=\"900\" " + (cfg_sExpireTime == "900" ? "selected" : "") + ">15 min</option>");
            p.Append("<option value=\"1200\" " + (cfg_sExpireTime == "1200" ? "selected" : "") + ">20 min</option>");
            p.Append("<option value=\"1800\" " + (cfg_sExpireTime == "1800" ? "selected" : "") + ">30 min</option>");
            p.Append("<option value=\"2700\" " + (cfg_sExpireTime == "2700" ? "selected" : "") + ">45 min</option>");
            p.Append("<option value=\"3600\" " + (cfg_sExpireTime == "3600" ? "selected" : "") + ">60 min</option>");
            p.Append("</select>\n");
            p.Append(" and go to \n");
            p.Append("<select name=\"ExpireDest\">\n");
            p.Append("<option value=\"^referer\" " + (cfg_sExpireDest == "^referer" ? "selected" : "") + ">--Go Back--</option>");
            p.Append("<option value=\"^close\" " + (cfg_sExpireDest == "^close" ? "selected" : "") + ">--Close Application--</option>");
            if (arrScreens != null && arrScreens[0] != "")
            {
                foreach (string listitem in arrScreens)
                {
                    string[] arrlistitem = listitem.Split('=');
                    p.Append("<option value=\"" + arrlistitem[0] + "\" " + (cfg_sExpireDest == arrlistitem[0] ? "selected" : "") + ">" + arrlistitem[0] + "</option>");
                }
            }
            p.Append("</select></td></tr>\n");

            // Exit softkey destination setting
            p.Append("<tr><td class=\"tableroweven\">Exit SoftKey:</td>\n");
            p.Append("<td class=\"tableroweven\"><select name=\"CloseDest\">\n");
            p.Append("<option value=\"^referer\" " + (cfg_sCloseDest == "^referer" ? "selected" : "") + ">--Go Back--</option>");
            p.Append("<option value=\"^close\" " + (cfg_sCloseDest == "^close" ? "selected" : "") + ">--Close Application--</option>");
            if (arrScreens != null && arrScreens[0] != "")
            {
                foreach (string listitem in arrScreens)
                {
                    string[] arrlistitem = listitem.Split('=');
                    p.Append("<option value=\"" + arrlistitem[0] + "\" " + (cfg_sCloseDest == arrlistitem[0] ? "selected" : "") + ">" + arrlistitem[0] + "</option>");
                }
            
            }
            p.Append("<option value=\"^disable\" " + (cfg_sCloseDest == "^disable" ? "selected" : "") + ">--Disable--</option>");
            p.Append("</select></td></tr>\n");

            // Screen type specific options
            switch (cfg_sScreenType)
            {
                case "Clock":
                    p.Append("<tr><td class=\"tablecolumn\" align=center colspan=4>" + cfg_sScreenType + " Screen Settings</td></tr>\n");
                    // Load screentype specific configuration
                    String cfg_sTimeFormat = m_objApp.ifHSApp.GetINISetting(section, "TimeFormat", "0", clsIPPhoneXMLApp.CFG_FILENAME);
                    String cfg_sDateFormat = m_objApp.ifHSApp.GetINISetting(section, "DateFormat", "0", clsIPPhoneXMLApp.CFG_FILENAME);

                    // Retrieve DateTime value for Now
                    DateTime dt = DateTime.Now;

                    // Display additional setting options
                    p.Append("<tr><td class=\"tableroweven\">Time Format:</td>\n");
                    p.Append("<td class=\"tableroweven\"><select name=\"TimeFormat\">\n");
                    p.Append("<option value=\"0\"" + (cfg_sTimeFormat == "0" ? "selected" : "") + ">12 Hour</option>");
                    p.Append("<option value=\"1\"" + (cfg_sTimeFormat == "1" ? "selected" : "") + ">24 Hour</option>");
                    p.Append("</select></td></tr>\n");

                    p.Append("<tr><td class=\"tablerowodd\">Date Format:</td>\n");
                    p.Append("<td class=\"tablerowodd\"><select name=\"DateFormat\">\n");
                    p.Append("<option value=\"0\"" + (cfg_sTimeFormat == "0" ? "selected" : "") + ">" + dt.ToString("dddd") + ", " + dt.ToString("MMMM") + " " + dt.ToString("%d") + "</option>");
                    p.Append("</select></td></tr>\n");

                    p.Append("<tr><td class=\"tableroweven\">Keypad Function:</td>\n");
                    p.Append("<td class=\"tableroweven\"><select name=\"KeypadFunction\">\n");
                    p.Append("<option value=\"hs\"" + (cfg_sKeypadFunction == "hs" ? "selected" : "") + ">HS Options</option>");
                    p.Append("<option value=\"phone\"" + (cfg_sKeypadFunction == "phone" ? "selected" : "") + ">Dial Phone</option>");
                    p.Append("</select></td></tr>\n");
                    break;

                case "Climate":
                    p.Append("<tr><td class=\"tablecolumn\" align=center colspan=4>" + cfg_sScreenType + " Screen Settings</td></tr>\n");
                    // Load screentype specific configuration
                    String cfg_sThermType = m_objApp.ifHSApp.GetINISetting(section, "ThermType", "0", clsIPPhoneXMLApp.CFG_FILENAME);
                    String cfg_sThermDevice = m_objApp.ifHSApp.GetINISetting(section, "ThermDevice", "", clsIPPhoneXMLApp.CFG_FILENAME);
                    String cfg_sRefresh = m_objApp.ifHSApp.GetINISetting(section, "Refresh", "60", clsIPPhoneXMLApp.CFG_FILENAME);

                    // Display additional setting options
                    p.Append("<tr><td class=\"tableroweven\">Thermostat Plugin</td>\n");
                    p.Append("<td class=\"tableroweven\"><select name=\"ThermType\">\n");
                    p.Append("<option value=\"Homeseer\"" + (cfg_sThermType == "Homeseer" ? "selected" : "") + ">HomeSeer Native</option>");
                    p.Append("<option " + (cfg_sThermType == "Aprilaire Thermostats" ? "selected" : "") + ">Aprilaire Thermostats</option>");
                    p.Append("<option " + (cfg_sThermType == "Proliphix Thermostats" ? "selected" : "") + ">Proliphix Thermostats</option>");
                    p.Append("<option " + (cfg_sThermType == "HAI RC Thermostat" ? "selected" : "") + ">HAI RC Thermostat</option>");
                    /*
                    p.Append("<option value=\"5\"" + (cfg_sTimeFormat == "5" ? "selected" : "") + ">RCS Serial Thermostat</option>");
                    p.Append("<option value=\"6\"" + (cfg_sTimeFormat == "6" ? "selected" : "") + ">RCS X-10 Thermostat</option>");
                    p.Append("<option value=\"7\"" + (cfg_sTimeFormat == "7" ? "selected" : "") + ">Z-Wave Thermostat</option>");
                    */
                    p.Append("</select></td></tr>\n");

                    p.Append("<tr><td class=\"tablerowodd\">Thermostat Device</td>\n");
                    p.Append("<td class=\"tablerowodd\"><input name=\"ThermDevice\" type=\"text\" maxlength=\"30\" value=\"" + cfg_sThermDevice + "\"></td></tr>\n");

                    p.Append("<tr><td class=\"tableroweven\">Refresh Every</td>\n");
                    p.Append("<td class=\"tableroweven\"><select name=\"Refresh\">\n");
                    p.Append("<option value=\"15\"" + (cfg_sRefresh == "15" ? "selected" : "") + ">15 seconds</option>");
                    p.Append("<option value=\"30\"" + (cfg_sRefresh == "30" ? "selected" : "") + ">30 seconds</option>");
                    p.Append("<option value=\"60\"" + (cfg_sRefresh == "60" ? "selected" : "") + ">60 seconds</option>");
                    p.Append("</select></td></tr>\n");

                    p.Append("<tr><td class=\"tablerowodd\">Keypad Function:</td>\n");
                    p.Append("<td class=\"tablerowodd\"><select name=\"KeypadFunction\">\n");
                    p.Append("<option value=\"hs\"" + (cfg_sKeypadFunction == "hs" ? "selected" : "") + ">HS Options</option>");
                    p.Append("<option value=\"phone\"" + (cfg_sKeypadFunction == "phone" ? "selected" : "") + ">Dial Phone</option>");
                    p.Append("</select></td></tr>\n");
                    break;

                case "Events":
                    p.Append("<tr><td class=\"tablecolumn\" align=center colspan=4>" + cfg_sScreenType + " Screen Settings</td></tr>\n");
                    // Load screentype specific configuration
                    String cfg_sEventGroup = m_objApp.ifHSApp.GetINISetting(section, "EventGroup", "", clsIPPhoneXMLApp.CFG_FILENAME);

                    // Display additional setting options
                    p.Append("<tr><td class=\"tableroweven\">Function Event Group</td>\n");
                    p.Append("<td class=\"tableroweven\"><input name=\"EventGroup\" type=\"text\" maxlength=\"30\" value=\"" + cfg_sEventGroup + "\"></td></tr>\n");
                    break;

                case "Devices":
                    p.Append("<tr><td class=\"tablecolumn\" align=center colspan=4>" + cfg_sScreenType + " Screen Settings</td></tr>\n");
                    // Load screentype specific configuration
                    String cfg_sLocation1 = m_objApp.ifHSApp.GetINISetting(section, "Location1", "", clsIPPhoneXMLApp.CFG_FILENAME);
                    String cfg_sLocation2 = m_objApp.ifHSApp.GetINISetting(section, "Location2", "", clsIPPhoneXMLApp.CFG_FILENAME);
                    String cfg_sGroupBy = m_objApp.ifHSApp.GetINISetting(section, "GroupBy", "", clsIPPhoneXMLApp.CFG_FILENAME);
                    
                    // Get Location 1 & 2 labels
                    String strLabel_Loc1 = m_objApp.ifHSApp.GetINISetting("Display", "LocationLabel1", "Location", "Settings.ini");
                    String strLabel_Loc2 = m_objApp.ifHSApp.GetINISetting("Display", "LocationLabel2", "Location 2", "Settings.ini");

                    // Display additional setting options
                    p.Append("<tr><td class=\"tableroweven\">Limit to " + strLabel_Loc1 + ":</td>\n");
                    p.Append("<td class=\"tableroweven\"><input name=\"Location1\" type=\"text\" maxlength=\"30\" value=\"" + cfg_sLocation1 + "\"></td></tr>\n");

                    p.Append("<tr><td class=\"tablerowodd\">Limit to " + strLabel_Loc2 + ":</td>\n");
                    p.Append("<td class=\"tablerowodd\"><input name=\"Location2\" type=\"text\" maxlength=\"30\" value=\"" + cfg_sLocation2 + "\"></td></tr>\n");
                    
                    p.Append("<tr><td class=\"tableroweven\">Group items by:</td>\n");
                    p.Append("<td class=\"tableroweven\"><select name=\"GroupBy\">\n");
                    p.Append("<option value=\"None\" " + (cfg_sGroupBy == "None" ? "selected" : "") + ">None</option>");
                    p.Append("<option value=\"Loc1\" " + (cfg_sGroupBy == "Loc1" ? "selected" : "") + ">" + strLabel_Loc1 + "</option>");
                    p.Append("<option value=\"Loc2\" " + (cfg_sGroupBy == "Loc2" ? "selected" : "") + ">" + strLabel_Loc2 + "</option>");
                    p.Append("<option value=\"Loc12\" " + (cfg_sGroupBy == "Loc12" ? "selected" : "") + ">" + strLabel_Loc1 + " &#8594; " + strLabel_Loc2 + "</option>");
                    p.Append("<option value=\"Loc21\" " + (cfg_sGroupBy == "Loc21" ? "selected" : "") + ">" + strLabel_Loc2 + " &#8594; " + strLabel_Loc1 + "</option>");
                    p.Append("</select></td></tr>\n");
                    break;                                
            }
            p.Append("</table><br><br>\n");

            /*
            p.Append("<tr><td class=\"tablerowodd\">Dummy Option 1</td>\n");
            p.Append("<td class=\"tablerowodd\"><input name=\"opt1\" type=\"checkbox\"></td></tr>\n");

            p.Append("<tr><td class=\"tableroweven\">Dummy Option 2</td>\n");
            p.Append("<td class=\"tableroweven\"><input name=\"opt2\" type=\"checkbox\"></td></tr>\n");
            */

            // SoftKey Table
            int i = 1;
            p.Append("<table id=\"SoftkeyTable\" width=\"350px\" border=0 cellspacing=1 cellpadding=2>\n<tr>\n");
            p.Append("<tr><td class=\"tableheader\" colspan=3>Custom Softkeys</td></tr>");
            p.Append("<tr><td class=\"tablecolumn\" align=center></td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Label</td>\n");
            p.Append("<td class=\"tablecolumn\" align=center>Action</td></tr>\n");


            string[] arrSoftkeys = cfg_sSoftkeys.Split('|');
            try
            {
                foreach (string softkey in arrSoftkeys)
                {
                    string[] arrlistitem = softkey.Split('_');
                    p.Append("<tr><td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\"><input name=\"softkey_delete_" + i + "\" type=\"checkbox\"></td>" +
                    "<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\"><input name=\"softkey_label_" + i + "\" type=\"text\" value=\"" + arrlistitem[0] + "\" maxlength=\"10\"></td>" +
                    "<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\"><input name=\"softkey_action_" + i + "\" type=\"text\" value=\"" + arrlistitem[1] + "\"></td></tr>\n");

                    i++;  // Increment i for formatting
                }
            }
            catch { }
            
            //foreach (string listitem in arrScreens)
            //{
            //    string[] arrlistitem = listitem.Split('=');
            //    p.Append("<option value=\"" + arrlistitem[0] + "\" " + (cfg_sExpireDest == arrlistitem[0] ? "selected" : "") + ">" + arrlistitem[1] + "</option>");
            //}

           
            p.Append("</table>\n");
            p.Append("<a id=\"myLink\" title=\"Add a Custom Softkey\" href=\"#\" onclick=\"addRow('SoftkeyTable');return false;\">Add New Softkey</a>  | ");
            p.Append("<a id=\"myLink\" title=\"Delete Checked Softkeys from the list\" href=\"#\" onclick=\"deleteRow('SoftkeyTable');return false;\">Delete Checked Softkeys</a><br><br>\n");

            // Let each stat object build its own row in the table
            //foreach (clsPhoneDevice ctrlr in m_objApp.Units)
            //{
            //    p.Append(ctrlr.BuildUnitPage());
            //}

            // Configure the hidden data values
            p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
            p.Append("<table><tr><td><input class=\"formbutton\" type=\"submit\" value=\"Save\" s=\"Submit\"></td>\n");
            p.Append("<input type=\"hidden\" s=\"action\" value=\"\">\n");
            p.Append("</form>\n");

            // Delete screen button (if we are not editing Index)
            if (screen != "Index")
            {
                p.Append("<form method=\"post\" s=\"form2\" onsubmit=\"return confirm('Are you sure you want to delete " + screen + "?');\">");
                p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
                p.Append("<input type=\"hidden\" name=\"action\" value=\"delete\">\n");
                p.Append("<td><input class=\"formbutton\" type=\"submit\" value=\"Delete\" s=\"Submit\"></td>\n");
                p.Append("</form>\n");
            }
            p.Append("</tr></table>\n");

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

        public string BuildSidebarPage(string strSelectedSidebar)
        {
            // Initialze StringBuilder
            StringBuilder p = new StringBuilder();

            // JavaScript
            string js;
            js = @"<SCRIPT language=""javascript"">
            function addRow(tableID) {
 
                var table = document.getElementById(tableID);
 
                var rowCount = table.rows.length;
                var row = table.insertRow(rowCount);
                var index = rowCount - 2;

                if (index > 3) {
                    alert(""Cannot add more than 3 sidebar buttons"");
                    return;
                }
 
                var cell1 = row.insertCell(0);
                if ((index % 2) == 1)
                    cell1.className = ""tableroweven"";
                else
                    cell1.className = ""tablerowodd"";
                var element1 = document.createElement(""input"");
                element1.type = ""checkbox"";
                element1.name = ""Delete"" + index;
                cell1.appendChild(element1);
     
                var cell2 = row.insertCell(1);
                if ((index % 2) == 1)
                    cell2.className = ""tableroweven"";
                else
                    cell2.className = ""tablerowodd"";
                var element2 = document.createElement(""input"");
                element2.type = ""text"";
                element2.name = ""Name"" + index;
                cell2.appendChild(element2);
     
                var cell3 = row.insertCell(2);
                if ((index % 2) == 1)
                    cell3.className = ""tableroweven"";
                else
                    cell3.className = ""tablerowodd"";
                var element3 = document.createElement(""input"");
                element3.type = ""select"";
                element3.name = ""Type"" + index;
                cell3.appendChild(element3);
     
                var cell4 = row.insertCell(3);
                if ((index % 2) == 1)
                    cell4.className = ""tableroweven"";
                else
                    cell4.className = ""tablerowodd"";
                var element4 = document.createElement(""input"");
                element4.type = ""text"";
                element4.name = ""Name"" + index;
                cell4.appendChild(element4);
     
                var cell5 = row.insertCell(4);
                if ((index % 2) == 1)
                    cell5.className = ""tableroweven"";
                else
                    cell5.className = ""tablerowodd"";
                var element5 = document.createElement(""input"");
                element5.type = ""text"";
                element5.name = ""Name"" + index;
                cell5.appendChild(element5);

            }
 
            function deleteRow(tableID) {
                try {
                    var table = document.getElementById(tableID);
                    var rowCount = table.rows.length;
 
                    for(var i=2; i<rowCount; i++) {
                        var row = table.rows[i];
                        var chkbox = row.cells[0].childNodes[0];
                        if(null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                                i--;
                        }
                    }
                }
                catch(e) {
                    alert(e);
                }
            }

            function validateEmpty(fld) {
                var error = """";
 
                if (fld.value.length == 0) {
                    fld.style.background = 'Yellow'; 
                    error = fld.name + "" cannot be blank\n""
                }
                return error;  
            }

            function validateIllegalChars(fld) {
                var error = """";
                var illegalChars = /\W/;  // allow letters, numbers, and underscores
 
                if (illegalChars.test(fld.value)) {
                    fld.style.background = 'Yellow'; 
                    error = fld.name + "" contains illegal characters.\n"";
                }
                return error;
            }

            function validateFormOnSubmit(theForm) {
            var reason = """";
              
              reason += validateEmpty(theForm.NewScreenName);
              reason += validateIllegalChars(theForm.NewScreenName);
      
              if (reason != """") {
                alert(""Errors on Page:\n"" + reason);
                return false;
              }

              return true;
            }

            </SCRIPT>";
            p.Append(js);

            // Get Sidebar Configurations
            string[] arrSidebars = m_objApp.ifHSApp.GetINISection("sidebars", clsIPPhoneXMLApp.CFG_FILENAME).Split('\0');

            if (strSelectedSidebar == "")
            {
                // Build the table for configured screens 
                p.Append("<table border=\"0\" cellspacing=\"1\" cellpadding=\"8\">\n<tr>\n");
                p.Append("<td class=\"tableheader\" colspan=2>Configure Sidebars</td></tr>\n<tr>\n");
                p.Append("<td class=\"tablecolumn\" align=center>Sidebar</td>\n");
                p.Append("<td class=\"tablecolumn\" align=center>Used By</td>\n");
                p.Append("</tr>\n");

                // List sidebars one per row
                int i = 0;
                foreach (string strNextSidebar in arrSidebars)
                {
                    // Get details for this sidebar
                    string[] sidebarSplit = strNextSidebar.Split('=');
                    p.Append("<tr>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\"><a href=\"/" + link + @"?page=5&sidebar=" + sidebarSplit[0] + "\">" + sidebarSplit[0] + "</td>\n");
                    p.Append("<td class=\"" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "\"></td>\n");
                    p.Append("</tr>\n");
                    i++;
                }
                // New Sidebar Form
                p.Append("<form method=\"post\" s=\"form1\">\n");
                p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
                p.Append("<table><tr><td><input name=\"NewSidebar\" type=\"text\"></td><td><input class=\"formbutton\" type=\"submit\" value=\"Add New\" s=\"Submit\"></td></tr></table>\n");
                p.Append("<input type=\"hidden\" s=\"action\" value=\"\">\n");
                p.Append("</form>\n");
            }
            else
            {
                // Get Sidebar Details
                string strSidebar = m_objApp.ifHSApp.GetINISetting("sidebars", strSelectedSidebar, "", clsIPPhoneXMLApp.CFG_FILENAME);

                // Sidebar Details Form
                p.Append("<form method=\"post\" s=\"form1\">\n");
                p.Append("<table id=\"SidebarTable\" border=\"0\" cellspacing = \"1\" cellpadding = \"8\">\n<tr>\n");
                p.Append("<tr><td class=\"tableheader\" align=center colspan=4>Sidebar Setup: " + strSelectedSidebar + "</td></tr>\n");

                p.Append("<tr><td class=\"tablecolumn\">Name</td>\n");
                p.Append("<td class=\"tablecolumn\">Type</td>\n");
                p.Append("<td class=\"tablecolumn\">Target</td>\n");
                p.Append("<td class=\"tablecolumn\">Parameter</td></tr>\n");

                string[] arrSidebar = strSidebar.Split('\t');

                int i = 1;
                foreach (string strItem in arrSidebar)
                {
                    string[] arrItem = strItem.Split('|');
                    p.Append("<tr>\n");
                    p.Append("<td class=" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "><input name=Name" + i + " type=text value=\"" + arrItem[0] + "\"></td>\n");
                    p.Append("<td class=" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "><select name=Type" + i + ">\n");
                    string strOptVal;
                    if (arrItem.Length > 2) strOptVal = arrItem[2];
                    else strOptVal = "";
                    p.Append("<option " + (strOptVal == "Value" ? "selected" : "") + ">Value</option>\n");
                    p.Append("<option " + (strOptVal == "String" ? "selected" : "") + ">String</option>\n");
                    p.Append("<option " + (strOptVal == "Device" ? "selected" : "") + ">Device</option>\n");
                    p.Append("<option " + (strOptVal == "Thermostat" ? "selected" : "") + ">Thermostat</option>\n");
                    p.Append("</select></td>\n");
                    p.Append("<td class=" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "><input name=Target" + i + " type=text value=\"" + ((arrItem.Length > 2) ? arrItem[2] : "") + "\"></td>\n");
                    p.Append("<td class=" + ((i % 2) == 1 ? "tableroweven" : "tablerowodd") + "><input name=Param" + i + " type=text value=\"" + ((arrItem.Length > 3) ? arrItem[3] : "") + "\"></td></tr>\n");
                    i++;
                }

                p.Append("</table>");
                p.Append("<a id=\"myLink\" title=\"Add a new button\" href=\"#\" onclick=\"addRow('SidebarTable');return false;\">Add New Button</a>  | ");
                p.Append("<a id=\"myLink\" title=\"Delete selected buttons from the list\" href=\"#\" onclick=\"deleteRow('SidebarTable');return false;\">Delete Selected Buttons</a><br><br>\n");

                p.Append("<input type=\"hidden\" name=\"Sidebar\" value=\"" + strSidebar + "\">\n");
                p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
                p.Append("<p><input class=\"formbutton\" type=\"submit\" value=\"Save\" s=\"Submit\"></p>\n");
                p.Append("<input type=\"hidden\" s=\"action\" value=\"\">\n");
                p.Append("</form>\n");

                // Delete screen button
                p.Append("<form method=\"post\" s=\"form2\" onsubmit=\"return confirm('Are you sure you want to delete " + strSelectedSidebar + "?');\">");
                p.Append("<input type=\"hidden\" name=\"ref_page\" value=\"" + link + "\">\n");
                p.Append("<input type=\"hidden\" name=\"action\" value=\"delete\">\n");
                p.Append("<td><input class=\"formbutton\" type=\"submit\" value=\"Delete\" s=\"Submit\"></td></tr></table>\n");
                p.Append("</form>\n");
            }

            //foreach (string listitem in arrScreens)
            //{
            //    string[] arrlistitem = listitem.Split('=');
            //    p.Append("<option value=\"" + arrlistitem[0] + "\" " + (cfg_sExpireDest == arrlistitem[0] ? "selected" : "") + ">" + arrlistitem[1] + "</option>");
            //}


            return p.ToString();
        }
        
        public string PagePut(ref string sFieldList)
        {
            string[] sList = sFieldList.Split('&');
            string pg;
            string dest_pg = "";
            Dictionary<string,string> dctParams = new Dictionary<string,string>();

            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PagePut '" + sFieldList + "'");
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb::PagePut sList count '" + sList.GetUpperBound(0) + "'");

            foreach (string sl in sList)
            {
                string[] sListParams = sl.Split('=');
                if (!dctParams.ContainsKey(sListParams[0]))
                {
                    dctParams.Add(sListParams[0], sListParams[1]);
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PagePut: adding key '" + sListParams[0] + "', value '" + sListParams[1] + "'");
                }
                else
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PagePut: duplicate key '" + sListParams[0] + "', value '" + sListParams[1] + "'");
            }


            if (dctParams.TryGetValue("page", out pg) == true)
            {
                switch (pg)
                {
                    case "1":
                        PutSetupPage(dctParams);
                        break;
                    case "2":
                        PutDevicesPage(dctParams);
                        break;
                    case "3":
                        PutScreensPage(dctParams);
                        break;
                    case "4":
                        PutScreenDetailPage(dctParams);
                        dest_pg = "ipphonexml_config?page=3";
                        return GenPage(ref dest_pg);
                    case "5":
                        PutSidebarPage(dctParams);
                        break;
                    default:
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "PagePut: invalid page value: '" + pg + "'");
                        break;
                }
            }
            else
            {
                PutSetupPage(dctParams);
            }
            return dest_pg;
        }

        public void PutSetupPage(Dictionary<string, string> dctParams)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "Executing: PutSetupPage(" + dctParams.ToString() + ")");

            // Save settings submitted in requesting page
            SaveSettings(dctParams, "global", "loglevel");
            SaveSettings(dctParams, "global", "AppTitle");
            SaveSettings(dctParams, "phonesystem0", "hosttype");
            SaveSettings(dctParams, "phonesystem0", "ipaddr");
            SaveSettings(dctParams, "phonesystem0", "username");
            SaveSettings(dctParams, "phonesystem0", "password");

            // Reload settings
            m_objApp.Initialize();

            // Redraw requesting page
            //BuildSetupPage();

        }

        public void PutDevicesPage(Dictionary<string, string> dctParams)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.PutDevicesPage: Starting...");

            // Create devices in HS that were checked by user
            foreach (KeyValuePair<string, string> kvp in dctParams)
            {
                // Only process this kvp if it is a device identifier
                if (kvp.Key.StartsWith("device"))
                {
                    string devName = kvp.Value;
                    foreach (KeyValuePair<string, string> kvp2 in dctParams)
                    {
                        if (kvp2.Key.StartsWith("name") && kvp2.Key.EndsWith(kvp.Value))
                            devName = kvp2.Value;
                    }

                    // If device friendly name is empty (not provided), set to IOMisc value
                    if (devName == "")
                        devName = kvp.Value;

                    // Cleanup spaces being converted to + char
                    devName = devName.Replace("+", " ");

                    // Do add phone
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsHSWeb.PutDevicesPage: Executing CreatePhone(" + kvp.Value + ")");
                    m_objApp.CreatePhone(devName, kvp.Value);
                }
            }
            // Redraw requesting page
            //BuildDevicesPage();
            
        }

        public void PutScreensPage(Dictionary<string, string> dctParams)
        {
            string screen;

            // If Screen parameter exists, delete screen
            // TODO: I don't think this does anything! remove?
            dctParams.TryGetValue("screen", out screen);
            if (screen != "")
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PutScreensPage: Delete Screen '" + screen + "'");
            }

            //BuildScreenDetailPage("");
        }

        public void PutScreenDetailPage(Dictionary<string, string> dctParams)
        {
            // Get post parameters
            string action, screen;
            dctParams.TryGetValue("action", out action);
            dctParams.TryGetValue("screen", out screen);
            
            // Check to see if 'delete' action was requested
            if (action == "delete")
            {
                m_objApp.ifHSApp.ClearINISection("screen-" + screen, "hspi_ipphonexml.ini");
                string cfg_file = m_objApp.ifHSApp.GetAppPath() + "\\Config\\hspi_ipphonexml.ini";
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PutScreenDetailPage: Config file is '" + cfg_file);
                string strCurLine;
                string n = "";
                StreamReader sr = File.OpenText(cfg_file);
                while ((strCurLine = sr.ReadLine()) != null)
                {
                    if (!strCurLine.StartsWith(screen + "=") && !strCurLine.Contains("[screen-" + screen + "]"))
                    {
                        n += strCurLine + Environment.NewLine;
                    }
                }
                sr.Close();
                File.WriteAllText(cfg_file, n);
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "PutScreenDetailPage: Screen '" + screen + "' has been deleted");
            }

            else
            {
                // If screen value does not exist, create as new screen
                if (screen == "")
                {
                    try  // Construct and add new parameter for new screen
                    {
                        string title;
                        dctParams.TryGetValue("NewScreenName", out screen);
                        // If screen name is blank, throw error
                        if (screen == "")
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "PutScreenDetailPage: Screen name cannot be blank");
                            return;
                        }
                        // If screen name is "Index", throw error
                        if (screen == "Index")
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "PutScreenDetailPage: Screen name cannot be 'Index'");
                            return;
                        }
                        dctParams.TryGetValue("NewScreenTitle", out title);
                        dctParams.Add(screen, title);
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "PutScreenDetailPage: Creating new screen '" + screen + "'");
                    }
                    catch
                    {
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "PutScreenDetailPage: Failed to create new screen");
                        return;
                    }
                }

                // Format custom softkey string for settings
                string strSoftkeys = "";
                string s;
                for (int i = 1; i < 10; i++)
                {
                    if (dctParams.TryGetValue("softkey_label_" + i, out s))
                    {
                        strSoftkeys += s;
                        strSoftkeys += "_";
                        dctParams.TryGetValue("softkey_action_" + i, out s);
                        strSoftkeys += s;
                        strSoftkeys += "|";
                    }
                }
                dctParams.Add("Softkeys", strSoftkeys);

                // Save settings submitted in requesting page
                if (screen != "Index")
                    SaveSettings(dctParams, "screens", screen);
                SaveSettings(dctParams, "screen-" + screen, "ScreenType");
                SaveSettings(dctParams, "screen-" + screen, "ExpireTime");
                SaveSettings(dctParams, "screen-" + screen, "ExpireDest");
                SaveSettings(dctParams, "screen-" + screen, "CloseDest");
                SaveSettings(dctParams, "screen-" + screen, "Softkeys");
                SaveSettings(dctParams, "screen-" + screen, "TimeFormat");
                SaveSettings(dctParams, "screen-" + screen, "DateFormat");
                SaveSettings(dctParams, "screen-" + screen, "Location1");
                SaveSettings(dctParams, "screen-" + screen, "Location2");
                SaveSettings(dctParams, "screen-" + screen, "GroupBy");
                SaveSettings(dctParams, "screen-" + screen, "EventGroup");
                SaveSettings(dctParams, "screen-" + screen, "ThermType");
                SaveSettings(dctParams, "screen-" + screen, "ThermDevice");
                SaveSettings(dctParams, "screen-" + screen, "Refresh");
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "PutScreenDetailPage: Configuration saved for screen '" + screen + "'");
            }
            
            // Redraw requesting page
            //BuildScreensPage();
        }

        public void PutSidebarPage(Dictionary<string, string> dctParams)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "Executing: PutSidebarPage(" + dctParams.ToString() + ")");

            string strNewSidebar = "", strSidebar, action;
            dctParams.TryGetValue("action", out action);
            dctParams.TryGetValue("NewSidebar", out strNewSidebar);

            // Check to see if 'delete' action was requested
            if (action == "delete")
            {
                dctParams.TryGetValue("Sidebar", out strSidebar);
                // Convert inival to Object for HS
                object inival_null = (object)null;
                // Delete INI setting by passing Null as save value
                m_objApp.ifHSApp.SaveINISetting("sidebars", strSidebar, ref inival_null, clsIPPhoneXMLApp.CFG_FILENAME);
            }
            else
            {
                if (strNewSidebar == "")
                {
                    // Format config strings from submission
                    string strName, strType, strTarget, strParam;
                    string strConfig = "";
                    dctParams.TryGetValue("Sidebar", out strSidebar);
                    for (int i = 1; i <= 3; i++)
                    {
                        dctParams.TryGetValue("Name" + i, out strName);
                        dctParams.TryGetValue("Type" + i, out strType);
                        dctParams.TryGetValue("Target" + i, out strTarget);
                        dctParams.TryGetValue("Param" + i, out strParam);

                        strConfig += strConfig + strName + "|" + strType + "|" + strTarget + "|" + strParam + "\t";
                        dctParams.Add(strSidebar, strConfig);
                    }
                }
                else
                {
                    strSidebar = strNewSidebar;
                    dctParams.Add(strSidebar, "");
                }

                // Save settings submitted in requesting page
                SaveSettings(dctParams, "sidebars", strSidebar);
            }

            // Redraw requesting page
            //BuildSetupPage();

        }

        // Create the in-line HTML menu that lets the user select which attirbute will be set-up
        private string GenLinksMenu()
        {
            StringBuilder p = new StringBuilder();

            p.Append(@"<p>");
            p.Append(@"<A href=""/" + link + @"?page=1"">System Setup</A>");
            p.Append(@"&nbsp;| <A href=""/" + link + @"?page=2"">Device Management</A>");
            p.Append(@"&nbsp;| <A href=""/" + link + @"?page=3"">Configure Screens</A>");
            //p.Append(@"&nbsp;| <A href=""/" + link + @"?page=5"">Sidebar Items</A>");
            p.Append(@"</p>");

            return p.ToString();
        }

        private void SaveSettings(Dictionary<string, string> dctParams, string inisec, string inikey)
        {
            // Define destination string for retrieval of POST values
            string inival;
            if (dctParams.TryGetValue(inikey, out inival) == true)
            {
                // Remove + from form data
                inival = inival.Replace("+", " ");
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
