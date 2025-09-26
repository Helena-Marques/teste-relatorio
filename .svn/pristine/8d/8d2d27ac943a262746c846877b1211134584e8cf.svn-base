using System;

public partial class Relatorios_Conveniada_ConsultaConveniada : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CC = Request.QueryString["CC"];
        string SQ = Request.QueryString["SQ"];
        string RA = Request.QueryString["RA"];
        string NF = Request.QueryString["NF"];
        string CN = Request.QueryString["CN"];
        string ST = Request.QueryString["ST"];
        string GP = Request.QueryString["GP"];
        string CO = Request.QueryString["CO"];
        string CI = Request.QueryString["CI"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {

            RPTConsultaConveniada rp = new RPTConsultaConveniada(LG, SN, FI, CC, SQ, RA, NF, CN, ST, GP, CI, CO, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTConsultaConveniada rp = new RPTConsultaConveniada(LG, SN, FI, CC, SQ, RA, NF, CN, ST, GP, CI, CO, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}