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

' Get Variables
Dim display_page = Request.QueryString("display_page")

' Set HTTP Header Information
If Request.QueryString("response_type") = "png" Then
    ' **START PNG Output Mode**
    Response.ContentType = "image/png"
    Response.Expires = -1

    
    ' Define Stream and Image Object
    Dim MemStream As New System.IO.MemoryStream
    Dim DisplayImage As System.Drawing.Bitmap = hs.Plugin("IP Phone XML").GetPNGOutput(display_page)

    ' Send the image to the memory stream then output 
    DisplayImage.Save(MemStream,System.Drawing.Imaging.ImageFormat.Png)
    MemStream.WriteTo(Response.OutputStream)

    ' Dispose of streams
    DisplayImage.Dispose
    MemStream.Dispose

    ' **END PNG Output Mode**

ElseIf Request.QueryString("response_type") = "action" Then
    ' **START Action Output Mode**
    Response.ContentType = "text/xml"
    Response.Expires = -1
    Response.AddHeader ("Refresh", "90;URL=Init:Services")

	' Retrieve param and value
	Dim param = Request.QueryString("param")
	Dim value = Request.QueryString("value")

	' Submit action to Plugin
	hs.Plugin("IP Phone XML").SubmitXMLAction(param,value)

	' Send XML output to browser    
    Response.Write(hs.Plugin("IP Phone XML").GetXMLOutput(display_page))

    ' **END Action Output Mode**

Else
    ' **START XML Output Mode**
    Response.ContentType = "text/xml"
    Response.Expires = -1
    Response.AddHeader ("Refresh", "90;URL=Init:Services")

    ' Send XML output to browser
    Response.Write(hs.Plugin("IP Phone XML").GetXMLOutput(display_page))

    ' **END XML Output Mode**
End If








'Dim strArray() As String = hs.Plugin("IP Phone XML").GetFunctionList()

%>