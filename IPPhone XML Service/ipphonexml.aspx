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
Dim web_version As String = "1.0.0.0"
Dim source_addr As String = Request.ServerVariables("REMOTE_ADDR")
Dim png As String = Request.QueryString("png")
Dim param As String = Request.QueryString("param")
Dim expire As String = Request.QueryString("expire")

' Set default values
'If param Is Nothing Then param = ""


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
	Dim refresh_arr() As String = ippx.GetRefresh(Request.QueryString)
	If refresh_arr(0) > "0" And refresh_arr(0) <= "9999" Then
		Response.AddHeader ("Refresh", refresh_arr(0) + ";URL=" + refresh_arr(1))
	End If

    ' Send XML output to browser
    Response.Write(ippx.GetXMLOutput(source_addr,Request.QueryString))

End If

%>