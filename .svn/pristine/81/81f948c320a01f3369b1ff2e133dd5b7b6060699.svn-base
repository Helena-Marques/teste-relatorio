using System;

public partial class Relatorios_Usuario_EmissaoProtocoloEntrega : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG   = Request.QueryString["LG"];
        string SN   = Request.QueryString["SN"];
        string FI   = Request.QueryString["FI"];
        string CL   = Request.QueryString["CL"];
        string CLF  = Request.QueryString["CLF"];
        string CU   = Request.QueryString["CU"];
        string CUF  = Request.QueryString["CUF"];
        string CO   = Request.QueryString["CO"];
        string CI   = Request.QueryString["CI"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTEmissaoProtocoloEntrega rp = new RPTEmissaoProtocoloEntrega(LG, SN, FI, CL, CLF, CU, CUF, CI, CO, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTEmissaoProtocoloEntrega rp = new RPTEmissaoProtocoloEntrega(LG, SN, FI, CL, CLF, CU, CUF, CI, CO, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}