using System;
using System.Web;

namespace FeirasBrasilcardDLL
{
    public partial class Gateway : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Uri referrer = HttpContext.Current.Request.UrlReferrer;

            if (referrer != null)
            {
                string urlRequisicao = referrer.OriginalString.ToLower();

                if (!urlRequisicao.Contains("https://www.volus.com.br/"))
                {
                    Context.Response.StatusCode = (int)System.Net.HttpStatusCode.Forbidden;
                    Context.Response.End();
                }
            }
            else
            {
                Context.Response.StatusCode = (int)System.Net.HttpStatusCode.Forbidden;
                Context.Response.End();
            }
        }
    }
}
