HSPI_IPPhoneXML Beta Train README
=================================

Current SVN Changes since last Beta
-----------------------------------
- NONE


Current SVN Known Issues
------------------------
- NONE


~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 Current Beta is 0.9.4433.463 (2012-02-20)
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Requirements
------------
- Cisco IP Phone firmware 8.3(2) or higher
- One of the following backend systems is required:
	* Cisco Communications Manager Express (CME) 7.1 or later
	* Cisco Communications Manager (CallManager) 8.0 or later

	
New in this release
-------------------
- Updated ipphonexml.aspx to automatically refresh home screen every 15 seconds instead of
  closing it after 90 seconds as a workaround to push refresh not functioning properly
- Added "Status" column to Device Management page to display current registration status
- Resolved issue where Device IP lookup functions were failing and preventing HomeSeer from
  sending Push requests to phones
- Added functionality to support "Send Message" and "Play Audio" actions from HS Events


Known Issues
------------
- The Plugin UI Status screen (within HomeSeer) does not display registered devices.  Using the
  "Device Management" screen to view registered IP Phones and add them as HS devices works fine.
- Functions submitted from ASPX page fail with "System.NullReferenceException: Object reference
  not set to an instance of an object" error while the same functions executed from HS plugin side
  work perfectly fine. It appears to be related to a singleton instance being used in the plugin.
- Device Status display in HS does not reflect the device state due to the above issue.
- The "Send Alert Message", "Play Audio File", and "Backlight Functions" HS event actions are 
  currently non-functional.
- Submitting an action to a specific phone does not work, only "All Phones" has any effect


Installation Instructions
-------------------------
  Simply extract the ZIP file to your HomeSeer installation directory.  Once complete, the
HSPI.IPPhoneXML.dll file should exist within the HomeSeer base directory, and the ipphonexml.aspx
file should exist in the html\ directory.

Follow the instructions found within the Wiki guides to configure the plugin and your telephony system:
https://sourceforge.net/apps/mediawiki/ipphonexml/index.php?title=Plugin_Installation_and_Initial_Setup

  
Previous Releases
-----------------
0.9.4426.37548 (2012-02-13)
- Added Cisco CallManager host type in "System Setup" configuration page, and necessary functions
  to support Cisco CallManager AXL API as an integration method
- Updated phone system integration routines to show all configured phones instead of devices that
  are currently registered to the system
- Resolved issue with CME integration where having more than 6 devices in the reponse would
  overload the CME-XML service buffer and cause a failure

0.9.4363.42132 (2011-12-11)
- Resolved issue with AXL configuration not being used from ini file, values were hard-coded.

0.9.4362.29934 (2011-12-11)
- Added (incomplete) functions to permit phones to communicate their current status to the HS
  plugin, which will allow it to prevent the un-desired push of the phone UI while in a call or
  using the XML user interface.
- Massive re-work (also incomplete) across all classes to modify singleton instance behaviour in
  attempt to resolve ASP interconnetion issues discovered while attempting to implement the
  previous item.  See known issues.

0.9.4075.41480 (2011-02-28)
- Resolve issue with missing triggers and actions from within HS

0.9.4058.345  (2011-02-15)
- Initial public release supporting plugin architecture and native webserver