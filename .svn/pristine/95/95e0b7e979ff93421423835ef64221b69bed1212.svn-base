using System;

public partial class Relatorios_Conveniada_ExtratoVendasConveniadaDepartamento : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LG = Request.QueryString["LG"];
        string SN = Request.QueryString["SN"];
        string FI = Request.QueryString["FI"];
        string CO = Request.QueryString["CO"];
        string SE = Request.QueryString["SE"];
        string DI = Request.QueryString["DI"];
        string DF = Request.QueryString["DF"];
        string FL = Request.QueryString["FL"];
        string CI = Request.QueryString["CI"];
        string CF = Request.QueryString["CF"];
        string DE = Request.QueryString["DE"];
        string AD = Request.QueryString["AD"];

        if (!Page.IsPostBack)
        {
            RPTExtratoVendasConveniadaDepartamento rp = new RPTExtratoVendasConveniadaDepartamento(LG, SN, FI, CO, SE, DI, DF, FL, CI, CF, DE, "N");

            ReportViewer1.Report = rp;
        }
        else
        {
            if (AD == "N")
            {
                RPTExtratoVendasConveniadaDepartamento rp = new RPTExtratoVendasConveniadaDepartamento(LG, SN, FI, CO, SE, DI, DF, FL, CI, CF, DE, "S");

                ReportViewer1.Report = rp;
            }
            else
            {
                RPTExtratoVendasDepartamentoConveniada rp = new RPTExtratoVendasDepartamentoConveniada(LG, SN, FI, CO, SE, DI, DF, FL, CI, CF, DE, "S");

                ReportViewer1.Report = rp;
            }
        }
    }
}