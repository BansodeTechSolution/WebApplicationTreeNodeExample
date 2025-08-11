<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebFormTreeNode1.aspx.cs" Inherits="WebApplicationTreeNodeExample.WebFormTreeNode1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <%-- TreeView --%>
            <asp:TreeView ID ="TreeView1" runat="server" 
                OnSelectedNodeChanged="TreeView1_SelectedNodeChanged">

            </asp:TreeView>
            <%-- Data List --%>
            <asp:datalist ID="DataList1" runat="server" CellPadding="5">
                <ItemTemplate>
                    <div style="border:1px solid #ccc; padding:10px; margin-bottom:10px;">
                        <h3><%# Eval("Title") %></h3>
                        <p><%# Eval("Price") %></p>
                    </div>
                </ItemTemplate>
            </asp:datalist>
        </div>
    </form>
</body>
</html>
