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

        public void PushToCiscoPhone(string DestUrl, int Priority)
        {
            try
            {
                // Create Class Object for AXL Request
                clsAXLAPI axlrequest = new clsAXLAPI();

                // Get list of phones to send request to
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PushToCiscoPhone(): Retrieving list of Phones");
                XmlNodeList ipaddrlist = axlrequest.GetCiscoPhoneIPs();

                // Build XML Request to send to IP Phones via Push
                m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PushToCiscoPhone(): Building XML Execute Request");
                string ciscoxmlrequest = "";
                ciscoxmlrequest += "<CiscoIPPhoneExecute>\n";
                ciscoxmlrequest += "<ExecuteItem Priority=\"" + Priority + "\" URL=\"" + DestUrl + "\"/>\n";
                ciscoxmlrequest += "</CiscoIPPhoneExecute>\n";
                ciscoxmlrequest = "XML=" + System.Web.HttpUtility.UrlEncode(ciscoxmlrequest);

                // build request objects to pass the data/xml to the server
                byte[] buffer = Encoding.ASCII.GetBytes(ciscoxmlrequest);

                for (int i = 0; i < ipaddrlist.Count; i++)
                {
                    string url = "http://" + ipaddrlist[i].InnerText + "/CGI/Execute";
                    HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                    request.Credentials = new NetworkCredential("admin", "Cisco");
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
                    m_objApp.TraceEvent(clsIPPhoneXMLApp.TraceEventType.Verbose, "PushToCiscoPhone(): Request sent to IP Phone " + ipaddrlist[i].InnerText);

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
                request.Credentials = new NetworkCredential("admin", "Cisco");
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
