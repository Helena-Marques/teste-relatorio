using System;

public partial class Relatorios_Cliente_RelacaoTransferenciaDepartamento : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CL = Request.QueryString["CL"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        
        if (!Page.IsPostBack)
        {
            RPTRelacaoTransferenciaDepartamento rp = new RPTRelacaoTransferenciaDepartamento(LG, SN, FI, CL, DI, DF, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            RPTRelacaoTransferenciaDepartamento rp = new RPTRelacaoTransferenciaDepartamento(LG, SN, FI, CL, DI, DF, "S");

            ReportViewer1.Report = rp;
        }
    }
}