using System;
using System.Collections.Generic;
using DevExpress.XtraReports.UI;
using FeirasBrasilcardDLL;
using FrameWorkBrasilCard;

/// <summary>
/// Summary description for RPTRelacaoVendasClientePorConveniada
/// </summary>
public class RPTRelacaoVendasClientePorConveniada : DevExpress.XtraReports.UI.XtraReport
{
	private DevExpress.XtraReports.UI.DetailBand Detail;
	private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
	private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
	
    /// <summary>
	/// Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;
	
    private DevExpress.XtraReports.UI.XRPictureBox xrPictureBox1;
    private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
    private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo2;
    private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo1;
    private DevExpress.XtraReports.UI.XRLabel lblTitulo;
    private DevExpress.XtraReports.UI.XRLabel clnusuario;
    private DevExpress.XtraReports.UI.XRTable xrTable1;
    private DevExpress.XtraReports.UI.XRTableRow xrTableRow1;
    private DevExpress.XtraReports.UI.XRTableCell xrTableCell9;
    private XRLabel xrLabel4;
    private ReportFooterBand ReportFooter;
    private XRTableCell xrTableCell20;
    private XRLabel lblPeriodo;
    private XRTableCell xrTableCell10;
    private GroupHeaderBand GroupHeader1;
    private XRLabel xrLabel2;
    private XRLabel lblSomaGrupoCliente;

    private XRLabel lblConveniada;
    private XRTableCell xrTableCell5;
    private XRTableCell xrTableCell3;
    private XRTableCell xrTableCell16;
    private XRLabel xrLabel1;
    private XRLabel lblCliente;
    private XRLabel lblSomaGrupoConveniada;

    double SomaGrupoCliente = 0;
    private GroupFooterBand GroupFooter1;
    private GroupFooterBand GroupFooter2;
    private XRLabel xrLabel5;
    private XRLabel xrLabel6;
    private XRTable xrTable3;
    private XRTableRow xrTableRow3;
    private XRTableCell xrTableCell8;
    private XRLabel xrLabel7;
    private XRLabel xrLabel8;
    private XRLabel xrLabel3;
    private XRTable xrTable2;
    private XRTableRow xrTableRow2;
    private XRTableCell xrTableCell19;
    private XRTableCell xrTableCell4;
    private XRTableCell xrTableCell14;
    private XRTableCell xrTableCell7;
    private XRTableCell xrTableCell1;
    private XRTableCell xrTableCell2;
    private GroupHeaderBand GroupHeader2;
    double SomaGrupoConveniada = 0;

    Criptografia cript = new Criptografia();
    Autenticacao autentica = new Autenticacao();
    SegurancaApp segurancaController = new SegurancaApp();

    public RPTRelacaoVendasClientePorConveniada(string LG, string SN, string FI, string CL, string CLF, string DI, string DF, string FC, string CN, string SE, string GP, string DG, string BI, string CI, string CO, string PY, string VP)
    {
        InitializeComponent();
        //
        // TODO: Add constructor logic here
        //
        // Bind the report to data.
        if (VP == "S")
        {
            CarregaDados(LG, SN, FI, CL, CLF, DI, DF, FC, CN, SE, GP, DG, BI, CO, CI, PY);
        }
    }

    private void CarregaDados(string LG, string SN, string FI, string CL, string CLF, string DI, string DF, string FC, string CN, string SE, string GP, string DG, string BI, string CI, string CO, string PY)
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

        }

        Lancamento lancamento = new Lancamento();

        if (FI != null)
        {
            lancamento.FilialCliente = int.Parse(FI);
        }

        if (CL != null)
        {
            lancamento.CodigoCliente = int.Parse(CL);
        }

        if (CLF != null)
        {
            lancamento.CodigoClienteFinal = int.Parse(CLF);
        }

        if (DI != null)
        {
            lancamento.DataInicialPlano = DI;
        }

        if (DF != null)
        {
            lancamento.DataFinalPlano = DF;
        }

        if (FC != null)
        {
            lancamento.FilialConveniada = int.Parse(FC);
        }

        if (CN != null)
        {
            lancamento.CodigoConveniada = int.Parse(CN);
        }

        if (SE != null)
        {
            lancamento.SequenciaConveniada = SE;
        }

        if (GP != null)
        {
            lancamento.GrupoConveniada = int.Parse(GP);
        }

        if (DG != null)
        {
            lancamento.DescricaoGrupoConveniada = DG;
        }

        if (BI != null)
        {
            lancamento.NumeroDocumento = BI;
        }

        if (CI != null)
        {
            lancamento.ColunaNome = CI;
        }

        if (CO != null)
        {
            lancamento.ColunaOrdenada = CO;
        }

        if (lancamento.GrupoConveniada != 0)
        {
            lblConveniada.Text = "Grupo Conveniada: " + lancamento.DescricaoGrupoConveniada;
        }
        else if (lancamento.TerminalConveniada != "")
        {
            lblConveniada.Text = "Conveniada: " + lancamento.FilialConveniada.ToString().PadLeft(5, '0') + "-" + lancamento.CodigoConveniada.ToString().PadLeft(8, '0') + "-" + lancamento.SequenciaConveniada.ToString().PadLeft(2, '0');
        }
        else
        {
            lblConveniada.Text = "";
        }
        
        if (lancamento.CodigoCliente != 0 && lancamento.CodigoClienteFinal != 0)
        {
            lblCliente.Text = "Cliente: " + lancamento.FilialCliente.ToString().PadLeft(6, '0') + "-" + lancamento.CodigoCliente.ToString().PadLeft(6, '0') + " ao " + lancamento.FilialCliente.ToString().PadLeft(6, '0') + "-" + lancamento.CodigoClienteFinal.ToString().PadLeft(6, '0');
        }
        else
        {
            lblCliente.Text = "";
        }
        
        lblPeriodo.Text = "Período: " + lancamento.DataInicialPlano + " a " + lancamento.DataFinalPlano;

        Lancamento usu = new Lancamento();

        List<Lancamento> lista = new List<Lancamento>();
        lista = usu.BuscaVendaClientePorConveniada(lancamento);
        
        DataSource = lista;

        GroupField groupFieldTerminalCliente = new GroupField("TerminalCliente");
        GroupHeader2.GroupFields.Add(groupFieldTerminalCliente);
        
        GroupField groupFieldTerminalConveniada = new GroupField("TerminalConveniada");
        GroupHeader1.GroupFields.Add(groupFieldTerminalConveniada);

        lblSomaGrupoCliente.DataBindings.Add("Text", this.DataSource, "ValorLancamento");
        lblSomaGrupoConveniada.DataBindings.Add("Text", this.DataSource, "ValorLancamento");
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
            string resourceFileName = "RPTRelacaoVendasClientePorConveniada.resx";
            System.Resources.ResourceManager resources = global::Resources.RPTRelacaoVendasClientePorConveniada.ResourceManager;
            DevExpress.XtraReports.UI.XRSummary xrSummary1 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary2 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary3 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary4 = new DevExpress.XtraReports.UI.XRSummary();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell20 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell16 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell9 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.xrPictureBox1 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.lblCliente = new DevExpress.XtraReports.UI.XRLabel();
            this.lblConveniada = new DevExpress.XtraReports.UI.XRLabel();
            this.lblPeriodo = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPageInfo2 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.lblTitulo = new DevExpress.XtraReports.UI.XRLabel();
            this.clnusuario = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell8 = new DevExpress.XtraReports.UI.XRTableCell();
            this.GroupHeader1 = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell19 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell14 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
            this.lblSomaGrupoConveniada = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSomaGrupoCliente = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.GroupFooter1 = new DevExpress.XtraReports.UI.GroupFooterBand();
            this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel6 = new DevExpress.XtraReports.UI.XRLabel();
            this.GroupFooter2 = new DevExpress.XtraReports.UI.GroupFooterBand();
            this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
            this.GroupHeader2 = new DevExpress.XtraReports.UI.GroupHeaderBand();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.Detail.HeightF = 16.66667F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrTable1
            // 
            this.xrTable1.BorderColor = System.Drawing.Color.LightGray;
            this.xrTable1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(12.5F, 0F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable1.SizeF = new System.Drawing.SizeF(824.4999F, 16.66666F);
            this.xrTable1.StylePriority.UseBorderColor = false;
            this.xrTable1.StylePriority.UseBorders = false;
            this.xrTable1.StylePriority.UseFont = false;
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell20,
            this.xrTableCell5,
            this.xrTableCell16,
            this.xrTableCell9,
            this.xrTableCell3,
            this.xrTableCell10});
            this.xrTableRow1.Name = "xrTableRow1";
            this.xrTableRow1.Weight = 1D;
            // 
            // xrTableCell20
            // 
            this.xrTableCell20.Name = "xrTableCell20";
            this.xrTableCell20.StylePriority.UseTextAlignment = false;
            this.xrTableCell20.Text = "[DataLancamento]";
            this.xrTableCell20.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell20.Weight = 0.32147887052196289D;
            // 
            // xrTableCell5
            // 
            this.xrTableCell5.Name = "xrTableCell5";
            this.xrTableCell5.StylePriority.UseTextAlignment = false;
            this.xrTableCell5.Text = "[DescricaoHistorico]";
            this.xrTableCell5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell5.Weight = 0.629360398704051D;
            // 
            // xrTableCell16
            // 
            this.xrTableCell16.Name = "xrTableCell16";
            this.xrTableCell16.StylePriority.UseTextAlignment = false;
            this.xrTableCell16.Text = "[Cartao]";
            this.xrTableCell16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell16.Weight = 0.53276376032715778D;
            // 
            // xrTableCell9
            // 
            this.xrTableCell9.Name = "xrTableCell9";
            this.xrTableCell9.StylePriority.UseTextAlignment = false;
            this.xrTableCell9.Text = "[NomeCompleto]";
            this.xrTableCell9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell9.Weight = 1.0194369546523863D;
            // 
            // xrTableCell3
            // 
            this.xrTableCell3.Name = "xrTableCell3";
            this.xrTableCell3.StylePriority.UseTextAlignment = false;
            this.xrTableCell3.Text = "[CodigoAutorizacao]";
            this.xrTableCell3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell3.Weight = 0.33618324373871772D;
            // 
            // xrTableCell10
            // 
            this.xrTableCell10.Name = "xrTableCell10";
            this.xrTableCell10.StylePriority.UseTextAlignment = false;
            this.xrTableCell10.Text = "[ValorLancamento]";
            this.xrTableCell10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell10.Weight = 0.605206853737852D;
            this.xrTableCell10.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrTableCell10_BeforePrint);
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
            this.BottomMargin.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel1});
            this.BottomMargin.HeightF = 39.4211F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrLabel1.Multiline = true;
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(850F, 39.4211F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = resources.GetString("xrLabel1.Text");
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleJustify;
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblCliente,
            this.lblConveniada,
            this.lblPeriodo,
            this.xrPageInfo2,
            this.xrPageInfo1,
            this.lblTitulo,
            this.clnusuario});
            this.PageHeader.HeightF = 84.53226F;
            this.PageHeader.Name = "PageHeader";
            // 
            // lblCliente
            // 
            this.lblCliente.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCliente.LocationFloat = new DevExpress.Utils.PointFloat(12.50074F, 44.1953F);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCliente.SizeF = new System.Drawing.SizeF(468.608F, 14.99998F);
            this.lblCliente.StylePriority.UseFont = false;
            this.lblCliente.StylePriority.UseTextAlignment = false;
            this.lblCliente.Text = "lblCliente";
            this.lblCliente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblConveniada
            // 
            this.lblConveniada.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConveniada.LocationFloat = new DevExpress.Utils.PointFloat(12.50035F, 59.19528F);
            this.lblConveniada.Name = "lblConveniada";
            this.lblConveniada.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblConveniada.SizeF = new System.Drawing.SizeF(468.6084F, 15F);
            this.lblConveniada.StylePriority.UseFont = false;
            this.lblConveniada.StylePriority.UseTextAlignment = false;
            this.lblConveniada.Text = "lblConveniada";
            this.lblConveniada.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPeriodo.LocationFloat = new DevExpress.Utils.PointFloat(611.6576F, 44.19528F);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblPeriodo.SizeF = new System.Drawing.SizeF(226.8932F, 15F);
            this.lblPeriodo.StylePriority.UseFont = false;
            this.lblPeriodo.StylePriority.UseTextAlignment = false;
            this.lblPeriodo.Text = "lblPeriodo";
            this.lblPeriodo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrPageInfo2
            // 
            this.xrPageInfo2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrPageInfo2.LocationFloat = new DevExpress.Utils.PointFloat(89.45303F, 29.1953F);
            this.xrPageInfo2.Name = "xrPageInfo2";
            this.xrPageInfo2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
            this.xrPageInfo2.SizeF = new System.Drawing.SizeF(101.0417F, 15F);
            this.xrPageInfo2.StylePriority.UseFont = false;
            this.xrPageInfo2.StylePriority.UseTextAlignment = false;
            this.xrPageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrPageInfo2.TextFormatString = "{0:dd/MM/yyyy HH:mm}";
            // 
            // xrPageInfo1
            // 
            this.xrPageInfo1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrPageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(761.25F, 0F);
            this.xrPageInfo1.Name = "xrPageInfo1";
            this.xrPageInfo1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrPageInfo1.SizeF = new System.Drawing.SizeF(75.75F, 15F);
            this.xrPageInfo1.StylePriority.UseFont = false;
            this.xrPageInfo1.StylePriority.UseTextAlignment = false;
            this.xrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.LocationFloat = new DevExpress.Utils.PointFloat(222.6994F, 0F);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblTitulo.SizeF = new System.Drawing.SizeF(388.9581F, 29.1953F);
            this.lblTitulo.StylePriority.UseFont = false;
            this.lblTitulo.StylePriority.UseTextAlignment = false;
            this.lblTitulo.Text = "VENDAS CLIENTE POR CONVENIADA";
            this.lblTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // clnusuario
            // 
            this.clnusuario.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clnusuario.LocationFloat = new DevExpress.Utils.PointFloat(12.49988F, 29.19532F);
            this.clnusuario.Multiline = true;
            this.clnusuario.Name = "clnusuario";
            this.clnusuario.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.clnusuario.SizeF = new System.Drawing.SizeF(76.95313F, 14.99998F);
            this.clnusuario.StylePriority.UseFont = false;
            this.clnusuario.StylePriority.UseTextAlignment = false;
            this.clnusuario.Text = "DATA/HORA:";
            this.clnusuario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel4
            // 
            this.xrLabel4.BorderColor = System.Drawing.Color.LightGray;
            this.xrLabel4.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel4.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(367.6329F, 9.999974F);
            this.xrLabel4.Name = "xrLabel4";
            this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel4.SizeF = new System.Drawing.SizeF(469.3669F, 15F);
            this.xrLabel4.StylePriority.UseBorderColor = false;
            this.xrLabel4.StylePriority.UseBorders = false;
            this.xrLabel4.StylePriority.UseFont = false;
            this.xrLabel4.StylePriority.UseTextAlignment = false;
            xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.Count;
            xrSummary1.IgnoreNullValues = true;
            this.xrLabel4.Summary = xrSummary1;
            this.xrLabel4.Text = "[ValorTransacoes]";
            this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrLabel4.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel4_BeforePrint);
            // 
            // ReportFooter
            // 
            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable3,
            this.xrLabel4});
            this.ReportFooter.HeightF = 24.99997F;
            this.ReportFooter.Name = "ReportFooter";
            // 
            // xrTable3
            // 
            this.xrTable3.BorderColor = System.Drawing.Color.LightGray;
            this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(12.50076F, 9.999974F);
            this.xrTable3.Name = "xrTable3";
            this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow3});
            this.xrTable3.SizeF = new System.Drawing.SizeF(355.1323F, 15F);
            this.xrTable3.StylePriority.UseBorderColor = false;
            this.xrTable3.StylePriority.UseTextAlignment = false;
            this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrTableRow3
            // 
            this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell8});
            this.xrTableRow3.Name = "xrTableRow3";
            this.xrTableRow3.Weight = 1D;
            // 
            // xrTableCell8
            // 
            this.xrTableCell8.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell8.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrTableCell8.Name = "xrTableCell8";
            this.xrTableCell8.StylePriority.UseBorders = false;
            this.xrTableCell8.StylePriority.UseFont = false;
            this.xrTableCell8.StylePriority.UseTextAlignment = false;
            this.xrTableCell8.Text = "Total de Transações: ";
            this.xrTableCell8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell8.Weight = 2.88053033195183D;
            // 
            // GroupHeader1
            // 
            this.GroupHeader1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel3,
            this.xrTable2});
            this.GroupHeader1.HeightF = 31.04166F;
            this.GroupHeader1.Name = "GroupHeader1";
            // 
            // xrLabel3
            // 
            this.xrLabel3.BorderColor = System.Drawing.Color.LightGray;
            this.xrLabel3.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(12.50035F, 0F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(824.4995F, 15F);
            this.xrLabel3.StylePriority.UseBorderColor = false;
            this.xrLabel3.StylePriority.UseBorders = false;
            this.xrLabel3.StylePriority.UseFont = false;
            this.xrLabel3.StylePriority.UseTextAlignment = false;
            this.xrLabel3.Text = "[TerminalConveniada]";
            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrLabel3.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel3_BeforePrint);
            // 
            // xrTable2
            // 
            this.xrTable2.BorderColor = System.Drawing.Color.LightGray;
            this.xrTable2.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(12.5004F, 14.99999F);
            this.xrTable2.Name = "xrTable2";
            this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow2});
            this.xrTable2.SizeF = new System.Drawing.SizeF(824.4996F, 16.04166F);
            this.xrTable2.StylePriority.UseBorderColor = false;
            this.xrTable2.StylePriority.UseBorders = false;
            this.xrTable2.StylePriority.UseFont = false;
            this.xrTable2.StylePriority.UseTextAlignment = false;
            this.xrTable2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRow2
            // 
            this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell19,
            this.xrTableCell4,
            this.xrTableCell14,
            this.xrTableCell7,
            this.xrTableCell1,
            this.xrTableCell2});
            this.xrTableRow2.Name = "xrTableRow2";
            this.xrTableRow2.Weight = 1D;
            // 
            // xrTableCell19
            // 
            this.xrTableCell19.Name = "xrTableCell19";
            this.xrTableCell19.Text = "Data Compra";
            this.xrTableCell19.Weight = 0.31079536991528384D;
            // 
            // xrTableCell4
            // 
            this.xrTableCell4.Name = "xrTableCell4";
            this.xrTableCell4.StylePriority.UseTextAlignment = false;
            this.xrTableCell4.Text = "Histórico";
            this.xrTableCell4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell4.Weight = 0.60844433611033388D;
            // 
            // xrTableCell14
            // 
            this.xrTableCell14.Name = "xrTableCell14";
            this.xrTableCell14.Text = "Cartão";
            this.xrTableCell14.Weight = 0.51505860021477923D;
            // 
            // xrTableCell7
            // 
            this.xrTableCell7.Name = "xrTableCell7";
            this.xrTableCell7.StylePriority.UseTextAlignment = false;
            this.xrTableCell7.Text = "Nome Completo";
            this.xrTableCell7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell7.Weight = 0.985558492241424D;
            // 
            // xrTableCell1
            // 
            this.xrTableCell1.Name = "xrTableCell1";
            this.xrTableCell1.Text = "Autorização";
            this.xrTableCell1.Weight = 0.32501124358135092D;
            // 
            // xrTableCell2
            // 
            this.xrTableCell2.Name = "xrTableCell2";
            this.xrTableCell2.StylePriority.UseTextAlignment = false;
            this.xrTableCell2.Text = "Valor";
            this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell2.Weight = 0.5850944314833898D;
            // 
            // lblSomaGrupoConveniada
            // 
            this.lblSomaGrupoConveniada.BorderColor = System.Drawing.Color.LightGray;
            this.lblSomaGrupoConveniada.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.lblSomaGrupoConveniada.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSomaGrupoConveniada.LocationFloat = new DevExpress.Utils.PointFloat(611.6576F, 0F);
            this.lblSomaGrupoConveniada.Name = "lblSomaGrupoConveniada";
            this.lblSomaGrupoConveniada.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblSomaGrupoConveniada.SizeF = new System.Drawing.SizeF(225.3423F, 16.66667F);
            this.lblSomaGrupoConveniada.StylePriority.UseBorderColor = false;
            this.lblSomaGrupoConveniada.StylePriority.UseBorders = false;
            this.lblSomaGrupoConveniada.StylePriority.UseFont = false;
            this.lblSomaGrupoConveniada.StylePriority.UseTextAlignment = false;
            xrSummary2.FormatString = "R$ {0:n2}";
            xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
            this.lblSomaGrupoConveniada.Summary = xrSummary2;
            this.lblSomaGrupoConveniada.Text = "lblSomaGrupoConveniada";
            this.lblSomaGrupoConveniada.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.lblSomaGrupoConveniada.SummaryGetResult += new DevExpress.XtraReports.UI.SummaryGetResultHandler(this.lblSomaGrupoConveniada_SummaryGetResult);
            this.lblSomaGrupoConveniada.SummaryReset += new System.EventHandler(this.lblSomaGrupoConveniada_SummaryReset);
            this.lblSomaGrupoConveniada.SummaryRowChanged += new System.EventHandler(this.lblSomaGrupoConveniada_SummaryRowChanged);
            // 
            // lblSomaGrupoCliente
            // 
            this.lblSomaGrupoCliente.BorderColor = System.Drawing.Color.LightGray;
            this.lblSomaGrupoCliente.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.lblSomaGrupoCliente.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSomaGrupoCliente.LocationFloat = new DevExpress.Utils.PointFloat(522.0899F, 0F);
            this.lblSomaGrupoCliente.Name = "lblSomaGrupoCliente";
            this.lblSomaGrupoCliente.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblSomaGrupoCliente.SizeF = new System.Drawing.SizeF(314.9099F, 15F);
            this.lblSomaGrupoCliente.StylePriority.UseBorderColor = false;
            this.lblSomaGrupoCliente.StylePriority.UseBorders = false;
            this.lblSomaGrupoCliente.StylePriority.UseFont = false;
            this.lblSomaGrupoCliente.StylePriority.UseTextAlignment = false;
            xrSummary3.FormatString = "R$ {0:n2}";
            xrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
            this.lblSomaGrupoCliente.Summary = xrSummary3;
            this.lblSomaGrupoCliente.Text = "lblSomaGrupoCliente";
            this.lblSomaGrupoCliente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.lblSomaGrupoCliente.SummaryGetResult += new DevExpress.XtraReports.UI.SummaryGetResultHandler(this.lblSomaGrupoCliente_SummaryGetResult);
            this.lblSomaGrupoCliente.SummaryReset += new System.EventHandler(this.lblSomaGrupoCliente_SummaryReset);
            this.lblSomaGrupoCliente.SummaryRowChanged += new System.EventHandler(this.lblSomaGrupoCliente_SummaryRowChanged);
            // 
            // xrLabel2
            // 
            this.xrLabel2.BorderColor = System.Drawing.Color.LightGray;
            this.xrLabel2.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(12.50035F, 0F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(824.4996F, 15F);
            this.xrLabel2.StylePriority.UseBorderColor = false;
            this.xrLabel2.StylePriority.UseBorders = false;
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "[TerminalCliente]";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrLabel2.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel2_BeforePrint);
            // 
            // GroupFooter1
            // 
            this.GroupFooter1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel8,
            this.xrLabel7,
            this.lblSomaGrupoConveniada,
            this.xrLabel6});
            this.GroupFooter1.HeightF = 23.96164F;
            this.GroupFooter1.Name = "GroupFooter1";
            // 
            // xrLabel8
            // 
            this.xrLabel8.BorderColor = System.Drawing.Color.LightGray;
            this.xrLabel8.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel8.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold);
            this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(367.6331F, 0F);
            this.xrLabel8.Name = "xrLabel8";
            this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel8.SizeF = new System.Drawing.SizeF(154.4568F, 16.67F);
            this.xrLabel8.StylePriority.UseBorderColor = false;
            this.xrLabel8.StylePriority.UseBorders = false;
            this.xrLabel8.StylePriority.UseFont = false;
            this.xrLabel8.StylePriority.UseTextAlignment = false;
            this.xrLabel8.Text = "Quantidade Transações: ";
            this.xrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel7
            // 
            this.xrLabel7.BorderColor = System.Drawing.Color.LightGray;
            this.xrLabel7.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel7.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold);
            this.xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(522.0899F, 0F);
            this.xrLabel7.Name = "xrLabel7";
            this.xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel7.SizeF = new System.Drawing.SizeF(89.56763F, 16.67F);
            this.xrLabel7.StylePriority.UseBorderColor = false;
            this.xrLabel7.StylePriority.UseBorders = false;
            this.xrLabel7.StylePriority.UseFont = false;
            this.xrLabel7.StylePriority.UseTextAlignment = false;
            xrSummary4.FormatString = "{0:#}";
            xrSummary4.Func = DevExpress.XtraReports.UI.SummaryFunc.Count;
            xrSummary4.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
            this.xrLabel7.Summary = xrSummary4;
            this.xrLabel7.Text = "[QuantidadeTransacoes]";
            this.xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrLabel7.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel7_BeforePrint);
            // 
            // xrLabel6
            // 
            this.xrLabel6.BorderColor = System.Drawing.Color.LightGray;
            this.xrLabel6.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel6.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel6.LocationFloat = new DevExpress.Utils.PointFloat(12.50035F, 0F);
            this.xrLabel6.Name = "xrLabel6";
            this.xrLabel6.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel6.SizeF = new System.Drawing.SizeF(355.1328F, 16.66667F);
            this.xrLabel6.StylePriority.UseBorderColor = false;
            this.xrLabel6.StylePriority.UseBorders = false;
            this.xrLabel6.StylePriority.UseFont = false;
            this.xrLabel6.StylePriority.UseTextAlignment = false;
            this.xrLabel6.Text = "[TerminalConveniada]";
            this.xrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrLabel6.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel6_BeforePrint);
            // 
            // GroupFooter2
            // 
            this.GroupFooter2.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblSomaGrupoCliente,
            this.xrLabel5});
            this.GroupFooter2.HeightF = 15F;
            this.GroupFooter2.Level = 1;
            this.GroupFooter2.Name = "GroupFooter2";
            this.GroupFooter2.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand;
            // 
            // xrLabel5
            // 
            this.xrLabel5.BorderColor = System.Drawing.Color.LightGray;
            this.xrLabel5.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel5.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(12.50035F, 0F);
            this.xrLabel5.Name = "xrLabel5";
            this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel5.SizeF = new System.Drawing.SizeF(509.5896F, 15F);
            this.xrLabel5.StylePriority.UseBorderColor = false;
            this.xrLabel5.StylePriority.UseBorders = false;
            this.xrLabel5.StylePriority.UseFont = false;
            this.xrLabel5.StylePriority.UseTextAlignment = false;
            this.xrLabel5.Text = "[TerminalCliente]";
            this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrLabel5.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel5_BeforePrint);
            // 
            // GroupHeader2
            // 
            this.GroupHeader2.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel2});
            this.GroupHeader2.HeightF = 15F;
            this.GroupHeader2.Level = 1;
            this.GroupHeader2.Name = "GroupHeader2";
            // 
            // RPTRelacaoVendasClientePorConveniada
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageHeader,
            this.ReportFooter,
            this.GroupHeader1,
            this.GroupHeader2,
            this.GroupFooter1,
            this.GroupFooter2});
            this.Margins = new System.Drawing.Printing.Margins(0, 0, 100, 39);
            this.Version = "21.2";
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

	}

	#endregion

    private void xrLabel4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRControl cell = (XRControl)sender;
        
        if (cell.Text.Length > 0)
        {
            cell.Text = "Valor Total: " + Convert.ToDouble(cell.Text).ToString("R$ #,##0.00 ; -R$ #,##0.00");
        }
    }

    private void xrTableCell10_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRControl cell = (XRControl)sender;
        if (cell.Text.Length > 0)
        {
            cell.Text = Convert.ToDouble(cell.Text).ToString("#,##0.00 ; -#,##0.00");
        }
    }

    private void lblSomaGrupoCliente_SummaryReset(object sender, EventArgs e)
    {
        // Reset the result each time a group is printed. 
        SomaGrupoCliente = 0;
    }

    private void lblSomaGrupoCliente_SummaryRowChanged(object sender, EventArgs e)
    {
        // Calculate a summary. 
        SomaGrupoCliente += double.Parse(GetCurrentColumnValue("ValorLancamento").ToString());
    }

    private void lblSomaGrupoCliente_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
    {
        // Round the result, so that a pack will be taken into account 
        // even if it contains only one unit. 
        e.Result = SomaGrupoCliente;
        e.Handled = true;
    }

    private void lblSomaGrupoConveniada_SummaryReset(object sender, EventArgs e)
    {
        // Reset the result each time a group is printed. 
        SomaGrupoConveniada = 0;
    }

    private void lblSomaGrupoConveniada_SummaryRowChanged(object sender, EventArgs e)
    {
        // Calculate a summary. 
        SomaGrupoConveniada += double.Parse(GetCurrentColumnValue("ValorLancamento").ToString());
    }

    private void lblSomaGrupoConveniada_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
    {
        // Round the result, so that a pack will be taken into account 
        // even if it contains only one unit. 
        e.Result = SomaGrupoConveniada;
        e.Handled = true;
    }

    private void xrLabel2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRControl cell = (XRControl)sender;

        if (cell.Text.Length > 0)
        {
            cell.Text = "Cliente: " + cell.Text;
        }
    }

    private void xrLabel3_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRControl cell = (XRControl)sender;

        if (cell.Text.Length > 0)
        {
            cell.Text = "Conveniada: " + cell.Text;
        }
    }

    private void xrLabel6_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRControl cell = (XRControl)sender;

        if (cell.Text.Length > 0)
        {
            cell.Text = "Conveniada: " + cell.Text;
        }
    }

    private void xrLabel7_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRControl cell = (XRControl)sender;

        if (cell.Text.Length > 0)
        {
            cell.Text = "Transações da Conveniada: " + cell.Text;
        }
    }

    private void xrLabel5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRControl cell = (XRControl)sender;

        if (cell.Text.Length > 0)
        {
            cell.Text = "Cliente: " + cell.Text;
        }
    }
}
