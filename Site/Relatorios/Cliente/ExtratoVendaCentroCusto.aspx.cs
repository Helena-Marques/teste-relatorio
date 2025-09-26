using System;

public partial class Relatorios_Cliente_ExtratoVendaCentroCusto : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CL = Request.QueryString["CL"];
        string CF = Request.QueryString["CF"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];

        if (!Page.IsPostBack)
        {
            RPTExtratoVendasCentroCusto rp = new RPTExtratoVendasCentroCusto(LG, SN, FI, CL, CF, DI, DF, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTExtratoVendasCentroCusto rp = new RPTExtratoVendasCentroCusto(LG, SN, FI, CL, CF, DI, DF, "S");

            ReportViewer1.Report = rp;
        }
    }
}