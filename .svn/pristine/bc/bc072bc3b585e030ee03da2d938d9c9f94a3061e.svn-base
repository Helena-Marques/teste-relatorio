using System;

public partial class Relatorios_Usuario_ExtratoCartao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CL = Request.QueryString["CL"];
        string CU = Request.QueryString["CU"];
        string SE = Request.QueryString["SE"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        string QP = Request.QueryString["QP"];
        string CO = Request.QueryString["CO"];
        string CI = Request.QueryString["CI"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTExtratoCartao rp = new RPTExtratoCartao(LG, SN, FI, CL, CU, SE, DI, DF, QP, CI, CO, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTExtratoCartao rp = new RPTExtratoCartao(LG, SN, FI, CL, CU, SE, DI, DF, QP, CI, CO, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}