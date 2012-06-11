using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Text;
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
            public string DevType;
            public string IPAddress;
            public string Status;
            public AXLPhone(int devID, string devname, string description, string devtype, string ipaddress, string status)
            {
                DevID = devID;
                DevName = devname;
                Description = description;
                DevType = devtype;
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
            // Initialize IP Address List
            List<string> ipList = new List<string>();

            // If DevQuery is --All Phones-- perform List function first, otherwise just get single device IP
            if (DevQuery == "--All Phones--")
            {
                // Get Complete list of phones
                List<String> DevList = GetDeviceList();

                // For each phone device, get the IP address
                foreach (string device in DevList)
                {
                    // Get phone object for device query
                    AXLPhone phone = GetDeviceDetails("devByName", device);

                    // Get Phone IP address from Object and store in list
                    ipList.Add(phone.IPAddress);
                }
            }
            else
            {
                // Get phone object for device query
                AXLPhone phone = GetDeviceDetails("devByName", DevQuery);

                // Get Phone IP address from Object and store in list
                ipList.Add(phone.IPAddress);
            }

            return ipList;
        }

        public string GetCiscoPhoneByIP(string ip_addr, clsIPPhoneXMLApp test_objApp)
        {
            XmlDocument xmldoc = new XmlDocument();
            // Get XML Document for processing
            try
            {
                string xmldata = CME_AXLgetDeviceRequest("allTag");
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

        /* TEST CODE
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
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: Calling CME_AXLgetDeviceRequest(\"allTag\")...");
                        string xmldata = CME_AXLgetDeviceRequest("allTag");
                        xmlDoc.LoadXml(xmldata);
                        axltagname = "ISDevID";
                                                
                    }
                    break;

                case "UCM":
                    {
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: Configured host type is UCM");

                        // Get XML Document for processing
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: Calling UCM_AXLgetDeviceRequest(\"devListAll\",\"SEP%\")...");
                        string xmldata = UCM_AXLgetDeviceRequest("devListAll","SEP%");
                        xmlDoc.LoadXml(xmldata);
                        axltagname = "name";
                    }
                    break;
            }
            // Convert resulting XML data into XmlNodeList for processing
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: Compiling results into XmlNodeList...");
            XmlNodeList axlnodelist = xmlDoc.GetElementsByTagName(axltagname);

            // Run through each XmlNode in NodeList and add the contained device names into a List object
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceList: " + axlnodelist.Count + " devices returned");
            foreach (XmlNode item in axlnodelist)
            {
                itemList.Add(item.InnerText);
            }
            
            return itemList;
        }

        public AXLPhone GetDeviceDetails (string qry_type, string query)  // Returns all information for a single device, in future let's support multiple devices
        {
            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: Starting with parameters (" + qry_type + ", " + query + ")");

            // Initialize Variables
            XmlDocument xmlDoc = new XmlDocument();
            AXLPhone phone = new AXLPhone();

            // Based on host type, perform requested lookup
            try
            {
                switch (AxlHostType)
                {
                    case "CME":
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: Configured host type is CME");

                            // Get XML Document for processing
                            string xmldata = CME_AXLgetDeviceRequest(query);
                            xmlDoc.LoadXml(xmldata);

                            // DEBUG: Display results of API Request
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: returned device is " + xmlDoc.GetElementsByTagName("ISDevName")[0].InnerText);
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: returned IP is " + xmlDoc.GetElementsByTagName("Xipv4Address")[0].InnerText);

                            // Extract XML values from XMLNodeList (using only first result)
                            phone.DevName = xmlDoc.GetElementsByTagName("ISDevName")[0].InnerText;
                            phone.DevType = xmlDoc.GetElementsByTagName("ISDevType")[0].InnerText;
                            phone.IPAddress = xmlDoc.GetElementsByTagName("Xipv4Address")[0].InnerText;
                            phone.Status = xmlDoc.GetElementsByTagName("ISDevStatus")[0].InnerText;
                        }
                        break;

                    case "UCM":
                        {
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: Configured host type is UCM");

                            // Get XML Document for processing
                            string xmldata = UCM_AXLgetDeviceRequest(qry_type, query);
                            xmlDoc.LoadXml(xmldata);

                            // DEBUG: Display results of API Request
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: returned device is " + xmlDoc.GetElementsByTagName("Name")[1].InnerText);
                            m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.GetDeviceDetails: returned IP is " + xmlDoc.GetElementsByTagName("IpAddress")[0].InnerText);

                            // Extract XML values from XMLNodeList (using only first result), OR if xmlDoc is NULL, return unknown status
                            if (xmlDoc != null)
                            {
                                phone.DevName = xmlDoc.GetElementsByTagName("Name")[1].InnerText;
                                phone.Description = xmlDoc.GetElementsByTagName("Description")[0].InnerText;
                                phone.DevType = xmlDoc.GetElementsByTagName("Product")[0].InnerText;
                                phone.Status = xmlDoc.GetElementsByTagName("Status")[0].InnerText;
                                phone.IPAddress = xmlDoc.GetElementsByTagName("IpAddress")[0].InnerText;
                            }
                            else
                            {
                                phone.DevName = query;
                                phone.Status = "Unknown";
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI.GetDeviceDetails: Failed to get device for " + query + " [" + ex + "]");
            }

            return phone;
        }

        public String GetDevicesRawXml()
        {
            // Initialize Variables
            XmlDocument xmlDoc = new XmlDocument();
            String xmldata;
            // Based on host type, perform requested lookup
            switch (AxlHostType)
            {
                case "CME":
                    // Get XML Document for processing
                    xmldata = CME_AXLgetDeviceRequest("allTag");
                    xmlDoc.LoadXml(xmldata);
                    break;

                case "UCM":
                    // Get XML Document for processing
                    xmldata = UCM_AXLgetDeviceRequest("devListAll","SEP%");
                    //xmlDoc.LoadXml(xmldata);
                    break;

                default:
                    xmldata = "NULL";
                    break;
            }

            return xmldata;
        }

        /*
        public IEnumerator GetCiscoPhones()
        {
            // Get XML Document for processing
            XmlDocument xmlDoc = GetCMEDevices();

            XmlNode root = xmlDoc.DocumentElement;
            IEnumerator ienum = root.GetEnumerator();
            
            // Return IEnumerator
            return ienum;

        }
        */

        public void PushToCiscoPhone(string Device, string DestUrl, int Priority)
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
                ciscoxmlrequest += "</CiscoIPPhoneExecute>\n";
                ciscoxmlrequest = "XML=" + System.Web.HttpUtility.UrlEncode(ciscoxmlrequest);

                // build request objects to pass the data/xml to the server
                byte[] buffer = Encoding.ASCII.GetBytes(ciscoxmlrequest);

                foreach (string ipAddr in ipaddrlist)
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

                    Stream post = request.GetRequestStream();

                    post.Write(buffer, 0, buffer.Length);
                    post.Close();

                    // Send request to device
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.PushToCiscoPhone: Sending request to device at " + ipAddr);
                    try
                    {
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
                        m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Warning, "clsAXLAPI.PushToCiscoPhone: Failed to send request: " + ex);
                    }
                }
            }
            catch (Exception e)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "PushToCiscoPhone(): Exception Occured: " + e.ToString());
            }
        }

        public void PushUserInput(string Function, string Input, string Target)
        {
            try
            {
                // Build XML Request to send to IP Phone via Push
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI.PushUserInput: Starting with parameters (" + Function + ", " + Input + ", " + Target + ")");
                string ciscoxmlrequest = "";
                ciscoxmlrequest += "<CiscoIPPhoneExecute>\n";
                switch (Function)
                {
                    case "dial":
                        ciscoxmlrequest += "<ExecuteItem Priority=\"0\" URL=\"Init:Services\"/>\n";
                        ciscoxmlrequest += "<ExecuteItem Priority=\"0\" URL=\"Key:KeyPad" + Input + "\"/>\n";
                        break;
                }

                ciscoxmlrequest += "</CiscoIPPhoneExecute>\n";
                ciscoxmlrequest = "XML=" + System.Web.HttpUtility.UrlEncode(ciscoxmlrequest);

                // build request objects to pass the data/xml to the server
                byte[] buffer = Encoding.ASCII.GetBytes(ciscoxmlrequest);

                string url = "http://" + Target + "/CGI/Execute";
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                request.Credentials = new NetworkCredential(AxlUsername, AxlPassword);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Accept = "text/xml";
                request.ProtocolVersion = new Version("1.0");
                request.ContentLength = buffer.Length;

                Stream post = request.GetRequestStream();
                //IAsyncResult asyncResult = request.BeginGetRequestStream(null, null);
                //asyncResult.AsyncWaitHandle.WaitOne();

                //using (Stream requestStream = request.EndGetRequestStream(asyncResult))

                post.Write(buffer, 0, buffer.Length);
                post.Close();

                // DEBUG: Write to log
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PushUserInput(): Request sent to IP Phone " + Target);

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                Stream responsedata = response.GetResponseStream();
                StreamReader responsereader = new StreamReader(responsedata);

                // Close open streams
                response.Close();
                responsedata.Close();
                responsereader.Close();
            }
            catch (Exception e)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "PushToCiscoPhone(): Exception Occured: " + e.ToString());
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
        
        private string CME_AXLgetDeviceRequest(string query)
        {
            // Build SOAP Request to send to CME
            string soaprequest = "";
            string url = "http://" + AxlIPAddr + "/ios_xml_app/cme";
            string response2 = "";

            //soaprequest += "<SOAP-ENV:Envelope>\n";
            //soaprequest += "<SOAP-ENV:Body>\n";
            //soaprequest += "<axl >\n";
            soaprequest += "<request xsi:type=\"ISgetDevice\">\n";
            soaprequest += "<ISgetDevice>\n";
            if (query == "allTag")
                soaprequest += "<ISDevName>allTag</ISDevName>\n";
            else
                soaprequest += "<ISDevID>" + query + "</ISDevID>\n";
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
                return response2;
            }
            catch (Exception e)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI::CME_AXLReuqest::Error is " + e);
                return null;
            }
        }

        private string UCM_AXLgetDeviceRequest(string qry_type, string query)
        {
            // Build AXL Request to send to UCM
            //string strHTTPHeader;         // HTTP/AXL Header
            string strAXLRequest = "";         // AXL Request
            string url = "";
            string response2 = "";

            // Build AXL Request

            switch (qry_type)
            {
                case "devListAll":  //Lookup ANY phone device in Database using AXL
                    url = "https://" + AxlIPAddr + ":8443/axl/";
                    strAXLRequest += "<SOAP-ENV:Envelope";
                    strAXLRequest += " xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"";
                    strAXLRequest += " xmlns:SOAP-ENC=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"";
                    strAXLRequest += " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\n";
                    strAXLRequest += "<SOAP-ENV:Body>\n";
                    strAXLRequest += "<axl:listPhone xmlns:axl=\"http://www.cisco.com/AXL/API/8.0\"";
                    strAXLRequest += " xsi:schemaLocation=\"http://www.cisco.com/AXL/API/8.0 http://ccmserver/schema/axlsoap.xsd\"";
                    strAXLRequest += " sequence=\"1\">";
                    strAXLRequest += "<searchCriteria>";
                    strAXLRequest += "<name>SEP%</name>";
                    strAXLRequest += "</searchCriteria>";
                    strAXLRequest += "<returnedTags>";
                    strAXLRequest += "<name/>";
                    strAXLRequest += " </returnedTags>";
                    strAXLRequest += "</axl:listPhone>";
                    strAXLRequest += "</SOAP-ENV:Body>\n";
                    strAXLRequest += "</SOAP-ENV:Envelope>\n";
                    break;

                case "devByName":  //Use Serrviceability to find device based on name
                    url = "https://" + AxlIPAddr + ":8443/realtimeservice/services/RisPort";
                    //strAXLRequest = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
                    strAXLRequest += "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"";
                    strAXLRequest += " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"";
                    strAXLRequest += " xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">";
                    strAXLRequest += "<SOAP-ENV:Body>";
                    strAXLRequest += "<ns1:SelectCmDevice SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xmlns:ns1=\"http://schemas.cisco.com/ast/soap/\">";
                    strAXLRequest += "<StateInfo xsi:type=\"xsd:string\"/>";
                    strAXLRequest += "<CmSelectionCriteria href=\"#id0\"/>";
                    strAXLRequest += "</ns1:SelectCmDevice>";
                    strAXLRequest += "<multiRef id=\"id0\" soapenc:root=\"0\"";
                    strAXLRequest += " SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xsi:type=\"ns2:CmSelectionCriteria\"";
                    strAXLRequest += " xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xmlns:ns2=\"http://schemas.cisco.com/ast/soap/\">";
                    strAXLRequest += "<MaxReturnedDevices xsi:type=\"xsd:unsignedInt\">200</MaxReturnedDevices>";
                    strAXLRequest += "<Class xsi:type=\"xsd:string\">Phone</Class>";
                    strAXLRequest += "<Model xsi:type=\"xsd:unsignedInt\">255</Model>";
                    strAXLRequest += "<Status xsi:type=\"xsd:string\">Any</Status>";
                    strAXLRequest += "<NodeName xsi:type=\"xsd:string\" xsi:nil=\"true\"/>";
                    strAXLRequest += "<SelectBy xsi:type=\"xsd:string\">Name</SelectBy>";
                    strAXLRequest += "<SelectItems soapenc:arrayType=\"ns2:SelectItem[1]\" xsi:type=\"soapenc:Array\">";
                    strAXLRequest += "<item href=\"#id1\"/>";
                    strAXLRequest += "</SelectItems>";
                    strAXLRequest += "</multiRef>";
                    strAXLRequest += "<multiRef id=\"id1\" soapenc:root=\"0\"";
                    strAXLRequest += " SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xsi:type=\"ns3:SelectItem\" xmlns:ns3=\"http://schemas.cisco.com/ast/soap/\"";
                    strAXLRequest += " xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\">";
                    strAXLRequest += "<Item xsi:type=\"xsd:string\">" + query + "</Item>";
                    strAXLRequest += "</multiRef>";
                    strAXLRequest += "</SOAP-ENV:Body>";
                    strAXLRequest += "</SOAP-ENV:Envelope>";
                    break;

                case "devByIP":  //Use Serrviceability to find device based on name
                    url = "https://" + AxlIPAddr + ":8443/realtimeservice/services/RisPort";
                    //strAXLRequest = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
                    strAXLRequest += "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"";
                    strAXLRequest += " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"";
                    strAXLRequest += " xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">";
                    strAXLRequest += "<SOAP-ENV:Body>";
                    strAXLRequest += "<ns1:SelectCmDevice SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xmlns:ns1=\"http://schemas.cisco.com/ast/soap/\">";
                    strAXLRequest += "<StateInfo xsi:type=\"xsd:string\"/>";
                    strAXLRequest += "<CmSelectionCriteria href=\"#id0\"/>";
                    strAXLRequest += "</ns1:SelectCmDevice>";
                    strAXLRequest += "<multiRef id=\"id0\" soapenc:root=\"0\"";
                    strAXLRequest += " SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xsi:type=\"ns2:CmSelectionCriteria\"";
                    strAXLRequest += " xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xmlns:ns2=\"http://schemas.cisco.com/ast/soap/\">";
                    strAXLRequest += "<MaxReturnedDevices xsi:type=\"xsd:unsignedInt\">200</MaxReturnedDevices>";
                    strAXLRequest += "<Class xsi:type=\"xsd:string\">Any</Class>";
                    strAXLRequest += "<Model xsi:type=\"xsd:unsignedInt\">255</Model>";
                    strAXLRequest += "<Status xsi:type=\"xsd:string\">Any</Status>";
                    strAXLRequest += "<NodeName xsi:type=\"xsd:string\" xsi:nil=\"true\"/>";
                    strAXLRequest += "<SelectBy xsi:type=\"xsd:string\">IpAddress</SelectBy>";
                    strAXLRequest += "<SelectItems soapenc:arrayType=\"ns2:SelectItem[1]\" xsi:type=\"soapenc:Array\">";
                    strAXLRequest += "<item href=\"#id1\"/>";
                    strAXLRequest += "</SelectItems>";
                    strAXLRequest += "</multiRef>";
                    strAXLRequest += "<multiRef id=\"id1\" soapenc:root=\"0\"";
                    strAXLRequest += " SOAP-ENV:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"";
                    strAXLRequest += " xsi:type=\"ns3:SelectItem\" xmlns:ns3=\"http://schemas.cisco.com/ast/soap/\"";
                    strAXLRequest += " xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\">";
                    strAXLRequest += "<Item xsi:type=\"xsd:string\">" + query + "</Item>";
                    strAXLRequest += "</multiRef>";
                    strAXLRequest += "</SOAP-ENV:Body>";
                    strAXLRequest += "</SOAP-ENV:Envelope>";
                    break;
            }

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
                byte[] buffer = Encoding.ASCII.GetBytes(strAXLRequest);
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                request.Credentials = new NetworkCredential(AxlUsername, AxlPassword);

                request.Method = "POST";
                request.ContentType = "text/xml";
                request.Accept = "text/xml";
                request.ContentLength = buffer.Length;
                request.ProtocolVersion = System.Net.HttpVersion.Version10;
                request.Headers.Add("SOAPAction: \"CUCM:DB ver=8.0\"");
                request.KeepAlive = true;

                Stream post = request.GetRequestStream();

                //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI::GetCiscoPhoneIPs::Sending XML Request as user " + cfg_username);
                post.Write(buffer, 0, buffer.Length);
                post.Close();

                //m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI::GetCiscoPhoneIPs::Processing XML Response");
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                Stream responsedata = response.GetResponseStream();
                StreamReader responsereader = new StreamReader(responsedata);
                response2 += responsereader.ReadToEnd();

                // Create XmlDocument Object from raw XML Response data
                return response2;
            }
            catch (Exception e)
            {
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "clsAXLAPI::UCM_AXLReuqest::Error is " + e);
                return null;
            }
        }
        #endregion
        
    }
}
