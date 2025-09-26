using System;

public partial class Relatorios_Conveniada_RelacaoVendasConveniadaPorClienteSintetico : System.Web.UI.Page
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
        string FC = Request.QueryString["FC"];
        string CN = Request.QueryString["CN"];
        string SE = Request.QueryString["SE"];
        string GP = Request.QueryString["GP"];
        string DG = Request.QueryString["DG"];
        string BI = Request.QueryString["BI"];
        string CO = Request.QueryString["CO"];
        string CI = Request.QueryString["CI"];
        string TP = Request.QueryString["TP"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTRelacaoVendasConveniadaPorClienteSintetico rp = new RPTRelacaoVendasConveniadaPorClienteSintetico(LG, SN,
                FI, CL, CLF, DI, DF, FC, CN, SE, GP, DG, BI, CO, CI, TP, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTRelacaoVendasConveniadaPorClienteSintetico rp = new RPTRelacaoVendasConveniadaPorClienteSintetico(LG, SN,
                FI, CL, CLF, DI, DF, FC, CN, SE, GP, DG, BI, CO, CI, TP, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}