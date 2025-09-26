using System;

public partial class Relatorios_Conveniada_ValorTotalVenda : System.Web.UI.Page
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
        string PY = Request.QueryString["PY"];

        if (!Page.IsPostBack)
        {
            RPTValorTotalVendas rp = new RPTValorTotalVendas(LG, SN, FI, CL, CLF, DI, DF, GP, PY, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTValorTotalVendas rp = new RPTValorTotalVendas(LG, SN, FI, CL, CLF, DI, DF, GP, PY, "S");

            ReportViewer1.Report = rp;
        }
    }
}