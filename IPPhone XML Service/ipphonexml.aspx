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
Dim web_version As String = "0.9.8.1"
Dim server_addr As String = hs.GetIPAddress
Dim source_addr As String = Request.ServerVariables("REMOTE_ADDR")
Dim action As String = Request.QueryString("action")
Dim screen As String = Request.QueryString("screen")
Dim png As String = Request.QueryString("png")
Dim param As String = Request.QueryString("param")
Dim value As String = Request.QueryString("value")
Dim refresh As String = Request.QueryString("refresh")
Dim notify As String = Request.QueryString("notify")
Dim prevscr As String = Request.QueryString("prevscr")
Dim expire As String = Request.QueryString("expire")

' Set default values
If screen Is Nothing Or screen = "" Then screen = "Index"
If param Is Nothing Then param = ""


' ### SUBMIT ACTION ###
' If an action has been specified in this request then execute it via plugin
If action IsNot Nothing Then
	ippx.SubmitXMLAction(action,Request.QueryString)
End IF


' ### NOTIFY REQUEST MODE ###
' A request to submit notify to the server was received, submit to plugin
If notify IsNot Nothing Then
    ' Submit action to Plugin
	ippx.SubmitNotify(source_addr,param,value)
End If


' ### PNG RESPONSE ###
' Requester specified a PNG parameter and expects a graphic response
If png IsNot Nothing Then
	' Set Headers
    Response.ContentType = "image/png"

    ' Define Stream and Image Object
    Dim MemStream As New System.IO.MemoryStream
    Dim DisplayImage As System.Drawing.Bitmap = ippx.GetPNGOutput(png,param)

    ' Send the image to the memory stream then output 
    DisplayImage.Save(MemStream,System.Drawing.Imaging.ImageFormat.Png)
    MemStream.WriteTo(Response.OutputStream)

    ' Dispose of streams
    DisplayImage.Dispose
    MemStream.Dispose

' ### XML RESPONSE ###
' Respond to IP Phone with XML!
Else
	' Set Headers
    Response.ContentType = "text/xml"
	If expire = "true" Then
		Response.Expires = -1
	End If

	' Get Refresh Parameters
	Dim refresh_arr() As String = ippx.GetRefresh(screen,prevscr,refresh)
	If refresh_arr(0) > "0" And refresh_arr(0) <= "9999" Then
		Response.AddHeader ("Refresh", refresh_arr(0) + ";URL=" + refresh_arr(1))
	End If

    ' Send XML output to browser
    Response.Write(ippx.GetXMLOutput(source_addr,screen,param,prevscr))

End If

'Dim strArray() As String = ippx.GetFunctionList()

%>