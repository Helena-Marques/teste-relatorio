using System;

public partial class Relatorios_Conveniada_ExtratoVendasConveniada : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CN = Request.QueryString["CN"];
        string SE = Request.QueryString["SE"];
        string GP = Request.QueryString["GP"];
        string DG = Request.QueryString["DG"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        string CO = Request.QueryString["CO"];
        string CI = Request.QueryString["CI"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTExtratoVendasConveniada rp = new RPTExtratoVendasConveniada(LG, SN, FI, CN, SE, GP, DG, DI, DF, CI, CO, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTExtratoVendasConveniada rp = new RPTExtratoVendasConveniada(LG, SN, FI, CN, SE, GP, DG, DI, DF, CI, CO, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}