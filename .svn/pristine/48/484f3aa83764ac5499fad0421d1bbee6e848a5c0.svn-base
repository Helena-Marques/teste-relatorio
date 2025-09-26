using System;

public partial class Relatorios_Conveniada_ReciboContratoPrestacao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CCI = Request.QueryString["CCI"];
        string CCF = Request.QueryString["CCF"];
        string GP = Request.QueryString["GP"];
        string FC = Request.QueryString["FC"];
        string CN = Request.QueryString["CN"];
        string SE = Request.QueryString["SE"];
        string NP = Request.QueryString["NP"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        string CI = Request.QueryString["CI"];
        string ES = Request.QueryString["ES"];
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTReciboContrato rp = new RPTReciboContrato(LG, SN, FI, CCI, CCF, GP, FC, CN, SE, NP, DI, DF, CI, ES, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTReciboContrato rp = new RPTReciboContrato(LG, SN, FI, CCI, CCF, GP, FC, CN, SE, NP, DI, DF, CI, ES, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}