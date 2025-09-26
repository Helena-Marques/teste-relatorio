using System;

public partial class Relatorios_Usuario_DebitoPorCliente : System.Web.UI.Page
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
        string GP = Request.QueryString["GP"];
        string DG = Request.QueryString["DG"];
        string CO = Request.QueryString["CO"];
        string CI = Request.QueryString["CI"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTDebitoPorCliente rp = new RPTDebitoPorCliente(LG, SN, FI, CL, CLF, DI, DF, GP, DG, CO, CI, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTDebitoPorCliente rp = new RPTDebitoPorCliente(LG, SN, FI, CL, CLF, DI, DF, GP, DG, CO, CI, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}