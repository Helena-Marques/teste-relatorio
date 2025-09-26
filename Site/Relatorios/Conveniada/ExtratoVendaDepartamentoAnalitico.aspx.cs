using System;

namespace Relatorios.Conveniada
{
    public partial class Relatorios_Cliente_ExtratoVendaDepartamentoAnalitico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string LG = Request.QueryString["LG"];
            string SN = Request.QueryString["SN"];
            string FI = Request.QueryString["FI"];
            string CO = Request.QueryString["CO"];
            string SE = Request.QueryString["SE"];
            string CU = Request.QueryString["CU"];
            string DI = Request.QueryString["DI"];
            string DF = Request.QueryString["DF"];
            string DE = Request.QueryString["DE"];
            string FC = Request.QueryString["FC"];
            string CI = Request.QueryString["CI"];
            string CF = Request.QueryString["CF"];

            if (!Page.IsPostBack)
            {
                RPTExtratoVendasDepartamento rp = new RPTExtratoVendasDepartamento(LG, SN, FI, CO, SE, CU, DI, DF, DE, FC, CI, CF, "N");

                ReportViewer1.Report = rp;
            }
            else
            {
                RPTExtratoVendasDepartamento rp = new RPTExtratoVendasDepartamento(LG, SN, FI, CO, SE, CU, DI, DF, DE, FC, CI, CF, "S");

                ReportViewer1.Report = rp;
            }
        }
    }
}