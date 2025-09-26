using System;

public partial class Relatorios_Cliente_PercentualVenda : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CL = Request.QueryString["CL"];
        string CLF = Request.QueryString["CLF"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        string CO = Request.QueryString["CO"];
        string CI = Request.QueryString["CI"];
        string MA = Request.QueryString["MA"];
        string GP = Request.QueryString["GP"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTPercentualVenda rp = new RPTPercentualVenda(LG, SN, FI, CL, CLF, DI, DF, CO, CI, MA, GP, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTPercentualVenda rp = new RPTPercentualVenda(LG, SN, FI, CL, CLF, DI, DF, CO, CI, MA, GP, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}