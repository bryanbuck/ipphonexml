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
Dim web_version = "0.9.0610.10000"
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
' An action has been requested by user, execute in HS and return XML page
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
' The user has reqeusted a direct execute function, which calls for device action
ElseIf response_type = "execute" Then
    ' Set Headers
    Response.ContentType = "text/xml"
    Response.Expires = -1
    Response.AddHeader ("Refresh", "90;URL=App:Close:1")  'in future get this timeout from a parameter in url

	' Submit execute parameters to plugin and display result
	Response.Write(ippx.SubmitXMLExecute(param,value,display_page))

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
    ' Set Headers
    Response.ContentType = "text/xml"
    Response.Expires = -1
    Response.AddHeader ("Refresh", "90;URL=App:Close:1")

    ' Send XML output to browser
    Response.Write(ippx.GetXMLOutput(source_addr,display_page))

End If

'Dim strArray() As String = ippx.GetFunctionList()

%>