<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RelacaoVendasClientePorConveniada.aspx.cs" Inherits="Relatorios_Conveniada_VendaConveniadaPorCliente" %>
<%@ Register TagPrefix="dx" Namespace="DevExpress.XtraReports.Web" Assembly="DevExpress.XtraReports.v21.2.Web.WebForms, Version=21.2.8.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
   <form id="form1" runat="server">
    <div>
        <dx:ReportToolbar ID="ReportToolbar1" runat="server" ReportViewerID="ReportViewer1" ShowDefaultButtons="False" EnableTheming="True" Theme="Youthful">
            <Items>
                <dx:ReportToolbarButton ItemKind="Search" ToolTip="Procurar" />
                <dx:ReportToolbarSeparator />
                <dx:ReportToolbarButton ItemKind="PrintReport" ToolTip="Imprimir Relatório" />
                <dx:ReportToolbarButton ItemKind="PrintPage" ToolTip="Imprimir Página" />
                <dx:ReportToolbarSeparator />
                <dx:ReportToolbarButton Enabled="False" ItemKind="FirstPage" ToolTip="Primeira Página" />
                <dx:ReportToolbarButton Enabled="False" ItemKind="PreviousPage" ToolTip="Página Anterior" />
                <dx:ReportToolbarLabel ItemKind="PageLabel" Text="Página" />
                <dx:ReportToolbarComboBox ItemKind="PageNumber" Width="65px">
                </dx:ReportToolbarComboBox>
                <dx:ReportToolbarLabel ItemKind="OfLabel" Text="de" />
                <dx:ReportToolbarTextBox IsReadOnly="True" ItemKind="PageCount" />
                <dx:ReportToolbarButton ItemKind="NextPage" ToolTip="Próxima Página" />
                <dx:ReportToolbarButton ItemKind="LastPage" ToolTip="Última Página" />
                <dx:ReportToolbarSeparator />
                <dx:ReportToolbarButton ItemKind="SaveToDisk" ToolTip="Salvar no Disco" />
                <dx:ReportToolbarButton ItemKind="SaveToWindow" ToolTip="Salvar e abrir nova janela" />
                <dx:ReportToolbarComboBox ItemKind="SaveFormat" Width="70px">
                <elements>
                    <dx:ListElement Value="pdf" />
                    <dx:ListElement Value="xls" />
                    <dx:ListElement Value="rtf" />
                    <dx:ListElement Value="txt" />
                    <dx:ListElement Value="csv" />
                    <dx:ListElement Value="png" />
                </elements>
            </dx:ReportToolbarComboBox>
            </Items>
            <styles>
                <LabelStyle><Margins MarginLeft='3px' MarginRight='3px' /></LabelStyle>
            </styles>
        </dx:ReportToolbar>
    </div>
        <dx:ReportViewer ID="ReportViewer1" runat="server" Theme="Youthful">
        </dx:ReportViewer>
        </form>
</body>
</html>
