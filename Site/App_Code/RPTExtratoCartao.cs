using System;
using System.Collections.Generic;
using System.Drawing;
using DevExpress.XtraReports.UI;
using FeirasBrasilcardDLL;
using FrameWorkBrasilCard;

/// <summary>
/// Summary description for RPTExtratoCartao
/// </summary>
public class RPTExtratoCartao : DevExpress.XtraReports.UI.XtraReport
{
	private DevExpress.XtraReports.UI.DetailBand Detail;
	private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
	private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private XRPictureBox xrPictureBox1;
    private PageHeaderBand PageHeader;
    private XRLabel lbltitulo;
    private XRPageInfo xrPageInfo1;
    private XRLabel clnusuario;
    private XRPageInfo xrPageInfo2;
    private XRLabel lblClientePeriodo;
    private XRLabel lblCnpj;
    private XRLine xrLine1;
    private XRLabel lblClienteNome;
    private XRLabel lblClienteCodigo;
    private XRLabel lblClientePlano;
    private XRLabel lblCpf;
    private XRLabel lblMatricula;
    private XRLabel lblNomeCompleto;
    private XRLabel lblCartao;
    private XRLabel lblStatus;
    private XRLabel lblNomeLotacao1;
    private XRLabel lblNomeLotacao2;
    private XRTable xrTable2;
    private XRTableRow xrTableRow2;
    private XRTableCell xrTableCell7;
    private XRTableCell xrTableCell4;
    private XRTableCell xrTableCell8;
    private XRTableCell xrTableCell10;
    private XRTableCell xrTableCell6;
    private XRTable xrTable1;
    private XRTableRow xrTableRow1;
    private XRTableCell xrTableCell2;
    private XRTableCell xrTableCell1;
    private XRTableCell xrTableCell3;
    private XRTableCell xrTableCell12;
    private XRTableCell xrTableCell14;
    private ReportFooterBand ReportFooter;
    private XRLabel lblLimiteCredito;
    private XRLabel xrLabel5;
    private XRLabel lblSaldoAtual;
    private XRLabel xrLabel2;
    private XRLabel lblSomaValor;
    private XRLabel xrLabel3;
    private XRLabel xrLabel1;
	/// <summary>
	/// Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;
    
    private XRTableCell xrTableCell5;
    private XRTableCell xrTableCell9;
    private XRTableCell xrTableCell11;
    private XRTableCell xrTableCell13;

    Criptografia cript = new Criptografia();
    Autenticacao autentica = new Autenticacao();
    SegurancaApp segurancaController = new SegurancaApp();

    //public RPTRelacaoCartoes(string LG,string SN,string ST,string QP)
    public RPTExtratoCartao(string LG, string SN, string FI, string CL, string CU, string SE, string DI, string DF, string QP, string CI, string CO, string PY, string VP)
    {
        InitializeComponent();
        //
        // TODO: Add constructor logic here
        //
        // Bind the report to data.
        if (VP == "S")
        {
            CarregaDados(LG, SN, FI, CL, CU, SE, DI, DF, QP, CI, CO, PY);
        }
    }

    private void CarregaDados(string LG, string SN, string FI, string CL, string CU, string SE, string DI, string DF, string QP, string CI, string CO, string PY)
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

        Lancamento usuario = new Lancamento();

        if (FI != null)
        {
            usuario.FilialCliente = int.Parse(FI);
        }

        if (CL != null)
        {
            usuario.CodigoCliente = int.Parse(CL);
        }

        if (CU != null)
        {
            usuario.CodigoUsuario = int.Parse(CU);
        }

        if (SE != null)
        {
            usuario.SequenciaUsuario = SE;
        }

        if (DI != null)
        {
            usuario.DataInicialPlano = DI;
        }

        if (DF != null)
        {
            usuario.DataFinalPlano = DF;
        }

        if (QP != null)
        {
            usuario.QtdPeriodosPlano = int.Parse(QP);
        }

        if (CI != null)
        {
            usuario.ColunaNome = CI;
        }

        if (CO != null)
        {
            usuario.ColunaOrdenada = CO;
        }

        Lancamento lanc = new Lancamento();
        
        Lancamento usu = new Lancamento();
        usu.buscaDadosCabecalioExtratoCartao(usuario);

        lblClienteNome.Text = "Empresa: " + usuario.NomeCliente;
        lblCnpj.Text = "CNPJ: " + usuario.CnpjCliente;
        lblClienteCodigo.Text = "Código: " + usuario.FilialCliente.ToString().PadLeft(6, '0') + "-" + usuario.CodigoCliente.ToString().PadLeft(6, '0');
        lblClientePeriodo.Text = "Período: " + usuario.DataInicialPlano + " a " + usuario.DataFinalPlano;
        lblClientePlano.Text = "Plano Fechamento: " + usuario.PlanoCliente.ToUpper();

        lblNomeCompleto.Text = "Nome Completo: " + usuario.NomeCompleto;
        lblCpf.Text = "CPF: " + usuario.Cpf;
        lblMatricula.Text = "Matrícula: " + usuario.Matricula;
        lblCartao.Text = "Cartão: " + usuario.Cartao;
        lblStatus.Text = "Status: " + usuario.DescricaoStatusUsuario;
        lblNomeLotacao1.Text = "Nome Lotação 1: " + usuario.NomeLotacao1;
        lblNomeLotacao2.Text = "Nome Lotação 2: " + usuario.NomeLotacao2;

        lblLimiteCredito.Text = "R$ " + usuario.LimiteCredito.ToString("#,##0.00");
        lblSaldoAtual.Text = "R$ " + usuario.SaldoAtual.ToString("#,##0.00");

        List<Lancamento> lista = new List<Lancamento>();
        lista = lanc.BuscaComprasCartao(usuario);

        this.DataSource = lista;

        lblSomaValor.DataBindings.Add("Text", this.DataSource, "ValorLancamento").ToString();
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
            string resourceFileName = "RPTExtratoCartao.resx";
            System.Resources.ResourceManager resources = global::Resources.RPTExtratoCartao.ResourceManager;
            DevExpress.XtraReports.UI.XRSummary xrSummary1 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary2 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary3 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary4 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary5 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary6 = new DevExpress.XtraReports.UI.XRSummary();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell13 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell9 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell12 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell14 = new DevExpress.XtraReports.UI.XRTableCell();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.xrPictureBox1 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell8 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell11 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell6 = new DevExpress.XtraReports.UI.XRTableCell();
            this.lblNomeLotacao2 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblNomeLotacao1 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblCpf = new DevExpress.XtraReports.UI.XRLabel();
            this.lblMatricula = new DevExpress.XtraReports.UI.XRLabel();
            this.lblNomeCompleto = new DevExpress.XtraReports.UI.XRLabel();
            this.lblCartao = new DevExpress.XtraReports.UI.XRLabel();
            this.lblStatus = new DevExpress.XtraReports.UI.XRLabel();
            this.lblClientePeriodo = new DevExpress.XtraReports.UI.XRLabel();
            this.lblCnpj = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLine1 = new DevExpress.XtraReports.UI.XRLine();
            this.lblClienteNome = new DevExpress.XtraReports.UI.XRLabel();
            this.lblClienteCodigo = new DevExpress.XtraReports.UI.XRLabel();
            this.lblClientePlano = new DevExpress.XtraReports.UI.XRLabel();
            this.lbltitulo = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.clnusuario = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPageInfo2 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.lblLimiteCredito = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSaldoAtual = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSomaValor = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.Detail.HeightF = 15F;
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
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(9.999998F, 0F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable1.SizeF = new System.Drawing.SizeF(827.4996F, 15F);
            this.xrTable1.StylePriority.UseBorderColor = false;
            this.xrTable1.StylePriority.UseBorders = false;
            this.xrTable1.StylePriority.UseFont = false;
            this.xrTable1.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrTable1_BeforePrint);
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell2,
            this.xrTableCell1,
            this.xrTableCell3,
            this.xrTableCell13,
            this.xrTableCell9,
            this.xrTableCell12,
            this.xrTableCell14});
            this.xrTableRow1.Name = "xrTableRow1";
            this.xrTableRow1.Weight = 1D;
            // 
            // xrTableCell2
            // 
            this.xrTableCell2.Name = "xrTableCell2";
            this.xrTableCell2.StylePriority.UseTextAlignment = false;
            this.xrTableCell2.Text = "[DataLancamento]";
            this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell2.Weight = 0.48953826508198184D;
            // 
            // xrTableCell1
            // 
            this.xrTableCell1.Name = "xrTableCell1";
            this.xrTableCell1.StylePriority.UseTextAlignment = false;
            this.xrTableCell1.Text = "[DescricaoHistorico]";
            this.xrTableCell1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell1.Weight = 0.57526113327315365D;
            // 
            // xrTableCell3
            // 
            this.xrTableCell3.Name = "xrTableCell3";
            this.xrTableCell3.StylePriority.UseTextAlignment = false;
            this.xrTableCell3.Text = "[NomeConveniada]";
            this.xrTableCell3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell3.Weight = 0.89911110839338926D;
            // 
            // xrTableCell13
            // 
            this.xrTableCell13.Name = "xrTableCell13";
            this.xrTableCell13.StylePriority.UseTextAlignment = false;
            this.xrTableCell13.Text = "[TerminalConveniada]";
            this.xrTableCell13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell13.Weight = 0.5069642586325902D;
            // 
            // xrTableCell9
            // 
            this.xrTableCell9.Name = "xrTableCell9";
            this.xrTableCell9.StylePriority.UseTextAlignment = false;
            this.xrTableCell9.Text = "[NumeroDocumento]";
            this.xrTableCell9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell9.Weight = 0.27324822695451312D;
            // 
            // xrTableCell12
            // 
            this.xrTableCell12.Name = "xrTableCell12";
            this.xrTableCell12.StylePriority.UseTextAlignment = false;
            this.xrTableCell12.Text = "[CodigoAutorizacao]";
            this.xrTableCell12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell12.Weight = 0.28567392003773634D;
            // 
            // xrTableCell14
            // 
            this.xrTableCell14.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrTableCell14.Name = "xrTableCell14";
            this.xrTableCell14.Scripts.OnPrintOnPage = "xrTableCell14_PrintOnPage";
            this.xrTableCell14.StylePriority.UseFont = false;
            this.xrTableCell14.StylePriority.UseTextAlignment = false;
            xrSummary1.FormatString = "{0:n2}";
            this.xrTableCell14.Summary = xrSummary1;
            this.xrTableCell14.Text = "[ValorLancamento]";
            this.xrTableCell14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell14.Weight = 0.42716435798412122D;
            this.xrTableCell14.WordWrap = false;
            this.xrTableCell14.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrTableCell14_BeforePrint);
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
            this.BottomMargin.HeightF = 44.16663F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Arial Narrow", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrLabel1.Multiline = true;
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(850F, 44.16663F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = resources.GetString("xrLabel1.Text");
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleJustify;
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable2,
            this.lblNomeLotacao2,
            this.lblNomeLotacao1,
            this.lblCpf,
            this.lblMatricula,
            this.lblNomeCompleto,
            this.lblCartao,
            this.lblStatus,
            this.lblClientePeriodo,
            this.lblCnpj,
            this.xrLine1,
            this.lblClienteNome,
            this.lblClienteCodigo,
            this.lblClientePlano,
            this.lbltitulo,
            this.xrPageInfo1,
            this.clnusuario,
            this.xrPageInfo2});
            this.PageHeader.HeightF = 169.0417F;
            this.PageHeader.Name = "PageHeader";
            // 
            // xrTable2
            // 
            this.xrTable2.BorderColor = System.Drawing.Color.LightGray;
            this.xrTable2.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(9.999344F, 154.0417F);
            this.xrTable2.Name = "xrTable2";
            this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow2});
            this.xrTable2.SizeF = new System.Drawing.SizeF(827.5F, 15F);
            this.xrTable2.StylePriority.UseBorderColor = false;
            this.xrTable2.StylePriority.UseBorders = false;
            this.xrTable2.StylePriority.UseFont = false;
            // 
            // xrTableRow2
            // 
            this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell7,
            this.xrTableCell4,
            this.xrTableCell8,
            this.xrTableCell11,
            this.xrTableCell5,
            this.xrTableCell10,
            this.xrTableCell6});
            this.xrTableRow2.Name = "xrTableRow2";
            this.xrTableRow2.Weight = 1D;
            // 
            // xrTableCell7
            // 
            this.xrTableCell7.Name = "xrTableCell7";
            this.xrTableCell7.StylePriority.UseTextAlignment = false;
            this.xrTableCell7.Text = "Data Lançamento";
            this.xrTableCell7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell7.Weight = 0.47326980217221215D;
            // 
            // xrTableCell4
            // 
            this.xrTableCell4.Name = "xrTableCell4";
            this.xrTableCell4.StylePriority.UseTextAlignment = false;
            this.xrTableCell4.Text = "Histórico";
            this.xrTableCell4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell4.Weight = 0.55614389304954026D;
            // 
            // xrTableCell8
            // 
            this.xrTableCell8.Name = "xrTableCell8";
            this.xrTableCell8.StylePriority.UseTextAlignment = false;
            this.xrTableCell8.Text = "Conveniada";
            this.xrTableCell8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell8.Weight = 0.8692315039596118D;
            // 
            // xrTableCell11
            // 
            this.xrTableCell11.Name = "xrTableCell11";
            this.xrTableCell11.StylePriority.UseTextAlignment = false;
            this.xrTableCell11.Text = "Terminal";
            this.xrTableCell11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell11.Weight = 0.49011689722288471D;
            // 
            // xrTableCell5
            // 
            this.xrTableCell5.Name = "xrTableCell5";
            this.xrTableCell5.StylePriority.UseTextAlignment = false;
            this.xrTableCell5.Text = "NSU";
            this.xrTableCell5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell5.Weight = 0.26416727324011491D;
            // 
            // xrTableCell10
            // 
            this.xrTableCell10.Name = "xrTableCell10";
            this.xrTableCell10.StylePriority.UseTextAlignment = false;
            this.xrTableCell10.Text = "Autorização";
            this.xrTableCell10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell10.Weight = 0.27618054434123157D;
            // 
            // xrTableCell6
            // 
            this.xrTableCell6.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrTableCell6.Name = "xrTableCell6";
            this.xrTableCell6.StylePriority.UseFont = false;
            this.xrTableCell6.StylePriority.UseTextAlignment = false;
            this.xrTableCell6.Text = "Valor";
            this.xrTableCell6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell6.Weight = 0.41297009677610064D;
            // 
            // lblNomeLotacao2
            // 
            this.lblNomeLotacao2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeLotacao2.LocationFloat = new DevExpress.Utils.PointFloat(9.999413F, 127.7917F);
            this.lblNomeLotacao2.Name = "lblNomeLotacao2";
            this.lblNomeLotacao2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblNomeLotacao2.SizeF = new System.Drawing.SizeF(589.9998F, 15F);
            this.lblNomeLotacao2.StylePriority.UseFont = false;
            this.lblNomeLotacao2.StylePriority.UseTextAlignment = false;
            this.lblNomeLotacao2.Text = "lblNomeLotacao2";
            this.lblNomeLotacao2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblNomeLotacao1
            // 
            this.lblNomeLotacao1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeLotacao1.LocationFloat = new DevExpress.Utils.PointFloat(9.999413F, 112.7917F);
            this.lblNomeLotacao1.Name = "lblNomeLotacao1";
            this.lblNomeLotacao1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblNomeLotacao1.SizeF = new System.Drawing.SizeF(590.0005F, 15F);
            this.lblNomeLotacao1.StylePriority.UseFont = false;
            this.lblNomeLotacao1.StylePriority.UseTextAlignment = false;
            this.lblNomeLotacao1.Text = "lblNomeLotacao1";
            this.lblNomeLotacao1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblCpf
            // 
            this.lblCpf.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCpf.LocationFloat = new DevExpress.Utils.PointFloat(599.9995F, 82.79166F);
            this.lblCpf.Name = "lblCpf";
            this.lblCpf.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCpf.SizeF = new System.Drawing.SizeF(237.5F, 15F);
            this.lblCpf.StylePriority.UseFont = false;
            this.lblCpf.StylePriority.UseTextAlignment = false;
            this.lblCpf.Text = "lblCpf";
            this.lblCpf.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblMatricula
            // 
            this.lblMatricula.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatricula.LocationFloat = new DevExpress.Utils.PointFloat(599.9994F, 97.79169F);
            this.lblMatricula.Name = "lblMatricula";
            this.lblMatricula.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblMatricula.SizeF = new System.Drawing.SizeF(237.5F, 15F);
            this.lblMatricula.StylePriority.UseFont = false;
            this.lblMatricula.StylePriority.UseTextAlignment = false;
            this.lblMatricula.Text = "lblMatricula";
            this.lblMatricula.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblNomeCompleto
            // 
            this.lblNomeCompleto.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeCompleto.LocationFloat = new DevExpress.Utils.PointFloat(9.999413F, 82.79166F);
            this.lblNomeCompleto.Name = "lblNomeCompleto";
            this.lblNomeCompleto.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblNomeCompleto.SizeF = new System.Drawing.SizeF(563.5417F, 15F);
            this.lblNomeCompleto.StylePriority.UseFont = false;
            this.lblNomeCompleto.StylePriority.UseTextAlignment = false;
            this.lblNomeCompleto.Text = "lblNomeCompleto";
            this.lblNomeCompleto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblCartao
            // 
            this.lblCartao.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartao.LocationFloat = new DevExpress.Utils.PointFloat(9.999413F, 97.79169F);
            this.lblCartao.Name = "lblCartao";
            this.lblCartao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCartao.SizeF = new System.Drawing.SizeF(237.5F, 15F);
            this.lblCartao.StylePriority.UseFont = false;
            this.lblCartao.StylePriority.UseTextAlignment = false;
            this.lblCartao.Text = "lblCartao";
            this.lblCartao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.LocationFloat = new DevExpress.Utils.PointFloat(599.9998F, 112.7917F);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblStatus.SizeF = new System.Drawing.SizeF(237.4996F, 15F);
            this.lblStatus.StylePriority.UseFont = false;
            this.lblStatus.StylePriority.UseTextAlignment = false;
            this.lblStatus.Text = "lblStatus";
            this.lblStatus.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblClientePeriodo
            // 
            this.lblClientePeriodo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientePeriodo.LocationFloat = new DevExpress.Utils.PointFloat(624.9993F, 47.29166F);
            this.lblClientePeriodo.Name = "lblClientePeriodo";
            this.lblClientePeriodo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblClientePeriodo.SizeF = new System.Drawing.SizeF(212.5F, 15F);
            this.lblClientePeriodo.StylePriority.UseFont = false;
            this.lblClientePeriodo.StylePriority.UseTextAlignment = false;
            this.lblClientePeriodo.Text = "lblClientePeriodo";
            this.lblClientePeriodo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblCnpj
            // 
            this.lblCnpj.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCnpj.LocationFloat = new DevExpress.Utils.PointFloat(624.9993F, 32.29166F);
            this.lblCnpj.Name = "lblCnpj";
            this.lblCnpj.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCnpj.SizeF = new System.Drawing.SizeF(212.5F, 15F);
            this.lblCnpj.StylePriority.UseFont = false;
            this.lblCnpj.StylePriority.UseTextAlignment = false;
            this.lblCnpj.Text = "lblCnpj";
            this.lblCnpj.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLine1
            // 
            this.xrLine1.LocationFloat = new DevExpress.Utils.PointFloat(9.999481F, 80.79167F);
            this.xrLine1.Name = "xrLine1";
            this.xrLine1.SizeF = new System.Drawing.SizeF(827.4999F, 2F);
            // 
            // lblClienteNome
            // 
            this.lblClienteNome.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClienteNome.LocationFloat = new DevExpress.Utils.PointFloat(9.999413F, 47.29166F);
            this.lblClienteNome.Name = "lblClienteNome";
            this.lblClienteNome.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblClienteNome.SizeF = new System.Drawing.SizeF(563.5417F, 15F);
            this.lblClienteNome.StylePriority.UseFont = false;
            this.lblClienteNome.StylePriority.UseTextAlignment = false;
            this.lblClienteNome.Text = "lblClienteNome";
            this.lblClienteNome.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblClienteCodigo
            // 
            this.lblClienteCodigo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClienteCodigo.LocationFloat = new DevExpress.Utils.PointFloat(9.999413F, 62.29166F);
            this.lblClienteCodigo.Name = "lblClienteCodigo";
            this.lblClienteCodigo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblClienteCodigo.SizeF = new System.Drawing.SizeF(200F, 15F);
            this.lblClienteCodigo.StylePriority.UseFont = false;
            this.lblClienteCodigo.StylePriority.UseTextAlignment = false;
            this.lblClienteCodigo.Text = "lblClienteCodigo";
            this.lblClienteCodigo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblClientePlano
            // 
            this.lblClientePlano.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientePlano.LocationFloat = new DevExpress.Utils.PointFloat(537.4995F, 62.29166F);
            this.lblClientePlano.Name = "lblClientePlano";
            this.lblClientePlano.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblClientePlano.SizeF = new System.Drawing.SizeF(300F, 15F);
            this.lblClientePlano.StylePriority.UseFont = false;
            this.lblClientePlano.StylePriority.UseTextAlignment = false;
            this.lblClientePlano.Text = "lblClientePlano";
            this.lblClientePlano.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lbltitulo
            // 
            this.lbltitulo.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitulo.LocationFloat = new DevExpress.Utils.PointFloat(300F, 0F);
            this.lbltitulo.Name = "lbltitulo";
            this.lbltitulo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbltitulo.SizeF = new System.Drawing.SizeF(223.3332F, 28.04166F);
            this.lbltitulo.StylePriority.UseFont = false;
            this.lbltitulo.StylePriority.UseTextAlignment = false;
            this.lbltitulo.Text = "EXTRATO CARTÃO";
            this.lbltitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrPageInfo1
            // 
            this.xrPageInfo1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrPageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(774.9994F, 0F);
            this.xrPageInfo1.Name = "xrPageInfo1";
            this.xrPageInfo1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrPageInfo1.SizeF = new System.Drawing.SizeF(62.5F, 22.99999F);
            this.xrPageInfo1.StylePriority.UseFont = false;
            this.xrPageInfo1.StylePriority.UseTextAlignment = false;
            this.xrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // clnusuario
            // 
            this.clnusuario.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clnusuario.LocationFloat = new DevExpress.Utils.PointFloat(9.999413F, 32.29166F);
            this.clnusuario.Multiline = true;
            this.clnusuario.Name = "clnusuario";
            this.clnusuario.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.clnusuario.SizeF = new System.Drawing.SizeF(76.95313F, 15F);
            this.clnusuario.StylePriority.UseFont = false;
            this.clnusuario.StylePriority.UseTextAlignment = false;
            this.clnusuario.Text = "DATA/HORA:";
            this.clnusuario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrPageInfo2
            // 
            this.xrPageInfo2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrPageInfo2.LocationFloat = new DevExpress.Utils.PointFloat(86.95255F, 32.29166F);
            this.xrPageInfo2.Name = "xrPageInfo2";
            this.xrPageInfo2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
            this.xrPageInfo2.SizeF = new System.Drawing.SizeF(101.0417F, 15F);
            this.xrPageInfo2.StylePriority.UseFont = false;
            this.xrPageInfo2.StylePriority.UseTextAlignment = false;
            this.xrPageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrPageInfo2.TextFormatString = "{0:dd/MM/yyyy HH:mm}";
            // 
            // ReportFooter
            // 
            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblLimiteCredito,
            this.xrLabel5,
            this.lblSaldoAtual,
            this.xrLabel2,
            this.lblSomaValor,
            this.xrLabel3});
            this.ReportFooter.HeightF = 64.00003F;
            this.ReportFooter.Name = "ReportFooter";
            // 
            // lblLimiteCredito
            // 
            this.lblLimiteCredito.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblLimiteCredito.LocationFloat = new DevExpress.Utils.PointFloat(527.4998F, 34.00003F);
            this.lblLimiteCredito.Name = "lblLimiteCredito";
            this.lblLimiteCredito.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblLimiteCredito.SizeF = new System.Drawing.SizeF(309.9998F, 15F);
            this.lblLimiteCredito.StylePriority.UseFont = false;
            this.lblLimiteCredito.StylePriority.UseTextAlignment = false;
            xrSummary2.FormatString = "R$ {0:n2}";
            xrSummary2.Func = DevExpress.XtraReports.UI.SummaryFunc.Count;
            xrSummary2.IgnoreNullValues = true;
            this.lblLimiteCredito.Summary = xrSummary2;
            this.lblLimiteCredito.Text = "lblLimiteCredito";
            this.lblLimiteCredito.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel5
            // 
            this.xrLabel5.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(389.9998F, 49.00003F);
            this.xrLabel5.Name = "xrLabel5";
            this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel5.SizeF = new System.Drawing.SizeF(137.5F, 15F);
            this.xrLabel5.StylePriority.UseFont = false;
            this.xrLabel5.StylePriority.UseTextAlignment = false;
            this.xrLabel5.Text = "Saldo Atual:";
            this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblSaldoAtual
            // 
            this.lblSaldoAtual.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoAtual.LocationFloat = new DevExpress.Utils.PointFloat(527.4998F, 49.00003F);
            this.lblSaldoAtual.Name = "lblSaldoAtual";
            this.lblSaldoAtual.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblSaldoAtual.SizeF = new System.Drawing.SizeF(309.9998F, 15F);
            this.lblSaldoAtual.StylePriority.UseFont = false;
            this.lblSaldoAtual.StylePriority.UseTextAlignment = false;
            xrSummary3.FormatString = "{0:n2}";
            this.lblSaldoAtual.Summary = xrSummary3;
            this.lblSaldoAtual.Text = "lblSaldoAtual";
            this.lblSaldoAtual.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel2
            // 
            this.xrLabel2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(389.9997F, 0F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(137.5F, 15F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            xrSummary4.FormatString = "{0:0.00}";
            this.xrLabel2.Summary = xrSummary4;
            this.xrLabel2.Text = "Total de Débitos:";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblSomaValor
            // 
            this.lblSomaValor.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblSomaValor.LocationFloat = new DevExpress.Utils.PointFloat(527.4998F, 0F);
            this.lblSomaValor.Name = "lblSomaValor";
            this.lblSomaValor.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblSomaValor.SizeF = new System.Drawing.SizeF(309.9998F, 15F);
            this.lblSomaValor.StylePriority.UseFont = false;
            this.lblSomaValor.StylePriority.UseTextAlignment = false;
            xrSummary5.FormatString = "R$ {0:n2}";
            xrSummary5.IgnoreNullValues = true;
            xrSummary5.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.lblSomaValor.Summary = xrSummary5;
            this.lblSomaValor.Text = "Sum([ValorLancamento])";
            this.lblSomaValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel3
            // 
            this.xrLabel3.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(389.9998F, 34.00001F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(137.5F, 15F);
            this.xrLabel3.StylePriority.UseFont = false;
            this.xrLabel3.StylePriority.UseTextAlignment = false;
            xrSummary6.FormatString = "{0:0.00}";
            this.xrLabel3.Summary = xrSummary6;
            this.xrLabel3.Text = "Limite de Crédito:";
            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // RPTExtratoCartao
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageHeader,
            this.ReportFooter});
            this.Margins = new System.Drawing.Printing.Margins(0, 0, 100, 44);
            this.Version = "21.2";
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

	}

	#endregion

    private void xrTableCell14_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRControl cell = (XRControl)sender;
        if (cell.Text.Length > 0)
        {
            cell.Text = Convert.ToDouble(cell.Text).ToString("#,##0.00 ; -#,##0.00");
        }
    }

    private void xrTable1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
    {
        XRTableRowCollection linhas = xrTable1.Rows;

        foreach (XRTableRow linha in linhas)
        {
            if (linha.Cells[1].Text == "COMPRA - PENDENTE")
            {
                linha.BackColor = Color.LightYellow;
            }
            else if (linha.Cells[1].Text == "COMPRA - ESTORNADA")
            {
                linha.BackColor = Color.LightBlue;
            }
            else
            {
                linha.BackColor = Color.Empty;
            }
        }
    }
}
