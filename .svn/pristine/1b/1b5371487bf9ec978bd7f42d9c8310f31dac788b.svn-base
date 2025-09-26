using System;

public partial class Relatorios_Cliente_ExtratoVendaDepartamentoSintetico : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CL = Request.QueryString["CL"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        string DE = Request.QueryString["DE"];

        if (!Page.IsPostBack)
        {
            RPTExtratoVendasDepartamentoSintetico rp = new RPTExtratoVendasDepartamentoSintetico(LG, SN, FI, CL, DI, DF, DE, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTExtratoVendasDepartamentoSintetico rp = new RPTExtratoVendasDepartamentoSintetico(LG, SN, FI, CL, DI, DF, DE, "S");

            ReportViewer1.Report = rp;
        }
    }
}