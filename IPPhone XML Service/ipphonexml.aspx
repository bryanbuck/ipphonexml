<%@ Page Language = "VBScript" Debug="True" %>
<%

' HS Web Server Initialization
Dim hs As Scheduler.hsapplication
hs = Context.Items("Content")
If hs Is Nothing Then
	' maybe running under IIS
	hs = Global.ASP.global_asax.hs
	If hs Is Nothing Then
		Response.Write("Could not get access to HomeSeer object, is HomeSeer running?")
	End If
End If

' IPPX Plugin Initialization
Dim ippx As HSPI_IPPHONEXML.HSPI
Try
	ippx = hs.Plugin("IP Phone XML")
Catch ex As Exception
	Response.Write("Error In Load: " & ex.Message)
End Try

' Get Variables
Dim web_version = "0.9.5061.10000"
Dim response_type = Request.QueryString("response_type")
Dim display_page = Request.QueryString("display_page")
Dim param = Request.QueryString("param")
Dim value = Request.QueryString("value")
Dim source_addr = Request.ServerVariables("REMOTE_ADDR")
Dim server_addr = hs.GetIPAddress

' Check for null values and replace with defaults
If display_page = "" Then display_page = "main"


' ### PNG OUTPUT MODE ###
' Requester is expecting a PNG graphic as a response, usually for screen display
If response_type = "png" Then
	' Set Headers
    Response.ContentType = "image/png"
    Response.Expires = -1

    ' Define Stream and Image Object
    Dim MemStream As New System.IO.MemoryStream
    Dim DisplayImage As System.Drawing.Bitmap = ippx.GetPNGOutput(display_page)

    ' Send the image to the memory stream then output 
    DisplayImage.Save(MemStream,System.Drawing.Imaging.ImageFormat.Png)
    MemStream.WriteTo(Response.OutputStream)

    ' Dispose of streams
    DisplayImage.Dispose
    MemStream.Dispose

' ### ACTION REQUEST MODE ###
' An action has been requested with an XML output, execute in HS and return XML page
ElseIf response_type = "action" Then
	' Set Headers
    Response.ContentType = "text/xml"
    Response.Expires = -1
    Response.AddHeader ("Refresh", "90;URL=Init:Services")

	' Submit action to Plugin
	ippx.SubmitXMLAction(param,value)

	' Send XML output to browser    
    Response.Write(ippx.GetXMLOutput(source_addr,display_page))

' ### DIRECT EXECUTE MODE ###
' HomeSeer has reqeusted a direct execute function, which calls for device action with the response
' being in XML format. This function supports custom refresh, and the default is to close in 60s
ElseIf response_type = "execute" Then
	' Declare variables specific to "execute" type
	Dim refresh_cmd = Request.QueryString("refresh_cmd")
	Dim refresh_in = Request.QueryString("refresh_in")
	Dim refresh_url = ""
	Dim param1 = Request.QueryString("param1")
	Dim param2 = Request.QueryString("param2")
	Dim param3 = Request.QueryString("param3")
	
	' Process refresh instructions
	If refresh_cmd = "close" Then
		refresh_url = "App:Close:1"
	Else
		refresh_url = "http://" + server_addr + "/ipphonexml.aspx" + refresh_cmd
	End If
    
    ' Set headers
    Response.ContentType = "text/xml"
    Response.Expires = -1
	If refresh_in > 0 And refresh_in < 9999 Then
		Response.AddHeader ("Refresh", refresh_in + ";URL=" + refresh_url)
	End If

	' Submit execute parameters to plugin and display result
	Response.Write(ippx.SubmitXMLExecute(display_page,param1,param2,param3))

' ### NOTIFY OUTPUT MODE ###
' A notify request has been sent to the server, no output is expected
ElseIf response_type = "notify" Then
    ' Submit action to Plugin
	ippx.SubmitNotify(source_addr,param,value)

' ### SELF TEST MODE ###
' HSPI_IPPhoneXML Self-Test function to validate version of aspx file matches plug-in version
ElseIf response_type = "selftest" Then
    ' Return version number to requester
	Response.Write(web_version)

' ### DEFAULT: XML BROWSER ###
' No request has been made, an xml response is expected
Else
	' Set pagre refresh parameters
	' We are reloading on the minute until we can incorporate intelligence into the plugin
	Dim refresh_in = (TimeSpan.FromMinutes(Math.Ceiling(DateTime.Now.TimeOfDay.TotalMinutes)) - DateTime.Now.TimeOfDay).TotalSeconds + 1
	Dim refresh_url = "http://" + server_addr + "/ipphonexml.aspx?display_page=" + display_page
	
    ' Set Headers
    Response.ContentType = "text/xml"
    Response.Expires = -1
    Response.AddHeader ("Refresh", Convert.ToString(refresh_in) + ";URL=" + refresh_url)

    ' Send XML output to browser
    Response.Write(ippx.GetXMLOutput(source_addr,display_page))

End If

'Dim strArray() As String = ippx.GetFunctionList()

%>