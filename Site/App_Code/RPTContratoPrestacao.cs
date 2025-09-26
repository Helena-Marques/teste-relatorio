using System;
using System.Collections.Generic;
using DevExpress.XtraReports.UI;
using FeirasBrasilcardDLL;
using FrameWorkBrasilCard;

/// <summary>
/// Summary description for RPTContratoPrestacao
/// </summary>
public class RPTContratoPrestacao : DevExpress.XtraReports.UI.XtraReport
{
	private DevExpress.XtraReports.UI.DetailBand Detail;
	private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private XRRichText rtfcontrato;

    private XRPageBreak xrPageBreak1;
    private XRLabel xrLabel1;
    private XRLabel xrLabel2;

    Conveniada conveniada = new Conveniada();
    Autenticacao autentica = new Autenticacao();
    Criptografia cript = new Criptografia();
    SegurancaApp segurancaController = new SegurancaApp();

    private XRPictureBox xrPictureBox1;
	/// <summary>
	/// Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

    public RPTContratoPrestacao(string LG, string SN, string FI, string CCI, string CCF, string GP, string FC, string CN, string SE, string NP, string NE, string DI, string DF, string DR, string DP, string PB, string CI, string ES, string PY, string VP)
	{
		InitializeComponent();

        if (VP == "S")
        {
            CarregaDados(LG, SN, FI, CCI, CCF, GP, FC, CN, SE, NP, NE, DI, DF, DR, DP, PB, CI, ES, PY);
        }
	}

    private void CarregaDados(string LG, string SN, string FI, string CCI, string CCF, string GP, string FC, string CN, string SE, string NP, string NE, string DI, string DF, string DR, string DP, string PB, string CI, string ES, string PY)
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

        if (NE != null)
        {
            conveniada.NomeEvento = (NE);
        }
        
        if (DI != null)
        {
            conveniada.PeriodoInicial = DI;
        }

        if (DF != null)
        {
            conveniada.PeriodoFinal = DF;
        }

        if (DR != null)
        {
            conveniada.DataRelatorio = DR;
        }

        if (DP != null)
        {
            conveniada.DataPagamentoBoleto = DP;
        }

        if (PB != null)
        {
            conveniada.PercComissao = double.Parse(PB);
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
	protected override void Dispose(bool disposing) 
    {
		if (disposing && (components != null)) 
        {
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	#region Designer generated code

	/// <summary>
	/// Required method for Designer support - do not modify
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent() 
    {
            string resourceFileName = "RPTContratoPrestacao.resx";
            System.Resources.ResourceManager resources = global::Resources.RPTContratoPrestacao.ResourceManager;
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPageBreak1 = new DevExpress.XtraReports.UI.XRPageBreak();
            this.rtfcontrato = new DevExpress.XtraReports.UI.XRRichText();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.xrPictureBox1 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this.rtfcontrato)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel2,
            this.xrLabel1,
            this.xrPageBreak1,
            this.rtfcontrato});
            this.Detail.HeightF = 891.9166F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLabel2
            // 
            this.xrLabel2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(29.58345F, 10.00001F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(785.4166F, 23F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "[NomeConveniada]";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(29.58345F, 32.99999F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(785.4166F, 23F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "[Observacao]";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrPageBreak1
            // 
            this.xrPageBreak1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 875.9583F);
            this.xrPageBreak1.Name = "xrPageBreak1";
            // 
            // rtfcontrato
            // 
            this.rtfcontrato.LocationFloat = new DevExpress.Utils.PointFloat(29.58343F, 79.08353F);
            this.rtfcontrato.Name = "rtfcontrato";
            this.rtfcontrato.SerializableRtfString = resources.GetString("rtfcontrato.SerializableRtfString");
            this.rtfcontrato.SizeF = new System.Drawing.SizeF(785.4166F, 796.8748F);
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
            // RPTContratoPrestacao
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(0, 0, 100, 0);
            this.Version = "21.2";
            ((System.ComponentModel.ISupportInitialize)(this.rtfcontrato)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

	}

	#endregion
}
