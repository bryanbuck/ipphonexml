using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Web;
using System.Net;
using System.IO;

namespace HSPI_IPPHONEXML
{
    class clsPhoneInternalURI
    {
        #region "  Enumerations and Constants   "
        //	Define configuration filename
        public const string CFG_FILENAME = "hspi_ipphonexml.ini";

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
                sCfgElement = m_objApp.ifHSApp.GetINISetting("axl", "ipaddr", "", CFG_FILENAME);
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
                sCfgElement = m_objApp.ifHSApp.GetINISetting("axl", "username", "", CFG_FILENAME);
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
                sCfgElement = m_objApp.ifHSApp.GetINISetting("axl", "password", "", CFG_FILENAME);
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
                sCfgElement = m_objApp.ifHSApp.GetINISetting("axl", "hosttype", "", CFG_FILENAME);
                if (sCfgElement != "")
                    return sCfgElement;
                else
                    return "";
            }
        }
        #endregion

        public void PushToCiscoPhone(string Device, string DestUrl, int Priority)
        {
            try
            {
                // Create Class Object for AXL Request
                clsAXLAPI axlrequest = new clsAXLAPI();

                // Get list of phones to send request to
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PushToCiscoPhone(): Retrieving list of Phones");
                List<string> ipaddrlist = axlrequest.GetCiscoPhoneIPs(Device);

                // Build XML Request to send to IP Phones via Push
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PushToCiscoPhone(): Building XML Execute Request");
                string ciscoxmlrequest = "";
                ciscoxmlrequest += "<CiscoIPPhoneExecute>\n";
                ciscoxmlrequest += "<ExecuteItem Priority=\"" + Priority + "\" URL=\"" + DestUrl + "\"/>\n";
                ciscoxmlrequest += "</CiscoIPPhoneExecute>\n";
                ciscoxmlrequest = "XML=" + System.Web.HttpUtility.UrlEncode(ciscoxmlrequest);

                // build request objects to pass the data/xml to the server
                byte[] buffer = Encoding.ASCII.GetBytes(ciscoxmlrequest);

                foreach (string ipAddr in ipaddrlist)
                {
                    string url = "http://" + ipAddr + "/CGI/Execute";
                    HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                    request.Credentials = new NetworkCredential(AxlUsername, AxlPassword);
                    request.Method = "POST";
                    request.ContentType = "application/x-www-form-urlencoded";
                    request.Accept = "text/xml";
                    request.ProtocolVersion = new Version("1.0");
                    request.ContentLength = buffer.Length;

                    Stream post = request.GetRequestStream();

                    post.Write(buffer, 0, buffer.Length);
                    post.Close();

                    // DEBUG: Write to log
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PushToCiscoPhone(): Request sent to IP Phone " + ipAddr);

                    HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                    Stream responsedata = response.GetResponseStream();
                    StreamReader responsereader = new StreamReader(responsedata);

                    // Close open streams
                    response.Close();
                    responsedata.Close();
                    responsereader.Close();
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
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PushUserInput(): Building XML Execute Request");
                string ciscoxmlrequest = "";
                ciscoxmlrequest += "<CiscoIPPhoneExecute>\n";
                switch (Function)
                {
                    case "dial":
                        ciscoxmlrequest += "<ExecuteItem Priority=\"0\" URL=\"Init:Services\"/>\n";
                        ciscoxmlrequest += "<ExecuteItem Priority=\"0\" URL=\"Key:KeyPad"+Input+"\"/>\n";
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

    }
}
