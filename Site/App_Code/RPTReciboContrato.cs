using System;
using System.Collections.Generic;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FeirasBrasilcardDLL;
using FrameWorkBrasilCard;

/// <summary>
/// Summary description for RPTReciboContrato
/// </summary>
public class RPTReciboContrato : DevExpress.XtraReports.UI.XtraReport
{
	private DevExpress.XtraReports.UI.DetailBand Detail;
	private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
	private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private XRRichText xrRichText1;
	
    /// <summary>
	/// Required designer variable.
	/// </summary>
    private XRPageBreak xrPageBreak1;
    private XRPictureBox xrPictureBox1;
    private System.ComponentModel.IContainer components = null;

    Autenticacao autentica = new Autenticacao();
    Criptografia cript = new Criptografia();
    Conveniada conveniada = new Conveniada();
    SegurancaApp segurancaController = new SegurancaApp();


    public RPTReciboContrato(string LG, string SN, string FI, string CCI, string CCF, string GP, string FC, string CN, string SE, string NP, string DI, string DF, string CI, string ES, string PY, string VP)
	{
		InitializeComponent();
        if (VP == "S")
        {
            CarregaDados(LG, SN, FI, CCI, CCF, GP, FC, CN, SE, NP, DI, DF, CI, ES, PY);
        }
	}

    private void CarregaDados(string LG, string SN, string FI, string CCI, string CCF, string GP, string FC, string CN, string SE, string NP, string DI, string DF, string CI, string ES, string PY)
    {
        if (PY == "N" || PY == null)
        {
            if (LG != "")
            {
                cript.VrEncrypt = LG;
                cript.VrDecrypt = cript.Decrypt(cript);
                autentica.LoginUsuario = cript.VrDecrypt;
            }

            if (SN != "")
            {
                cript.VrEncrypt = SN;
                cript.VrDecrypt = cript.Decrypt(cript);
                autentica.SenhaUsuario = cript.VrDecrypt;
            }
        }
        else
        {
            if (LG != "")
            {
                segurancaController.TextoEncrypt = LG.Replace(" ", "+");
                segurancaController = segurancaController.Decrypt(segurancaController);
                autentica.LoginUsuario = segurancaController.TextoDecrypt;
            }

            if (SN != "")
            {
                segurancaController.TextoEncrypt = SN.Replace(" ", "+");
                segurancaController = segurancaController.Decrypt(segurancaController);
                autentica.SenhaUsuario = segurancaController.TextoDecrypt;
            }
        }

        try
        {
            autentica.AutenticaUsuario(autentica);
        }
        catch (Exception)
        {
            // Response.Redirect("ErroAutRelatorio.aspx", true);
        }
        
        if (FI != null)
        {
            conveniada.FilialConveniada = int.Parse(FI);
        }
        
        if (CCI != null)
        {
            conveniada.CodigoConveniada = int.Parse(CCI);
        }
        
        if (CCF != null)
        {
            conveniada.CodigoConveniadaFinal = int.Parse(CCF);
        }

        if (GP != null)
        {
            conveniada.GrupoConveniada = int.Parse(GP);
        }

        if (FC != null)
        {
            conveniada.FilialConveniada = int.Parse(FC);
        }

        if (CN != null)
        {
            conveniada.CodigoConveniada = int.Parse(CN);
        }

        if (SE != null)
        {
            conveniada.SequenciaConveniada = SE;
        }

        if (NP != null)
        {
             conveniada.NomeProduto = (NP);
        }
        
        if (DI != null)
        {
            conveniada.PeriodoInicial = DI;
        }

        if (DF != null)
        {
            conveniada.PeriodoFinal = DF;
        }

        if (CI != null)
        {
            conveniada.Cidade = CI;
        }

        if (ES != null)
        {
            conveniada.Estado = ES;
        }

        Conveniada cnv = new Conveniada();

        List<Conveniada> lista = new List<Conveniada>();
        lista = cnv.BuscaConveniadasContratoPrestacao(conveniada);
        
        this.DataSource = lista;
    }
	
	/// <summary> 
	/// Clean up any resources being used.
	/// </summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	protected override void Dispose(bool disposing) {
		if (disposing && (components != null)) {
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	#region Designer generated code

	/// <summary>
	/// Required method for Designer support - do not modify
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent() {
            string resourceFileName = "RPTReciboContrato.resx";
            System.Resources.ResourceManager resources = global::Resources.RPTReciboContrato.ResourceManager;
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrPageBreak1 = new DevExpress.XtraReports.UI.XRPageBreak();
            this.xrRichText1 = new DevExpress.XtraReports.UI.XRRichText();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.xrPictureBox1 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this.xrRichText1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPageBreak1,
            this.xrRichText1});
            this.Detail.HeightF = 703.125F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrPageBreak1
            // 
            this.xrPageBreak1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 698.9984F);
            this.xrPageBreak1.Name = "xrPageBreak1";
            // 
            // xrRichText1
            // 
            this.xrRichText1.LocationFloat = new DevExpress.Utils.PointFloat(77.3838F, 0F);
            this.xrRichText1.Name = "xrRichText1";
            this.xrRichText1.SerializableRtfString = resources.GetString("xrRichText1.SerializableRtfString");
            this.xrRichText1.SizeF = new System.Drawing.SizeF(700F, 698.9984F);
            this.xrRichText1.StylePriority.UseFont = false;
            // 
            // TopMargin
            // 
            this.TopMargin.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPictureBox1});
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrPictureBox1
            // 
            this.xrPictureBox1.ImageSource = new DevExpress.XtraPrinting.Drawing.ImageSource("img", resources.GetString("xrPictureBox1.ImageSource"));
            this.xrPictureBox1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrPictureBox1.Name = "xrPictureBox1";
            this.xrPictureBox1.SizeF = new System.Drawing.SizeF(850F, 100F);
            this.xrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 0F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // RPTReciboContrato
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(0, 0, 100, 0);
            this.Version = "21.2";
            ((System.ComponentModel.ISupportInitialize)(this.xrRichText1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

	}

	#endregion
}
