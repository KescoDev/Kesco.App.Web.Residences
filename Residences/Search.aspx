<%@ Register TagPrefix="iewc" Namespace="Microsoft.Web.UI.WebControls" Assembly="Microsoft.Web.UI.WebControls" %>
<%@ Page language="c#" Codebehind="Search.aspx.cs" AutoEventWireup="True" Inherits="RESIDENCES.Search" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
<HEAD>
    <title>Места хранения</title>
    <meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" Content="C#">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <script language="JavaScript" src="/Styles/script.js" type="text/javascript"></script>

</HEAD>
<body MS_POSITIONING="GridLayout" style="OVERFLOW: hidden">
<form id="mvcDialogResult" action="<%= Request["callbackUrl"] %>" method="post">
    <input type="hidden" name="escaped" value="0"/>
    <input type="hidden" name="control" value=""/>
    <input type="hidden" name="callbackkey" value=""/>
    <input type="hidden" name="multiReturn" value=""/>
    <input type="hidden" name="value" value=""/>
</form>
<script>
    function returnMvcDialogResult(value, doEscape, control, callbackkey, multiReturn) {
        var form = document.getElementById("mvcDialogResult");
        if (!form) return;

        var val = JSON.stringify(value);

        form.elements["value"].value = doEscape ? escape(val) : val;
        form.elements["control"].value = control;
        form.elements["callbackkey"].value = callbackkey;
        form.elements["multiReturn"].value = multiReturn;
        form.elements["escaped"].value = doEscape ? "1" : "0";
        form.submit();
        closeWindow();
    }

    function closeWindow() {
        var ver = parseFloat(navigator.appVersion.split('MSIE')[1]);
        if (parent.window != null) {
            if (ver < 7) {
                parent.window.opener = this;
            } else {
                parent.window.open('', '_parent', '');
            }
            parent.window.close();
        } else {
            if (ver < 7) {
                window.opener = this;
            } else {
                window.open('', '_parent', '');
            }
            window.close();
        }
    }
</script>

<form id="Form1" method="post" runat="server">
    <table width="100%" height="100%">
        <tr height="100%">
            <td>
                <div style="HEIGHT: 100%; OVERFLOW: auto;">
                    <iewc:treeview id="tView" style="Z-INDEX: 101" runat="server"></iewc:treeview>
                </div>
            </td>
        </tr>
        <tr id="trButtons" height="0px" style="DISPLAY: none">
            <td id="buttons">
                <INPUT id="bSave" onclick=" kescoTree_Save(); " type="button" value="Сохранить"> <INPUT onclick=" exitForm(); " id="bCancel" type="button" value="Отмена">
            </td>
        </tr>
    </table>
</form>
<script language="javascript">
<!--
    autoGenerateButtons(document.all("buttons"));
    SetDlgRez(0);
    window.focus();
    document.all("tView").focus();

    var cNodesFromQString;
    var cExpNodesServer = "";
    var _treeTemplateName = "ResidenceTreeTempl";

    var delGif = "/Styles/Delete.gif";
    var okGif = "/Styles/Ok.gif";

    function init() {
        if (val = kescoParams_get("return")[2]) {
            document.all("trButtons").height = "10px";
            document.all("trButtons").style.display = "block";
            if (val == 1) document.all("bSave").style.display = "none";
        }

        var cnodeServer = new String();
        cnodeServer = "<%= cNodeCookie %>";
        cExpNodesServer = "<%= cExpNodes %>";
        if (val = kescoParams_get("selectedid"))
            cNodesFromQString = val[2];

        kescoTree_selectedID = cnodeServer;
    }

    function exitForm() {
        parent.window.opener = this;
        parent.window.close();
    }

//-->
</script>


</body>
</HTML>