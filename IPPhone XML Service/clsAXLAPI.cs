using System;
using System.Collections;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using System.Web;
using System.Net;
using System.IO;

namespace HSPI_IPPHONEXML
{
    class clsAXLAPI
    {
        
        // Required connection to HS API
        private clsIPPhoneXMLApp m_objApp = clsIPPhoneXMLApp.GetInstance();
        
        public XmlDocument GetCMEDevices()
        {
            /*
            XmlNode root = xmlDoc.DocumentElement;
            IEnumerator ienum = root.SelectNodes("/data/elem").GetEnumerator();
            XmlNode curName;
            while (ienum.MoveNext())
            {
                 curName = (XmlNode)ienum.Current;
                 attrs += curName.Attributes["fname"].Value.ToString();
            }
            Label1.Text = attrs;
            */

            // Get configuration data from HS
            string cfg_ipaddr = m_objApp.ifHSApp.GetINISetting("axl", "ipaddr", "", "hspi_ipphonexml.ini");
            string cfg_username = m_objApp.ifHSApp.GetINISetting("axl", "username", "", "hspi_ipphonexml.ini");
            string cfg_password = m_objApp.ifHSApp.GetINISetting("axl", "password", "", "hspi_ipphonexml.ini");

            // Build SOAP Request to send to CME
            string soaprequest = "";
            string url = "http://" + cfg_ipaddr +"/ios_xml_app/cme";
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
            request.Credentials = new NetworkCredential(cfg_username, cfg_password);

            request.Method = "POST";
            request.ContentType = "text/xml";
            request.Accept = "text/xml";
            request.ContentLength = buffer.Length;

            Stream post = request.GetRequestStream();

            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI::GetCiscoPhoneIPs::Sending XML Request as user " + cfg_username);
            post.Write(buffer, 0, buffer.Length);
            post.Close();

            clsIPPhoneXMLApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "clsAXLAPI::GetCiscoPhoneIPs::Processing XML Response");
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
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(response2);

            return xmlDoc;
        }

        public XmlNodeList GetCiscoPhoneIPs()
        {
            // Get XML Document for processing
            XmlDocument xmlDoc = GetCMEDevices();

            // Create XML Node List of IP Addresses
            XmlNodeList ipaddrlist = xmlDoc.GetElementsByTagName("Xipv4Address");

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

        public XPathNavigator GetCiscoPhones()
        {
            // Get XML Document for processing
            XmlDocument xmlDoc = GetCMEDevices();

            // Create XML Node List of IP Addresses
            XPathNavigator navigator = xmlDoc.CreateNavigator();

            // Return XML Node List data
            return navigator;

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
