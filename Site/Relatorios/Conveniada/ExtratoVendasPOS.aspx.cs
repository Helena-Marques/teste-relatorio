using System;

public partial class Relatorios_Conveniada_ExtratoVendasPOS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CO = Request.QueryString["CO"];
        string SE = Request.QueryString["SE"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        string BI = Request.QueryString["BI"];

        if (!Page.IsPostBack)
        {
            RPTExtratoVendasPOS rp = new RPTExtratoVendasPOS(LG, SN, FI, CO, SE, DI, DF, BI, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTExtratoVendasPOS rp = new RPTExtratoVendasPOS(LG, SN, FI, CO, SE, DI, DF, BI, "S");

            ReportViewer1.Report = rp;
        }
    }
}