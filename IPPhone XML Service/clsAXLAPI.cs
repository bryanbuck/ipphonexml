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

        #region "  Members  "
        // Get present instance of clsIPPhoneXMLApp
        private clsIPPhoneXMLApp m_objApp = clsIPPhoneXMLApp.GetInstance();
        private XmlDocument m_objXMLDoc = new XmlDocument();
        
        #endregion

        #region " Accessor Methods for Configuration "
        private string AxlIPAddr
        {
            get
            {
                string sMessageText;
                sMessageText = m_objApp.ifHSApp.GetINISetting("axl", "ipaddr", "", CFG_FILENAME);
                if (sMessageText != "")
                    return sMessageText;
                else
                    return "192.168.2.1";
            }
        }

        #endregion
        
        private string CMEAXLRequest()
        {
            // Get configuration data from HS
            //string cfg_username = m_objApp.ifHSApp.GetINISetting("axl", "username", "", "hspi_ipphonexml.ini");
            //string cfg_password = m_objApp.ifHSApp.GetINISetting("axl", "password", "", "hspi_ipphonexml.ini");

            // Build SOAP Request to send to CME
            string soaprequest = "";
            //string url = "http://" + AxlIPAddr +"/ios_xml_app/cme";
            string url = "http://192.168.2.1/ios_xml_app/cme";
            string response2 = "";
            //soaprequest += "<SOAP-ENV:Envelope>\n";
            //soaprequest += "<SOAP-ENV:Body>\n";
            //soaprequest += "<axl >\n";
            soaprequest += "<request xsi:type=\"ISgetDevice\">\n";
            soaprequest += "<ISgetDevice>\n";
            soaprequest += "<ISDevName>allRegistered</ISDevName>\n";
            soaprequest += "</ISgetDevice>\n";
            soaprequest += "</request>\n";
            //soaprequest += "</axl>\n";
            //soaprequest += "</SOAP-ENV:Body>\n";
            //soaprequest += "</SOAP-ENV:Envelope>\ncontent='text/xml'";

            // build request objects to pass the data/xml to the server
            byte[] buffer = Encoding.ASCII.GetBytes(soaprequest);
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            //request.Credentials = new NetworkCredential(cfg_username, cfg_password);
            request.Credentials = new NetworkCredential("axladmin", "4X14dm1N!");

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

        public XmlNodeList GetCiscoPhoneIPs()
        {
            // Get XML Document for processing
            string xmldata = CMEAXLRequest();
            m_objXMLDoc.LoadXml(xmldata);

            // Create XML Node List of IP Addresses
            XmlNodeList ipaddrlist = m_objXMLDoc.GetElementsByTagName("Xipv4Address");

            // DEBUG: Dispaly contents of XML Node List
            /*
            for (int i=0; i<ipaddrlist.Count; i++)
            {
                //nodes[i] = ipaddrlist[i];
                Response.Write(ipaddrlist[i].InnerText);
                Response.Write("<br/>\n");
            }
            */

            // Return XML Node List data
            return ipaddrlist;

        }

        public string GetCiscoPhoneByIP(string ip_addr, clsIPPhoneXMLApp test_objApp)
        {
            XmlDocument xmldoc = new XmlDocument();
            // Get XML Document for processing
            try
            {
                string xmldata = CMEAXLRequest();
                xmldoc.LoadXml(xmldata);
            }
            catch (Exception e)
            {
                test_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Error, "GetCiscoPhoneByIP(" + ip_addr + "): Error loading AXL data [" + e + "]");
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
            // Get XML Document for processing
            string xmldata = CMEAXLRequest();
            m_objXMLDoc.LoadXml(xmldata);

            // Create XML Node List of IP Addresses
            XPathNavigator navigator = m_objXMLDoc.CreateNavigator();

            // Return XML Node List data
            return navigator;

        }

        public XmlDocument GetAllCMEDevicesRaw()
        {
            // Get XML Document for processing
            string xmldata = CMEAXLRequest();
            m_objXMLDoc.LoadXml(xmldata);

            // Return raw XML Document
            return m_objXMLDoc;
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
    }
}
