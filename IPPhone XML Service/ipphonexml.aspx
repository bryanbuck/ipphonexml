<%@ Page Language = "VBScript" Debug="True" %>
<%

' ### INIT HS WEB SERVER ###
Dim hs As Scheduler.hsapplication
hs = Context.Items("Content")
If hs Is Nothing Then
	' maybe running under IIS
	hs = Global.ASP.global_asax.hs
	If hs Is Nothing Then
		Response.Write("Could not get access to HomeSeer object, is HomeSeer running?")
	End If
End If


' ### INIT IPPX PLUGIN ###
Dim ippx As HSPI_IPPHONEXML.HSPI
Try
	ippx = hs.Plugin("IP Phone XML")
Catch ex As Exception
	Response.Write("Error In Load: " & ex.Message)
End Try


' ### DECLARATIONS ###
Dim web_version As String = "0.9.7.3"
Dim server_addr As String = hs.GetIPAddress
Dim source_addr As String = Request.ServerVariables("REMOTE_ADDR")
Dim referer As String = Request.ServerVariables("HTTP_REFERER")
Dim response_type As String = Request.QueryString("response_type")
Dim action As String = Request.QueryString("action")
Dim screen As String = Request.QueryString("screen")
Dim param As String = Request.QueryString("param")
Dim value As String = Request.QueryString("value")
Dim refresh As String = Request.QueryString("refresh")


' ### SUBMIT ACTION ###
' If an action has been specified in this request then execute it via plugin
If action IsNot Nothing Then
	ippx.SubmitXMLAction(action)
End IF


' ### REFRESH PARAMETERS ###
' Get refresh parameters either from URL or from plugin, and add to HTTP headers
If refresh IsNot Nothing Then
	Dim refresh_arr() As String = Split(refresh, ",")
	If refresh_arr(0) > "0" And refresh_arr(0) <= "9999" Then
		Response.AddHeader ("Refresh", refresh_arr(0) + ";URL=" + refresh_arr(1))
	End If
ElseIf screen IsNot Nothing And screen IsNot "" Then
	Dim refresh_arr() As String = ippx.GetRefresh(screen,referer)
	If refresh_arr(0) > "0" And refresh_arr(0) <= "9999" Then
		Response.AddHeader ("Refresh", refresh_arr(0) + ";URL=" + refresh_arr(1))
	End If
End If


' ### RESPONSE TO REQUESTER ###
' -- NOTIFY OUTPUT MODE --
' A notify request has been sent to the server, no output is expected
If response_type = "notify" Then
    ' Submit action to Plugin
	ippx.SubmitNotify(source_addr,param,value)

' -- PUSH TO PHONE MODE --
' HomeSeer has sent/pushed a request to a phone to load the XML formatted response
ElseIf response_type = "push" Then
    ' Set headers
    Response.ContentType = "text/xml"
    Response.Expires = -1

	' Submit execute parameters to plugin and display result
	Response.Write(ippx.PushXMLExecute(screen,param))

' -- PNG OUTPUT MODE --
' Requester is expecting a PNG graphic as a response, usually for screen display
ElseIf response_type = "png" Then
	' Set Headers
    Response.ContentType = "image/png"
    Response.Expires = -1

    ' Define Stream and Image Object
    Dim MemStream As New System.IO.MemoryStream
    Dim DisplayImage As System.Drawing.Bitmap = ippx.GetPNGOutput(screen)

    ' Send the image to the memory stream then output 
    DisplayImage.Save(MemStream,System.Drawing.Imaging.ImageFormat.Png)
    MemStream.WriteTo(Response.OutputStream)

    ' Dispose of streams
    DisplayImage.Dispose
    MemStream.Dispose

' -- DEFAULT: XML BROWSER --
' No specific output type has been made, an xml response is expected
Else
    ' Set Headers
    Response.ContentType = "text/xml"
    Response.Expires = -1

	' Set default values
	If screen = "" Then screen = "index"
	If param Is Nothing Then param = ""

    ' Send XML output to browser
    Response.Write(ippx.GetXMLOutput(source_addr,screen,param))

End If

'Dim strArray() As String = ippx.GetFunctionList()

%>