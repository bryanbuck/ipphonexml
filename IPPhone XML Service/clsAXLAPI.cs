using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using System.Web;
using System.Net;
using System.IO;
using Scheduler;
using Scheduler.Classes;

namespace HSPI_IPPHONEXML
{
    [Serializable]
    class clsAXLAPI
    {
        #region "  Enumerations and Constants   "
        //	Define configuration filename
        public const string CFG_FILENAME = "hspi_ipphonexml.ini";

        #endregion

        #region "  Structures  "
        // Define AXLPhones
        public struct AXLPhone
        {
            public int DevID;
            public string DevName;
            public string Description;
            public string Model;
            public string IPAddress;
            public string Status;
            public AXLPhone(int devID, string devname, string description, string model, string ipaddress, string status)
            {
                DevID = devID;
                DevName = devname;
                Description = description;
                Model = model;
                IPAddress = ipaddress;
                Status = status;
            }
        }
        #endregion

        #region "  Members  "
        // Get present instance of clsIPPhoneXMLApp
        private clsIPPhoneXMLApp m_objApp = clsIPPhoneXMLApp.GetInstance();
        #endregion

        #region " Accessor Methods for Configuration "
        private string AxlIPAddr
        {
            get
            {
                string sCfgElement;
                sCfgElement = m_objApp.ifHSApp.GetINISetting("phonesystem0", "ipaddr", "", CFG_FILENAME);
                if (sCfgElement != "")
                    return sCfgElement;
                else
                    return "0.0.0.0";
            }
        }

        private string AxlUsername
        {
            get
            {
                string sCfgElement;
                sCfgElement = m_objApp.ifHSApp.GetINISetting("phonesystem0", "username", "", CFG_FILENAME);
                if (sCfgElement != "")
                    return sCfgElement;
                else
                    return "";
            }
        }

        private string AxlPassword
        {
            get
            {
                string sCfgElement;
                sCfgElement = m_objApp.ifHSApp.GetINISetting("phonesystem0", "password", "", CFG_FILENAME);
                if (sCfgElement != "")
                    return sCfgElement;
                else
                    return "";
            }
        }

        private string AxlHostType
        {
            get
            {
                string sCfgElement;
                sCfgElement = m_objApp.ifHSApp.GetINISetting("phonesystem0", "hosttype", "", CFG_FILENAME);
                if (sCfgElement != "")
                    return sCfgElement;
                else
                    return "";
            }
        }
        #endregion

        #region "  Public Methods  "
        public List<string> GetCiscoPhoneIPs(string DevQuery)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetCiscoPhoneIPs: Requesting IP address(es) for " + DevQuery);

            // Initialize IP Address List
            List<string> ipList = new List<string>();

            // If DevQuery is --All Phones-- perform List function first, otherwise just get single device IP
            if (DevQuery == "--All Phones--")
            {
                // Get Complete list of phones
                List<String> DevList = GetDeviceList();

                // Run through DevList and query each device for it's IP address
                foreach (string device in DevList)
                {
                    // Get phone object for device
                    AXLPhone phone = GetDeviceDetails(device, false);

                    // If IP address exists for object, store it in the list
                    if (phone.IPAddress.Length > 2)
                        ipList.Add(phone.IPAddress);
                }
            }
            else
            {
                // Get phone object for device query
                AXLPhone phone = GetDeviceDetails(DevQuery, false);

                // Get Phone IP address from Object and store in list
                ipList.Add(phone.IPAddress);
            }

            // Return list of IP addresses
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetCiscoPhoneIPs: " + ipList.Count.ToString() + " IP addresses returned.");
            return ipList;
        }

        /* Sample code for using XPath instead of XML methods
        public string GetCiscoPhoneByIP(string ip_addr, clsIPPhoneXMLApp test_objApp)
        {
            XmlDocument xmldoc = new XmlDocument();
            // Get XML Document for processing
            try
            {
                string xmldata = CME_AXLgetDeviceRequest("all");
                xmldoc.LoadXml(xmldata);
            }
            catch (Exception e)
            {
                test_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI.GetCiscoPhoneByIP(" + ip_addr + "): Error loading AXL data [" + e + "]");
            }

            try
            {
                // Create XML Node List of IP Addresses
                XPathNavigator navigator = xmldoc.CreateNavigator();

                try
                {
                    // Get Device Name using IP Address
                    XPathNavigator node = navigator.SelectSingleNode("/response/ISDevices/ISDevice/ISDevName[/response/ISDevices/ISDevice/ISDevAddr/Xipv4Address='" + ip_addr + "']");

                    // Return DeviceName
                    if (node.InnerXml != null)
                        return node.InnerXml;
                    else
                        return "NullError";
                }
                catch (Exception e)
                {
                    test_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "GetCiscoPhoneByIP(" + ip_addr + "): Error selecting XPathNavigator Node [" + e + "]");
                    return "Error";
                }
            }
            catch (Exception e)
            {
                test_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "GetCiscoPhoneByIP(" + ip_addr + "): Error creating XPathNavigator [" + e + "]");
                return "Error";
            }
        }
        
        public XPathNavigator GetCiscoPhones()
        {
            // Initialize Variables
            XmlDocument xmlDoc = new XmlDocument();

            // Get XML Document for processing
            string xmldata = CME_AXLRequest();
            xmlDoc.LoadXml(xmldata);

            // Create XML Node List of IP Addresses
            XPathNavigator navigator = xmlDoc.CreateNavigator();

            // Return XML Node List data
            return navigator;

        }
        */

        public List<string> GetDeviceList()  // In future, add ability to get list for a specific phone system
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: Starting...");

            // Initialize Variables
            XmlDocument xmlDoc = new XmlDocument();
            String axltagname = "NULL";

            // Create item list
            List<string> itemList = new List<string>();

            // Based on host type, perform requested lookup
            switch (AxlHostType)
            {
                case "CME":
                    {
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: Configured host type is CME");

                        // Get XML Document for processing
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: Calling CME_AXLgetDeviceRequest(\"all\")...");
                        string xmldata = SubmitCMEReq("all");
                        xmlDoc.LoadXml(xmldata);
                        axltagname = "ISDevName";
                                                
                    }
                    break;

                case "UCM":
                    {
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: Configured host type is UCM");

                        // Format Xml request
                        string strRequestXml = "<SOAP-ENV:Envelope";
                        strRequestXml += " xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"";
                        strRequestXml += " xmlns:SOAP-ENC=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                        strRequestXml += " xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"";
                        strRequestXml += " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\n";
                        strRequestXml += "<SOAP-ENV:Body>\n";
                        strRequestXml += "<axl:listPhone xmlns:axl=\"http://www.cisco.com/AXL/API/8.5\"";
                        strRequestXml += " xsi:schemaLocation=\"http://www.cisco.com/AXL/API/8.5 http://ccmserver/schema/axlsoap.xsd\"";
                        strRequestXml += " sequence=\"1\">";
                        strRequestXml += "<searchCriteria>";
                        strRequestXml += "<name>SEP%</name>";
                        strRequestXml += "</searchCriteria>";
                        strRequestXml += "<returnedTags>";
                        strRequestXml += "<name/>";
                        strRequestXml += " </returnedTags>";
                        strRequestXml += "</axl:listPhone>";
                        strRequestXml += "</SOAP-ENV:Body>\n";
                        strRequestXml += "</SOAP-ENV:Envelope>\n";

                        string strUrl = "https://" + AxlIPAddr + ":8443/axl/";

                        // Get XML Document for processing
                        string xmldata = SubmitUCMReq(strRequestXml, strUrl);
                        xmlDoc.LoadXml(xmldata);
                        axltagname = "name";
                    }
                    break;
            }
            // Convert resulting XML data into XmlNodeList for processing
            XmlNodeList axlnodelist = xmlDoc.GetElementsByTagName(axltagname);

            // Run through each XmlNode in NodeList and add the contained device names into a List object
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: " + axlnodelist.Count + " devices returned");
            foreach (XmlNode item in axlnodelist)
            {
                itemList.Add(item.InnerText);
            }
            
            return itemList;
        }

        public AXLPhone GetDeviceDetails (string query, bool config)  // Returns all information for a single device, in future let's support multiple devices
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: Querying for \"" + query + "\"");

            // Initialize Variables
            AXLPhone phone = new AXLPhone();

            // Based on host type, perform requested lookup
            switch (AxlHostType)
            {
                case "CME":
                    {
                        // Define XML Document
                        XmlDocument xmlDoc = new XmlDocument();
                        
                        // Submit request for XML Document to CME
                        try
                        {
                            string xmldata = SubmitCMEReq(query);
                            xmlDoc.LoadXml(xmldata);
                        }
                        catch (Exception e)
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI.GetDeviceDetails: Error in response from CME AXL, query was \"" + query + "\"");
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsAXLAPI.GetDeviceDetails: Exception is: " + e);
                        }

                        // Store XML values in phone object (using only first result)
                        try
                        {
                            phone.DevName = xmlDoc.GetElementsByTagName("ISDevName")[0].InnerText;
                            phone.Model = xmlDoc.GetElementsByTagName("ISDevType")[0].InnerText;
                            phone.IPAddress = xmlDoc.GetElementsByTagName("Xipv4Address")[0].InnerText;
                            phone.Status = xmlDoc.GetElementsByTagName("ISDevStatus")[0].InnerText;
                        }
                        catch
                        {
                            phone.DevName = query;
                            phone.Model = "";
                            phone.IPAddress = " ";
                            phone.Status = "Unknown";
                        }
                    }
                    break;

                case "UCM":
                    {
                        // Define XML Documents
                        XmlDocument axlDoc = new XmlDocument();
                        XmlDocument risDoc = new XmlDocument();

                        // Format *RIS* Request
                        string strRequestXml = "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"";
                        strRequestXml += " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"";
                        strRequestXml += " xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">";
                        strRequestXml += "<SOAP-ENV:Body>";
                        strRequestXml += "<ns1:SelectCmDevice SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                        strRequestXml += " xmlns:ns1=\"http://schemas.cisco.com/ast/soap/\">";
                        strRequestXml += "<StateInfo xsi:type=\"xsd:string\"/>";
                        strRequestXml += "<CmSelectionCriteria href=\"#id0\"/>";
                        strRequestXml += "</ns1:SelectCmDevice>";
                        strRequestXml += "<multiRef id=\"id0\" soapenc:root=\"0\"";
                        strRequestXml += " SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                        strRequestXml += " xsi:type=\"ns2:CmSelectionCriteria\"";
                        strRequestXml += " xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                        strRequestXml += " xmlns:ns2=\"http://schemas.cisco.com/ast/soap/\">";
                        strRequestXml += "<MaxReturnedDevices xsi:type=\"xsd:unsignedInt\">200</MaxReturnedDevices>";
                        strRequestXml += "<Class xsi:type=\"xsd:string\">Phone</Class>";
                        strRequestXml += "<Model xsi:type=\"xsd:unsignedInt\">255</Model>";
                        strRequestXml += "<Status xsi:type=\"xsd:string\">Any</Status>";
                        strRequestXml += "<NodeName xsi:type=\"xsd:string\" xsi:nil=\"true\"/>";
                        if (query.StartsWith("SEP"))
                            strRequestXml += "<SelectBy xsi:type=\"xsd:string\">Name</SelectBy>";
                        else
                            strRequestXml += "<SelectBy xsi:type=\"xsd:string\">IpAddress</SelectBy>";
                        strRequestXml += "<SelectItems soapenc:arrayType=\"ns2:SelectItem[1]\" xsi:type=\"soapenc:Array\">";
                        strRequestXml += "<item href=\"#id1\"/>";
                        strRequestXml += "</SelectItems>";
                        strRequestXml += "</multiRef>";
                        strRequestXml += "<multiRef id=\"id1\" soapenc:root=\"0\"";
                        strRequestXml += " SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                        strRequestXml += " xsi:type=\"ns3:SelectItem\" xmlns:ns3=\"http://schemas.cisco.com/ast/soap/\"";
                        strRequestXml += " xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\">";
                        strRequestXml += "<Item xsi:type=\"xsd:string\">" + query + "</Item>";
                        strRequestXml += "</multiRef>";
                        strRequestXml += "</SOAP-ENV:Body>";
                        strRequestXml += "</SOAP-ENV:Envelope>";

                        string strRisUrl = "https://" + AxlIPAddr + ":8443/realtimeservice/services/RisPort";
                            
                        // Submit request to CUCM
                        try
                        {
                            string risdata = SubmitUCMReq(strRequestXml, strRisUrl);
                            risDoc.LoadXml(risdata);
                        }
                        catch (Exception e)
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI.GetDeviceDetails: Error in response from RisPort, query was \"" + query + "\"");
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsAXLAPI.GetDeviceDetails: Exception is: " + e);
                        }

                        // Store RisPort values in phone object
                        try
                        {
                            phone.DevName = risDoc.GetElementsByTagName("Name")[1].InnerText;
                            phone.Status = risDoc.GetElementsByTagName("Status")[0].InnerText;
                            phone.IPAddress = risDoc.GetElementsByTagName("IpAddress")[0].InnerText;
                            phone.Description = risDoc.GetElementsByTagName("Description")[0].InnerText;

                            // Convert RisPort device model codes to actual model names
                            switch (risDoc.GetElementsByTagName("Model")[0].InnerText)
                            {
                                case "115":
                                    phone.Model = "Cisco 7941";
                                    break;
                                case "119":
                                    phone.Model = "Cisco 7971";
                                    break;
                                case "308":
                                    phone.Model = "Cisco 7961";  // G-GE
                                    break;
                                case "309":
                                    phone.Model = "Cisco 7941";  // G-GE
                                    break;
                                case "365":
                                    phone.Model = "Cisco 7921";
                                    break;
                                case "404":
                                    phone.Model = "Cisco 7962";
                                    break;
                                case "434":
                                    phone.Model = "Cisco 7942";
                                    break;
                                case "435":
                                    phone.Model = "Cisco 7945";
                                    break;
                                case "436":
                                    phone.Model = "Cisco 7965";
                                    break;
                                case "437":
                                    phone.Model = "Cisco 7975";
                                    break;
                                case "484":
                                    phone.Model = "Cisco 7925";
                                    break;
                                case "493":
                                    phone.Model = "Cisco 9971";
                                    break;
                                case "537":
                                    phone.Model = "Cisco 9951";
                                    break;
                                case "540":
                                    phone.Model = "Cisco 8961";
                                    break;
                                case "577":
                                    phone.Model = "Cisco 7926";
                                    break;
                                case "30006":
                                    phone.Model = "Cisco 7970";
                                    break;
                                case "30016":
                                    phone.Model = "Cisco IP Communicator";
                                    break;
                                case "30018":
                                    phone.Model = "Cisco 7961";
                                    break;
                                default:
                                    phone.Model = "Unsupported (" + risDoc.GetElementsByTagName("Model")[0].InnerText + ")";
                                    break;
                            }
                        }
                        catch
                        {
                            phone.DevName = query;
                            phone.Status = "Unknown";
                            phone.IPAddress = " ";
                            phone.Description = "";
                            phone.Model = "";
                        }

                        // Format *AXL* Request
                        strRequestXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:ns=\"http://www.cisco.com/AXL/API/8.5\">";
                        strRequestXml += "    <soapenv:Header/>";
                        strRequestXml += "    <soapenv:Body>";
                        strRequestXml += "        <ns:getPhone sequence=\"?\">";
                        strRequestXml += "            <name>" + phone.DevName + "</name>";
                        strRequestXml += "        </ns:getPhone>";
                        strRequestXml += "    </soapenv:Body>";
                        strRequestXml += "</soapenv:Envelope>";
                        /*strRequestXml = "<SOAP-ENV:Envelope";
                        strRequestXml += " xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"";
                        strRequestXml += " xmlns:SOAP-ENC=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                        strRequestXml += " xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"";
                        strRequestXml += " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\n";
                        strRequestXml += "<SOAP-ENV:Body>\n";
                        strRequestXml += "<axl:getPhone xmlns:axl=\"http://www.cisco.com/AXL/API/8.0\"";
                        strRequestXml += " xsi:schemaLocation=\"http://www.cisco.com/AXL/API/8.0 http://ccmserver/schema/axlsoap.xsd\"";
                        strRequestXml += " sequence=\"1\">";
                        strRequestXml += "<searchCriteria>";
                        strRequestXml += "<name>" + phone.DevName + "</name>";
                        strRequestXml += "</searchCriteria>";
                        strRequestXml += "<returnedTags>";
                        strRequestXml += "<name/>";
                        strRequestXml += " </returnedTags>";
                        strRequestXml += "</axl:getPhone>";
                        strRequestXml += "</SOAP-ENV:Body>\n";
                        strRequestXml += "</SOAP-ENV:Envelope>\n";*/

                        string strAxlUrl = "https://" + AxlIPAddr + ":8443/axl/";

                        // Submit AXL request to CUCM - only if we are requested by config page, and dev is not registered
                        if (config && phone.IPAddress == " ")
                        {
                            try
                            {
                                string axldata = SubmitUCMReq(strRequestXml, strAxlUrl);
                                axlDoc.LoadXml(axldata);

                            }
                            catch (Exception e)
                            {
                                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI.GetDeviceDetails: Error in response from AXL, query was \"" + query + "\"");
                                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Information, "clsAXLAPI.GetDeviceDetails: Exception is: " + e);
                            }

                            // Store AXL values in phone object
                            try
                            {
                                phone.Description = axlDoc.GetElementsByTagName("description")[0].InnerText;
                                phone.Model = axlDoc.GetElementsByTagName("model")[0].InnerText;
                            }
                            catch
                            {
                                phone.Description = "";
                                phone.Model = "";
                            }
                        }

                    }
                    break;
            }

            // Log results of API Request
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: returned device is " + phone.DevName);
            if (phone.IPAddress.Length > 2)
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: returned IP is " + phone.IPAddress);
            else
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: no IP address returned, the device is likely offline");

            return phone;
        }

        public void PushToCiscoPhone(string Device, string DestUrl, string DestUri1, int Priority)
        {
            try
            {
                // Create Class Object for AXL Request
                clsAXLAPI axlrequest = new clsAXLAPI();

                // Get list of phones to send request to
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.PushToCiscoPhone: Retrieving list of Phones");
                List<string> ipaddrlist = axlrequest.GetCiscoPhoneIPs(Device);

                // Build XML Request to send to IP Phones via Push
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.PushToCiscoPhone: Building XML Execute Request");
                string ciscoxmlrequest = "";
                ciscoxmlrequest += "<CiscoIPPhoneExecute>\n";
                ciscoxmlrequest += "<ExecuteItem Priority=\"" + Priority + "\" URL=\"" + DestUrl + "\"/>\n";
                if (DestUri1 != "")
                    ciscoxmlrequest += "<ExecuteItem Priority=\"" + Priority + "\" URL=\"" + DestUri1 + "\"/>\n";
                ciscoxmlrequest += "</CiscoIPPhoneExecute>\n";
                ciscoxmlrequest = "XML=" + System.Web.HttpUtility.UrlEncode(ciscoxmlrequest);

                // build request objects to pass the data/xml to the server
                byte[] buffer = Encoding.ASCII.GetBytes(ciscoxmlrequest);

                foreach (string ipAddr in ipaddrlist)
                {
                    // Create an AsyncOperation for taskId.
                    AsyncOperation asyncOp =
                        AsyncOperationManager.CreateOperation(ipAddr);

                    PushEventHandler workerDelegate = new PushEventHandler(ExecutePush);
                    workerDelegate.BeginInvoke(ipAddr, DestUrl, DestUri1, Priority, buffer, asyncOp, null, null);
                }
            }
            catch (Exception e)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Critical, "clsAXLAPI.PushToCiscoPhone: Exception Occured: " + e.ToString());
            }
        }

        #endregion

        #region "  Private Methods    "
        static private string EncodeTo64(string toEncode)
        {

            byte[] toEncodeAsBytes

                  = System.Text.ASCIIEncoding.ASCII.GetBytes(toEncode);

            string returnValue

                  = System.Convert.ToBase64String(toEncodeAsBytes);

            return returnValue;

        }

        private class BruteForcePolicy : System.Net.ICertificatePolicy
        {
            public bool CheckValidationResult(System.Net.ServicePoint sp, System.Security.Cryptography.X509Certificates.X509Certificate cert,
                    System.Net.WebRequest request, int problem)
            {
                return true;
            }
        }

        /*private class TrustAllCertificatePolicy : System.Net.ICertificatePolicy
        {
            public TrustAllCertificatePolicy()
            { }

            public bool CheckValidationResult(ServicePoint sp, X509Certificate cert, WebRequest req, int problem)
            {
                return true;
            }
        }*/

        private string SubmitCMEReq(string query)
        {
            // Build SOAP Request to send to CME
            string soaprequest = "";
            string url = "http://" + AxlIPAddr + "/ios_xml_app/cme";
            string response2 = "";

            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.SubmitCMEReq: Posting request to " + url);

            //soaprequest += "<SOAP-ENV:Envelope>\n";
            //soaprequest += "<SOAP-ENV:Body>\n";
            //soaprequest += "<axl >\n";
            soaprequest += "<request xsi:type=\"ISgetDevice\">\n";
            soaprequest += "<ISgetDevice>\n";
            if (query == "all")
                soaprequest += "<ISDevName>all</ISDevName>\n";
            else
                soaprequest += "<ISDevName>" + query + "</ISDevName>\n";
            soaprequest += "</ISgetDevice>\n";
            soaprequest += "</request>\n";
            //soaprequest += "</axl>\n";
            //soaprequest += "</SOAP-ENV:Body>\n";
            //soaprequest += "</SOAP-ENV:Envelope>\ncontent='text/xml'";

            // build request objects to pass the data/xml to the server
            try
            {
                byte[] buffer = Encoding.ASCII.GetBytes(soaprequest);
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                request.Credentials = new NetworkCredential(AxlUsername, AxlPassword);

                request.Method = "POST";
                request.ContentType = "text/xml";
                request.Accept = "text/xml";
                request.ContentLength = buffer.Length;

                Stream post = request.GetRequestStream();

                //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI::GetCiscoPhoneIPs::Sending XML Request as user " + cfg_username);
                post.Write(buffer, 0, buffer.Length);
                post.Close();

                //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI::GetCiscoPhoneIPs::Processing XML Response");
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                Stream responsedata = response.GetResponseStream();
                StreamReader responsereader = new StreamReader(responsedata);
                response2 += "<?xml version='1.0' encoding='iso-8859-1'?>\n";
                response2 += "<data xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:SOAP-ENV='http://www.w3.org/2001/XMLSchema-instance'>\n";
                response2 += "<SOAP-ENV:Envelope>\n";
                response2 += "<SOAP-ENV:Body>\n";
                response2 += "<axl>\n";
                response2 += responsereader.ReadToEnd();
                response2 += "</data>\n";

                // Create XmlDocument Object from raw XML Response data
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.SubmitCMEReq: Received " + response2.Length + " bytes in response");
                return response2;
            }
            catch (Exception e)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI.SubmitCMEReq: Error is " + e);
                return null;
            }
        }

        private string SubmitUCMReq(string strRequestXml, string strUrl)
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.SubmitUCMReq: Posting request to " + strUrl);
            string strXmlResponse = "";

            /* RAW SQL METHOD
            strAXLRequest += "<m:executeSQLQuery xmlns:m=\"http://www.cisco.com/AXL/API/8.0\" sequence=\"1234\"> ";
            strAXLRequest += "<m:sql> ";
            strAXLRequest += "SELECT name,description,tkmodel FROM device WHERE name LIKE 'SEP%' ";
            strAXLRequest += "</m:sql> ";
            strAXLRequest += "</m:executeSQLQuery> ";
            */

            /* RAW Headers (used request object instead)
            strHTTPHeader = "POST /axl/ HTTP/1.1\r\n";
            strHTTPHeader += "Host: localhost:8443\r\n";
            strHTTPHeader += "Accept: text/*\r\n";
            strHTTPHeader += "Authorization: Basic ";
            strHTTPHeader += getAuthorization() + "\r\n";
            strHTTPHeader += "Content-type: text/xml\r\n";
            strHTTPHeader += "SOAPAction: \"CUCM:DB ver=7.0\"\r\n";
            strHTTPHeader += "Content-length: ";
            // temporarily use the buffer to store the length of the request
            sprintf(buff, "%d", strAXLRequest.length());
            strHTTPHeader += buff;
            strHTTPHeader += "\r\nConnection: Keep-Alive";
            strHTTPHeader += "\r\n\r\n";
            // put the HTTP header and SOAP XML together
            buf = strHTTPHeader + strAXLRequest;
            */

            //soaprequest += "<SOAP-ENV:Envelope>\n";
            //soaprequest += "<SOAP-ENV:Body>\n";
            //soaprequest += "<axl:getPhone>\n";
            //soaprequest += "<phoneName>SEP222222222245</phoneName>\n";
            //soaprequest += "</axl:getPhone>\n";
            //soaprequest += "</SOAP-ENV:Body>\n";
            //soaprequest += "</SOAP-ENV:Envelope>\ncontent='text/xml'";

            // build request objects to pass the data/xml to the server
            try
            {
                // Override SSL Errors to https
                System.Net.ServicePointManager.CertificatePolicy = new BruteForcePolicy();

                // Create request object
                byte[] buffer = Encoding.ASCII.GetBytes(strRequestXml);
                HttpWebRequest request = WebRequest.Create(strUrl) as HttpWebRequest;
                request.Credentials = new NetworkCredential(AxlUsername, AxlPassword);

                request.Method = "POST";
                request.ContentType = "text/xml";
                request.Accept = "text/xml";
                request.ContentLength = buffer.Length;
                request.ProtocolVersion = System.Net.HttpVersion.Version10;
                request.Headers.Add("SOAPAction: \"CUCM:DB ver=8.5\"");
                request.KeepAlive = true;

                Stream post = request.GetRequestStream();

                //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI::GetCiscoPhoneIPs::Sending XML Request as user " + cfg_username);
                post.Write(buffer, 0, buffer.Length);
                post.Close();

                //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI::GetCiscoPhoneIPs::Processing XML Response");
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                Stream responsedata = response.GetResponseStream();
                StreamReader responsereader = new StreamReader(responsedata);
                strXmlResponse += responsereader.ReadToEnd();

                // Create XmlDocument Object from raw XML Response data
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.SubmitUCMReq: Received " + strXmlResponse.Length + " bytes in response");
                return strXmlResponse;
            }
            catch (Exception e)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI.SubmitUCMReq: Error is " + e);
                return null;
            }
        }

        private void ExecutePush(string ipAddr, string DestUrl, string DestUri1, int Priority, byte[] buffer, AsyncOperation asyncOp)
        {
            // Override SSL Errors to https
            System.Net.ServicePointManager.CertificatePolicy = new BruteForcePolicy();

            // Build Unique Request
            string url = "https://" + ipAddr + "/CGI/Execute";
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            request.Credentials = new NetworkCredential(AxlUsername, AxlPassword);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.Accept = "text/xml";
            request.ProtocolVersion = System.Net.HttpVersion.Version10;
            request.ContentLength = buffer.Length;

            // Send request to device
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.ExecutePush: Sending request to device at " + ipAddr);
            try
            {
                // Post request
                Stream post = request.GetRequestStream();
                post.Write(buffer, 0, buffer.Length);
                post.Close();

                // Read response
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                Stream responsedata = response.GetResponseStream();
                StreamReader responsereader = new StreamReader(responsedata);

                // Close open streams
                response.Close();
                responsedata.Close();
                responsereader.Close();
            }
            catch (Exception ex)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI.ExecutePush: Failed to send request to device at " + ipAddr + ": " + ex);
            }
        }

        private delegate void PushEventHandler(string ipAddr, string DestUrl, string DestUri1, int Priority, byte[] buffer, AsyncOperation asyncOp);

        #endregion
        
    }
}
