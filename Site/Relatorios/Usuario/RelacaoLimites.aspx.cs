using System;

public partial class Relatorios_Usuario_RelacaoLimites : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CL = Request.QueryString["CL"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        string ST = Request.QueryString["ST"];
        string CO = Request.QueryString["CO"];
        string CI = Request.QueryString["CI"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTRelacaoLimites rp = new RPTRelacaoLimites(LG, SN, FI, CL, DI, DF, ST, CO, CI, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTRelacaoLimites rp = new RPTRelacaoLimites(LG, SN, FI, CL, DI, DF, ST, CO, CI, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}