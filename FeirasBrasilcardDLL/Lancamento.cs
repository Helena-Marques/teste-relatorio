using System;
using System.Collections.Generic;
using FrameWorkBrasilCard;
using Oracle.DataAccess.Client;

namespace FeirasBrasilcardDLL
{
    public class Lancamento : Usuario
    {
        private string _dataLancamento;

        public string DataLancamento
        {
            get { return _dataLancamento; }
            set { _dataLancamento = value; }
        }

        private string _dataCompra;

        public string DataCompra
        {
            get { return _dataCompra; }
            set { _dataCompra = value; }
        }

        private string _descricaoHistorico;

        public string DescricaoHistorico
        {
            get { return _descricaoHistorico; }
            set { _descricaoHistorico = value; }
        }

        private int _historicoLancamento;

        public int HistoricoLancamento
        {
            get { return _historicoLancamento; }
            set { _historicoLancamento = value; }
        }

        private double _valorLancamento;

        public double ValorLancamento
        {
            get { return _valorLancamento; }
            set { _valorLancamento = value; }
        }

        private int _numeroParcela;

        public int NumeroParcela
        {
            get { return _numeroParcela; }
            set { _numeroParcela = value; }
        }

        private int _qtdeParcelas;

        public int QtdeParcelas
        {
            get { return _qtdeParcelas; }
            set { _qtdeParcelas = value; }
        }

        //usado para mostrar concatenado parcela/qtde parcelas no grid
        private string _parcelamento;

        public string Parcelamento
        {
            get { return _parcelamento; }
            set { _parcelamento = value; }
        }

        private string _sinalLancamento;

        public string SinalLancamento
        {
            get { return _sinalLancamento; }
            set { _sinalLancamento = value; }
        }

        private string _dataVencimentoPlano;

        public string DataVencimentoPlano
        {
            get { return _dataVencimentoPlano; }
            set { _dataVencimentoPlano = value; }
        }

        private string _vigenciaPlano;

        public string VigenciaPlano
        {
            get { return _vigenciaPlano; }
            set { _vigenciaPlano = value; }
        }

        private int _qtdPeriodosPlano;

        public int QtdPeriodosPlano
        {
            get { return _qtdPeriodosPlano; }
            set { _qtdPeriodosPlano = value; }
        }

        private string _tipoCartao;

        public string TipoCartao
        {
            get { return _tipoCartao; }
            set { _tipoCartao = value; }
        }

        private string _valor;

        public string Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }

        private string _vigenciaPlanoFuturo;

        public string VigenciaPlanoFuturo
        {
            get { return _vigenciaPlanoFuturo; }
            set { _vigenciaPlanoFuturo = value; }
        }

        private string _valorFormatadoFuturo;

        public string ValorFormatadoFuturo
        {
            get { return _valorFormatadoFuturo; }
            set { _valorFormatadoFuturo = value; }
        }

        private string _qteTransacao;

        public string QteTransacao
        {
            get { return _qteTransacao; }
            set { _qteTransacao = value; }
        }

        private double _valorMedio;

        public double ValorMedio
        {
            get { return _valorMedio; }
            set { _valorMedio = value; }
        }

        private string _statusTransacao;

        public string StatusTransacao
        {
            get { return _statusTransacao; }
            set { _statusTransacao = value; }
        }

        private string _mensagemMonitor;

        public string MensagemMonitor
        {
            get { return _mensagemMonitor; }
            set { _mensagemMonitor = value; }
        }

        private string _mensagemRecibo;

        public string MensagemRecibo
        {
            get { return _mensagemRecibo; }
            set { _mensagemRecibo = value; }
        }

        private int _codigoAutorizacao;

        public int CodigoAutorizacao
        {
            get { return _codigoAutorizacao; }
            set { _codigoAutorizacao = value; }
        }

        private string _codigoAutorizacaoOrginal;

        public string CodigoAutorizacaoOriginal
        {
            get { return _codigoAutorizacaoOrginal; }
            set { _codigoAutorizacaoOrginal = value; }
        }

        private string _valorExtenso;

        public string ValorExtenso
        {
            get { return _valorExtenso; }
            set { _valorExtenso = value; }
        }

        private string _codigoRetorno;

        public string CodigoRetorno
        {
            get { return _codigoRetorno; }
            set { _codigoRetorno = value; }
        }

        private string _numeroDocumento;

        public string NumeroDocumento
        {
            get { return _numeroDocumento; }
            set { _numeroDocumento = value; }
        }

        private string _numeroLote;

        public string NumeroLote
        {
            get { return _numeroLote; }
            set { _numeroLote = value; }
        }

        private int _contadorPosicao;

        public int ContadorPosicao
        {
            get { return _contadorPosicao; }
            set { _contadorPosicao = value; }
        }

        private string _percentualVenda;

        public string PercentualVenda
        {
            get { return _percentualVenda; }
            set { _percentualVenda = value; }
        }

        public List<Lancamento> buscaDadosCabecalioExtratoCartao(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT FILIAL_USUARIO, CLIENTE, CODIGO, NOME_COMPLETO, MATRICULA, SUBSTR(CPF,1,3)||'.'||SUBSTR(CPF,4,3)||'.'||SUBSTR(CPF,7,3)||'-'||SUBSTR(CPF,10,2) CPF, TO_CHAR(ADD_MONTHS(FUN_DATA_INICIAL_PLANO(FUN_PLANO_FEIRA(FILIAL_USUARIO,CLIENTE)),'" + RemoveSpecialCharactersAcento(_lancamento.QtdPeriodosPlano.ToString(), true) + "'),'DD/MM/YYYY') INICIO, TO_CHAR(ADD_MONTHS(FUN_DATA_FINAL_PLANO(FUN_PLANO_FEIRA(FILIAL_USUARIO,CLIENTE)),'" + RemoveSpecialCharactersAcento(_lancamento.QtdPeriodosPlano.ToString(),true) + "'),'DD/MM/YYYY') FIM, FUN_PLANO_FEIRA('" + _lancamento.FilialCliente + "','" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "') PLANO, DECODE(STATUS,'A','ATIVO','B','BLOQUEADO','C','CANCELADO','I','INATIVO','D','DESISTÊNCIA','E','EM ANÁLISE', 'S','SINISTRO',STATUS) STATUS, '3603 28'||SUBSTR(LPAD(CODIGO,8,0),1,2)||' '||SUBSTR(LPAD(CODIGO,8,0),3,4)||' '|| SUBSTR(LPAD(CODIGO,8,0),7,2)|| SEQUENCIA||DIGITO CARTAO, NVL(LIMITE_CREDITO,0) LIMITE_CREDITO, NVL(DECODE(STATUS,'C',0,SALDO_ATUAL),0) SALDO_ATUAL, FUN_GASTOS_USUARIO_FEIRA(FILIAL_USUARIO,CLIENTE, CODIGO,TO_CHAR(ADD_MONTHS(FUN_DATA_INICIAL_PLANO(FUN_PLANO_FEIRA(FILIAL_USUARIO,CLIENTE)),'" + RemoveSpecialCharacters(_lancamento.QtdPeriodosPlano.ToString(), true) + "'),'DD/MM/YYYY'),TO_CHAR(ADD_MONTHS(FUN_DATA_FINAL_PLANO(FUN_PLANO_FEIRA(FILIAL_USUARIO,CLIENTE)),'" + _lancamento.QtdPeriodosPlano + "'),'DD/MM/YYYY'),FUN_PLANO_FEIRA(FILIAL_USUARIO, CLIENTE)) TOTAL_GASTOS, FUN_NOME_CLIENTE_FEIRA('" + _lancamento.FilialCliente + "','" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "') NOME_CLIENTE, RETORNA_CNPJ_CPF_FEIRA(FILIAL_USUARIO, CLIENTE) CNPJ, NOME_LOTACAO1, NOME_LOTACAO2 FROM FEI_USUARIOS, DUAL WHERE FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "' AND CLIENTE = '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "' AND CODIGO = '" + RemoveSpecialCharacters(_lancamento.CodigoUsuario.ToString(), true) + "' AND SEQUENCIA = '" + RemoveSpecialCharacters(_lancamento.SequenciaUsuario, true) + "'";

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        _lancamento.FilialCliente = int.Parse(dr["FILIAL_USUARIO"].ToString());
                        _lancamento.CodigoCliente = int.Parse(dr["CLIENTE"].ToString());
                        _lancamento.CodigoUsuario = int.Parse(dr["CODIGO"].ToString());
                        _lancamento.NomeCompleto = dr["NOME_COMPLETO"].ToString();
                        _lancamento.Matricula = dr["MATRICULA"].ToString();
                        _lancamento.Cpf = dr["CPF"].ToString();
                        _lancamento.DataInicialPlano = dr["INICIO"].ToString();
                        _lancamento.DataFinalPlano = dr["FIM"].ToString();
                        _lancamento.PlanoCliente = dr["PLANO"].ToString();
                        _lancamento.DescricaoStatusUsuario = dr["STATUS"].ToString();
                        _lancamento.Cartao = dr["CARTAO"].ToString();
                        _lancamento.LimiteCredito = double.Parse(dr["LIMITE_CREDITO"].ToString());
                        _lancamento.SaldoAtual = double.Parse(dr["SALDO_ATUAL"].ToString().Trim());
                        _lancamento.ValorGastos = double.Parse(dr["TOTAL_GASTOS"].ToString());
                        _lancamento.NomeCliente = dr["NOME_CLIENTE"].ToString();
                        _lancamento.CnpjCliente = dr["CNPJ"].ToString();
                        _lancamento.NomeLotacao1 = dr["NOME_LOTACAO1"].ToString();
                        _lancamento.NomeLotacao2 = dr["NOME_LOTACAO2"].ToString();
                        _lancamento.QtdPeriodosPlano = _lancamento.QtdPeriodosPlano;

                        _lista.Add(_lancamento);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR OS LANÇAMENTO DO USUÁRIOS NO EXTRATO CARTÃO
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaComprasCartao(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT L.DATA_LANCAMENTO DATA_LANCAMENTO, DECODE(L.STATUS,'C',HIS.DESCRICAO,'P',TRIM(HIS.DESCRICAO) || ' - PENDENTE') DESCRICAO_HISTORICO, FUN_NOME_FEIRA(L.FILIAL_CONVENIADA,CONVENIADA,SEQUENCIA_CONVENIADA) CONVENIADA, TRIM(DECODE(L.SINAL,'C',-1*(L.VALOR),L.VALOR)) VALOR, L.SINAL, L.HISTORICO, FUN_NOME_CARTAO_FEIRA(USU.NOME_COMPLETO) NOME_USUARIO, TO_CHAR(L.DATA_AUTORIZACAO,'DD/MM/YYYY') DATA_COMPRA, L.CODIGO_AUTORIZACAO, L.STATUS, LPAD(L.NUMERO_DOCUMENTO,10,0) NUMERO_DOCUMENTO, LPAD(L.FILIAL_CONVENIADA,6,0)||'-'||LPAD(L.CONVENIADA,8,0)||'-'||LPAD(L.SEQUENCIA_CONVENIADA,2,0) TERMINAL, LPAD(USU.FILIAL_USUARIO,6,0) || '-' || LPAD(USU.CLIENTE,6,0) || ' - ' || FUN_NOME_CLIENTE_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE) TERMINAL_CLIENTE, '3603 28'||SUBSTR(LPAD(USU.CODIGO,8,0),1,2)||' '||SUBSTR(LPAD(USU.CODIGO,8,0),3,4)||' '|| SUBSTR(LPAD(USU.CODIGO,8,0),7,2)|| USU.SEQUENCIA||USU.DIGITO || ' - ' || USU.NOME_CARTAO CARTAO FROM FEI_LANCAMENTOS L, FEI_CLIENTES CLI, FEI_USUARIOS USU, FEI_HISTORICO_LANCAMENTOS HIS WHERE CLI.FILIAL = L.FILIAL_USUARIO AND CLI.CODIGO = L.CLIENTE AND USU.FILIAL_USUARIO = L.FILIAL_USUARIO AND USU.CLIENTE = L.CLIENTE AND USU.CODIGO = L.CODIGO_USUARIO AND USU.SEQUENCIA = L.SEQUENCIA_USUARIO AND L.HISTORICO = HIS.CODIGO AND L.COD_RETORNO = 000 AND L.SERVICO < 100 AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.GERADOR = 'U' AND L.FATURAR_LANCAMENTO = 'S'";

            if (_lancamento.FilialCliente != 0)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "'";
            }

            if (_lancamento.CodigoCliente != 0 && _lancamento.CodigoClienteFinal != 0)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "' AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true) + "' ";
            }
            else
            {
                sql = sql + " AND L.CLIENTE = '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "' ";
            }

            if (_lancamento.CodigoUsuario != 0)
            {
                sql = sql + " AND L.CODIGO_USUARIO = '" + RemoveSpecialCharacters(_lancamento.CodigoUsuario.ToString(),true) + "' ";
            }

            if (_lancamento.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "' ";
            }

            if (_lancamento.ColunaNome != "null" && _lancamento.ColunaOrdenada != "null" && _lancamento.ColunaNome != null && _lancamento.ColunaOrdenada != null)
            {
                switch (_lancamento.ColunaNome)
                {
                    case "DataLancamento":
                        _lancamento.ColunaNome = "DATA_LANCAMENTO";
                        break;
                    case "DescricaoHistorico":
                        _lancamento.ColunaNome = "DESCRICAO_HISTORICO";
                        break;
                    case "NomeConveniada":
                        _lancamento.ColunaNome = "CONVENIADA";
                        break;
                    case "SinalLancamento":
                        _lancamento.ColunaNome = "SINAL";
                        break;
                    case "DataCompra":
                        _lancamento.ColunaNome = "DATA_COMPRA";
                        break;
                    case "SequenciaUsuario":
                        _lancamento.ColunaNome = "SEQUENCIA_USUARIO";
                        break;
                    case "ValorLancamento":
                        _lancamento.ColunaNome = "VALOR";
                        break;
                    case "HistoricoLancamento":
                        _lancamento.ColunaNome = "HISTORICO";
                        break;
                    case "NumeroDocumento":
                        _lancamento.ColunaNome = "NUMERO_DOCUMENTO";
                        break;
                    case "TerminalConveniada":
                        _lancamento.ColunaNome = "TERMINAL";
                        break;
                }
                sql = sql + " ORDER BY " + _lancamento.ColunaNome + " " + _lancamento.ColunaOrdenada + " ";
            }
            else
            {
                sql = sql + " ORDER BY L.FILIAL_USUARIO, L.CLIENTE, L.CODIGO, L.DATA_LANCAMENTO DESC";
            }
            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.DataLancamento = dr["DATA_LANCAMENTO"].ToString();
                        lanc.DescricaoHistorico = dr["DESCRICAO_HISTORICO"].ToString();
                        lanc.NomeConveniada = dr["CONVENIADA"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VALOR"].ToString());
                        lanc.SinalLancamento = dr["SINAL"].ToString();
                        lanc.HistoricoLancamento = int.Parse(dr["HISTORICO"].ToString());
                        lanc.DataCompra = dr["DATA_COMPRA"].ToString();
                        lanc.CodigoAutorizacao = int.Parse(dr["CODIGO_AUTORIZACAO"].ToString());
                        lanc.StatusTransacao = dr["STATUS"].ToString();
                        lanc.NumeroDocumento = dr["NUMERO_DOCUMENTO"].ToString();
                        lanc.TerminalConveniada = dr["TERMINAL"].ToString();
                        lanc.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        lanc.NomeCompleto = dr["CARTAO"].ToString();

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// Método para buscar a hora do banco
        /// </summary>
        /// <returns></returns>
        public string BuscaHoraBanco()
        {
            string hora = "";

            DateTime agora = DateTime.Now;
            hora = agora.TimeOfDay.ToString().Remove(8).Replace(":", "");

            return hora;
        }

        /// <summary>
        /// METODO RESPONSAVEL POR GERAR A DATA PARA SER PASSADA P AS PROCEDURES
        /// </summary>
        /// <returns></returns>
        public string BuscaDataBanco()
        {
            string data = "";

            DateTime agora = DateTime.Now;

            //data = agora.Date.ToString().Remove(10).Replace("/", "");
            data = agora.Month.ToString().PadLeft(2, '0');
            data += agora.Day.ToString().PadLeft(2, '0');

            return data;
        }
        
        /// <summary>
        /// MÉTODO PARA MOSTRAR O TOTAL DAS VENDAS E O PERCENTUAL DE CADA CONVENIADA NOS CLIENTES ESCOLHIDOS
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaPercentualVenda(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(L.FILIAL_CONVENIADA,5,0)||'-'|| LPAD(L.CONVENIADA,8,0)||'-'|| L.SEQUENCIA_CONVENIADA TERMINAL, LPAD(L.FILIAL_CONVENIADA,5,0) FILIAL_CONVENIADA, LPAD(L.CONVENIADA,8,0) CONVENIADA, LPAD(L.SEQUENCIA_CONVENIADA,2,0) SEQUENCIA_CONVENIADA, FUN_NOME_RAZAO_CNV_FEIRA(L.CONVENIADA,L.FILIAL_CONVENIADA,L.SEQUENCIA_CONVENIADA) RAZAO_SOCIAL, FUN_NOME_FEIRA(L.FILIAL_CONVENIADA,L.CONVENIADA,L.SEQUENCIA_CONVENIADA) ABREVIATURA, NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)),0) VENDAS, CASE WHEN '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "' = 0 THEN TO_CHAR(ROUND(NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)) / FUN_VENDAS_CNV_FEI('" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true) + "', L.FILIAL_USUARIO),0)* 100,3),'990D000') ELSE TO_CHAR(ROUND(NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)) / FUN_VENDAS_CNV_FEI_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "'),0)* 100,3),'990D000')END ||'%' PERCENTUAL, FUN_NOME_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "') NOME_GRUPO_CLIENTE FROM FEI_LANCAMENTOS L, FEI_CLIENTES CLI WHERE TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.PLANO_FECHAMENTO = FUN_PLANO_FEIRA(L.FILIAL_USUARIO, L.CLIENTE) AND L.FILIAL_USUARIO = CLI.FILIAL AND L.CLIENTE = CLI.CODIGO AND L.COD_RETORNO = '000' AND L.STATUS = 'C' AND L.GERADOR = 'C' AND L.FATURAR_LANCAMENTO = 'S' AND L.SERVICO < 100 ";

            if (_lancamento.FilialCliente != 0 && _lancamento.CodigoCliente != 0 && _lancamento.CodigoClienteFinal != 0)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(),true) + "' AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(),true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(),true) + "' ";
            }

            if (_lancamento.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "' ";
            }

            if (_lancamento.ColunaNome != "null" && _lancamento.ColunaOrdenada != "null" && _lancamento.ColunaNome != null && _lancamento.ColunaOrdenada != null)
            {
                switch (_lancamento.ColunaNome)
                {
                    case "TerminalConveniada":
                        _lancamento.ColunaNome = "TERMINAL";
                        break;
                    case "RazaoSocial":
                        _lancamento.ColunaNome = "RAZAO_SOCIAL";
                        break;
                    case "NomeConveniada":
                        _lancamento.ColunaNome = "ABREVIATURA";
                        break;
                    case "ValorLancamento":
                        _lancamento.ColunaNome = "VENDAS";
                        break;
                    case "PercentualVenda":
                        _lancamento.ColunaNome = "PERCENTUAL";
                        break;
                }
                sql = sql + " GROUP BY L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA, L.FILIAL_USUARIO ORDER BY " + RemoveSpecialCharacters(_lancamento.ColunaNome,true) + " " + RemoveSpecialCharacters(_lancamento.ColunaOrdenada,true) + " ";
            }
            else
            {
                sql = sql + " GROUP BY L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA, L.FILIAL_USUARIO ORDER BY PERCENTUAL DESC";
            }
            
            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalConveniada = dr["TERMINAL"].ToString();
                        lanc.FilialConveniada = int.Parse(dr["FILIAL_CONVENIADA"].ToString());
                        lanc.CodigoConveniada = int.Parse(dr["CONVENIADA"].ToString());
                        lanc.SequenciaConveniada = dr["SEQUENCIA_CONVENIADA"].ToString();
                        lanc.RazaoSocial = dr["RAZAO_SOCIAL"].ToString();
                        lanc.NomeConveniada = dr["ABREVIATURA"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;
                        lanc.PercentualVenda = dr["PERCENTUAL"].ToString();
                        lanc.DescricaoGrupoCliente = dr["NOME_GRUPO_CLIENTE"].ToString();

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                _lista = null;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR O TOTAL DAS VENDAS E O PERCENTUAL DE CADA CONVENIADA (MATRIZ E FILIAL) NOS CLIENTES ESCOLHIDOS
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaPercentualVendaMatriz(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(L.FILIAL_CONVENIADA,5,0)||'-'|| LPAD(L.CONVENIADA,8,0) || '-' || LPAD(L.SEQUENCIA_CONVENIADA,2,0) TERMINAL, LPAD(L.FILIAL_CONVENIADA,5,0) FILIAL_CONVENIADA, LPAD(L.CONVENIADA,8,0) CONVENIADA, LPAD(L.SEQUENCIA_CONVENIADA,2,0) SEQUENCIA_CONVENIADA, FUN_NOME_MATRIZ_CNV_FEIRA(L.CONVENIADA,L.FILIAL_CONVENIADA) RAZAO_SOCIAL, FUN_NOME_MATRIZ_FEIRA(L.FILIAL_CONVENIADA,L.CONVENIADA) ABREVIATURA, NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)),0) VENDAS, CASE WHEN '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "' = 0 THEN TO_CHAR(ROUND(NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)) / FUN_VENDAS_CNV_FEI('" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true) + "', L.FILIAL_USUARIO),0)* 100,3),'990D000') ELSE TO_CHAR(ROUND(NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)) / FUN_VENDAS_CNV_FEI_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "'),0)* 100,3),'990D000')END ||'%' PERCENTUAL, FUN_NOME_GRUPO_CLI('" + _lancamento.GrupoCliente + "') NOME_GRUPO_CLIENTE FROM FEI_LANCAMENTOS L, FEI_CLIENTES CLI WHERE TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.PLANO_FECHAMENTO = FUN_PLANO_FEIRA(L.FILIAL_USUARIO, L.CLIENTE) AND L.FILIAL_USUARIO = CLI.FILIAL AND L.CLIENTE = CLI.CODIGO AND L.COD_RETORNO = '000' AND L.STATUS = 'C' AND L.GERADOR = 'C' AND L.FATURAR_LANCAMENTO = 'S' AND L.SERVICO < 100 AND SUBSTR(L.SEQUENCIA_CONVENIADA,0,1) = '0' ";

            if (_lancamento.FilialCliente != 0 && _lancamento.CodigoCliente != 0 && _lancamento.CodigoClienteFinal != 0)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(),true) + "' AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(),true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(),true) + "' ";
            }

            if (_lancamento.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "' ";
            }

            if (_lancamento.ColunaNome != "null" && _lancamento.ColunaOrdenada != "null" && _lancamento.ColunaNome != null && _lancamento.ColunaOrdenada != null)
            {
                switch (_lancamento.ColunaNome)
                {
                    case "TerminalConveniada":
                        _lancamento.ColunaNome = "TERMINAL";
                        break;
                    case "RazaoSocial":
                        _lancamento.ColunaNome = "RAZAO_SOCIAL";
                        break;
                    case "NomeConveniada":
                        _lancamento.ColunaNome = "ABREVIATURA";
                        break;
                    case "ValorLancamento":
                        _lancamento.ColunaNome = "VENDAS";
                        break;
                    case "PercentualVenda":
                        _lancamento.ColunaNome = "PERCENTUAL";
                        break;
                }

                sql = sql + " GROUP BY L.FILIAL_CONVENIADA, L.CONVENIADA, L.FILIAL_USUARIO, L.SEQUENCIA_CONVENIADA ORDER BY " + RemoveSpecialCharacters(_lancamento.ColunaNome,true) + " " + RemoveSpecialCharacters(_lancamento.ColunaOrdenada,true) + " ";
            }
            else
            {
                sql = sql + " GROUP BY L.FILIAL_CONVENIADA, L.CONVENIADA, L.FILIAL_USUARIO, L.SEQUENCIA_CONVENIADA ORDER BY PERCENTUAL DESC";
            }

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalConveniada = dr["TERMINAL"].ToString();
                        lanc.FilialConveniada = int.Parse(dr["FILIAL_CONVENIADA"].ToString());
                        lanc.CodigoConveniada = int.Parse(dr["CONVENIADA"].ToString());
                        lanc.SequenciaConveniada = dr["SEQUENCIA_CONVENIADA"].ToString();
                        lanc.RazaoSocial = dr["RAZAO_SOCIAL"].ToString();
                        lanc.NomeConveniada = dr["ABREVIATURA"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;
                        lanc.PercentualVenda = dr["PERCENTUAL"].ToString();
                        lanc.DescricaoGrupoCliente = dr["NOME_GRUPO_CLIENTE"].ToString();

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR O TOTAL DAS VENDAS E O PERCENTUAL DE CADA CONVENIADA MATRIZ (SOMANDO OS VALORES DAS FILIAIS) NOS CLIENTES ESCOLHIDOS
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaPercentualVendaMatrizFilial(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(L.FILIAL_CONVENIADA,5,0)||'-'|| LPAD(L.CONVENIADA,8,0) TERMINAL, LPAD(L.FILIAL_CONVENIADA,5,0) FILIAL_CONVENIADA, LPAD(L.CONVENIADA,8,0) CONVENIADA, FUN_NOME_MATRIZ_CNV_FEIRA(L.CONVENIADA,L.FILIAL_CONVENIADA) RAZAO_SOCIAL, FUN_NOME_MATRIZ_FEIRA(L.FILIAL_CONVENIADA,L.CONVENIADA) ABREVIATURA, NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)),0) VENDAS, CASE WHEN '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "' = 0 THEN TO_CHAR(ROUND(NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)) / FUN_VENDAS_CNV_FEI('" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true) + "', L.FILIAL_USUARIO),0)* 100,3),'990D000') ELSE TO_CHAR(ROUND(NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)) / FUN_VENDAS_CNV_FEI_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "'),0)* 100,3),'990D000')END ||'%' PERCENTUAL, FUN_NOME_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "') NOME_GRUPO_CLIENTE FROM FEI_LANCAMENTOS L, FEI_CLIENTES CLI WHERE TRUNC(L.DATA_LANCAMENTO) >= '" + _lancamento.DataInicialPlano + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.PLANO_FECHAMENTO = FUN_PLANO_FEIRA(L.FILIAL_USUARIO, L.CLIENTE) AND L.FILIAL_USUARIO = CLI.FILIAL AND L.CLIENTE = CLI.CODIGO AND L.COD_RETORNO = '000' AND L.STATUS = 'C' AND L.GERADOR = 'C' AND L.FATURAR_LANCAMENTO = 'S' AND L.SERVICO < 100 ";

            if (_lancamento.FilialCliente != 0 && _lancamento.CodigoCliente != 0 && _lancamento.CodigoClienteFinal != 0)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(),true) + "' AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(),true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(),true) + "' ";
            }

            if (_lancamento.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "' ";
            }
            
            if (_lancamento.ColunaNome != "null" && _lancamento.ColunaOrdenada != "null" && _lancamento.ColunaNome != null && _lancamento.ColunaOrdenada != null)
            {
                switch (_lancamento.ColunaNome)
                {
                    case "TerminalConveniada":
                        _lancamento.ColunaNome = "TERMINAL";
                        break;
                    case "RazaoSocial":
                        _lancamento.ColunaNome = "RAZAO_SOCIAL";
                        break;
                    case "NomeConveniada":
                        _lancamento.ColunaNome = "ABREVIATURA";
                        break;
                    case "ValorLancamento":
                        _lancamento.ColunaNome = "VENDAS";
                        break;
                    case "PercentualVenda":
                        _lancamento.ColunaNome = "PERCENTUAL";
                        break;
                }

                sql = sql + " GROUP BY L.FILIAL_CONVENIADA, L.CONVENIADA, L.FILIAL_USUARIO ORDER BY " + RemoveSpecialCharacters(_lancamento.ColunaNome,true) + " " + RemoveSpecialCharacters(_lancamento.ColunaOrdenada,true) + " ";
            }
            else
            {
                sql = sql + " GROUP BY L.FILIAL_CONVENIADA, L.CONVENIADA, L.FILIAL_USUARIO ORDER BY PERCENTUAL DESC";
            }

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalConveniada = dr["TERMINAL"].ToString();
                        lanc.FilialConveniada = int.Parse(dr["FILIAL_CONVENIADA"].ToString());
                        lanc.CodigoConveniada = int.Parse(dr["CONVENIADA"].ToString());
                        lanc.RazaoSocial = dr["RAZAO_SOCIAL"].ToString();
                        lanc.NomeConveniada = dr["ABREVIATURA"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;
                        lanc.PercentualVenda = dr["PERCENTUAL"].ToString();
                        lanc.DescricaoGrupoCliente = dr["NOME_GRUPO_CLIENTE"].ToString();

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA GERAR O RELATÓRIO DE VENDAS CONVENIADAS POR CLIENTE
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaVendaClientePorConveniada(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(USU.FILIAL_USUARIO,6,0) || '-' || LPAD(USU.CLIENTE,6,0) || ' - ' || FUN_NOME_CLIENTE_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE) TERMINAL_CLIENTE, LPAD(CNV.FILIAL,5,0) || '-' || LPAD(CNV.CODIGO,8,0) || '-' || LPAD(CNV.SEQUENCIA,2,0) || ' - ' || CNV.ABREVIATURA TERMINAL_CONVENIADA, TO_CHAR(L.DATA_LANCAMENTO,'DD/MM/YYYY') DATA_LANCAMENTO, DECODE(L.STATUS,'C',HIS.DESCRICAO,'P',TRIM(HIS.DESCRICAO) || ' - PENDENTE') HISTORICO, '3603 28'||SUBSTR(LPAD(USU.CODIGO,8,0),1,2)||' '||SUBSTR(LPAD(USU.CODIGO,8,0),3,4)||' '|| SUBSTR(LPAD(USU.CODIGO,8,0),7,2)|| USU.SEQUENCIA||USU.DIGITO CARTAO, USU.NOME_COMPLETO, L.CODIGO_AUTORIZACAO, SUM(DECODE(L.SINAL,'C',-1*(L.VALOR),L.VALOR)) VENDAS FROM FEI_LANCAMENTOS L, FEI_HISTORICO_LANCAMENTOS HIS, FEI_USUARIOS USU, FEI_CONVENIADAS CNV WHERE L.FILIAL_USUARIO = USU.FILIAL_USUARIO AND L.CLIENTE = USU.CLIENTE AND L.CODIGO_USUARIO = USU.CODIGO AND L.SEQUENCIA_USUARIO = USU.SEQUENCIA AND L.FILIAL_CONVENIADA = CNV.FILIAL AND L.CONVENIADA = CNV.CODIGO AND L.SEQUENCIA_CONVENIADA = CNV.SEQUENCIA AND L.HISTORICO = HIS.CODIGO AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "' AND L.COD_RETORNO = '000' AND L.GERADOR = 'U' AND L.SERVICO < 100 AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.FATURAR_LANCAMENTO = 'S' AND L.STATUS = 'C'";

            #region ifs

            if (_lancamento.CodigoCliente != 0)
            {
                sql = sql + " AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(),true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(),true) + "' ";
            }

            if (_lancamento.FilialConveniada != 0 && _lancamento.CodigoConveniada != 0 && _lancamento.SequenciaConveniada != null && _lancamento.SequenciaConveniada != "")
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' AND L.SEQUENCIA_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada,true) + "'";
            }

            if (_lancamento.GrupoConveniada != 0)
            {
                sql = sql + " AND CNV.GRUPO_CONVENIADAS = '" + RemoveSpecialCharacters(_lancamento.GrupoConveniada.ToString(),true) + "' ";
            }

            if (_lancamento.NumeroDocumento != null && _lancamento.NumeroDocumento != "")
            {
                sql = sql + " AND L.BINA = '" + RemoveSpecialCharacters(_lancamento.NumeroDocumento,true) + "' ";
            }

            sql = sql + " GROUP BY L.DATA_LANCAMENTO, L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA, L.STATUS, CNV.FILIAL, CNV.CODIGO, CNV.SEQUENCIA, CNV.ABREVIATURA, HIS.DESCRICAO, USU.FILIAL_USUARIO,  USU.CLIENTE,  USU.CODIGO, USU.SEQUENCIA, USU.DIGITO, USU.NOME_COMPLETO, L.CODIGO_AUTORIZACAO, L.VALOR ORDER BY USU.CLIENTE, CNV.CODIGO, CNV.SEQUENCIA, TO_CHAR(L.DATA_LANCAMENTO,'DD/MM/YYYY')";
            #endregion

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        lanc.TerminalConveniada = dr["TERMINAL_CONVENIADA"].ToString();
                        lanc.DataLancamento = dr["DATA_LANCAMENTO"].ToString();
                        lanc.DescricaoHistorico = dr["HISTORICO"].ToString();
                        lanc.Cartao = dr["CARTAO"].ToString();
                        lanc.NomeCompleto = dr["NOME_COMPLETO"].ToString();
                        lanc.CodigoAutorizacao = int.Parse(dr["CODIGO_AUTORIZACAO"].ToString());
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA GERAR O RELATÓRIO EXTRATO DE VENDAS CONVENIADAS
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaExtratoVendaConveniada(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(CNV.FILIAL,5,0) || '-' || LPAD(CNV.CODIGO,8,0) || '-' || LPAD(CNV.SEQUENCIA,2,0) || ' - ' || CNV.ABREVIATURA TERMINAL_CONVENIADA, TO_DATE(TO_CHAR(L.DATA_LANCAMENTO,'DD/MM/RR HH24:MI:SS'),'DD/MM/RR HH24:MI:SS') DATA_LANCAMENTO, DECODE(L.STATUS,'C',HIS.DESCRICAO,'P',TRIM(HIS.DESCRICAO) || ' - PENDENTE') HISTORICO, USU.NOME_COMPLETO, L.CODIGO_AUTORIZACAO, SUM(DECODE(L.SINAL,'D',-1*(L.VALOR),L.VALOR)) VENDAS, LPAD(L.CLIENTE,6,0) || '-' || LPAD(L.CODIGO_USUARIO,8,0) CARTAO FROM FEI_LANCAMENTOS L, FEI_HISTORICO_LANCAMENTOS HIS, FEI_USUARIOS USU, FEI_CONVENIADAS CNV WHERE L.FILIAL_USUARIO = USU.FILIAL_USUARIO AND L.CLIENTE = USU.CLIENTE AND L.CODIGO_USUARIO = USU.CODIGO AND L.SEQUENCIA_USUARIO = USU.SEQUENCIA AND L.FILIAL_CONVENIADA = CNV.FILIAL AND L.CONVENIADA = CNV.CODIGO AND L.SEQUENCIA_CONVENIADA = CNV.SEQUENCIA AND L.HISTORICO = HIS.CODIGO AND L.COD_RETORNO = '000' AND L.GERADOR = 'C' AND L.SERVICO < 100 AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.FATURAR_LANCAMENTO = 'S' AND L.STATUS = 'C'";

            #region ifs

            if (_lancamento.FilialConveniada != 0 && _lancamento.CodigoConveniada != 0 && _lancamento.SequenciaConveniada != null && _lancamento.SequenciaConveniada != "")
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' AND L.SEQUENCIA_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada,true) + "'";
            }

            if (_lancamento.GrupoConveniada != 0)
            {
                sql = sql + " AND CNV.GRUPO_CONVENIADAS = '" + RemoveSpecialCharacters(_lancamento.GrupoConveniada.ToString(),true) + "' ";
            }

            if (_lancamento.NumeroDocumento != null && _lancamento.NumeroDocumento != "")
            {
                sql = sql + " AND L.BINA = '" + RemoveSpecialCharacters(_lancamento.NumeroDocumento,true) + "' ";
            }

            sql = sql + " GROUP BY L.DATA_LANCAMENTO, L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA, L.STATUS, CNV.FILIAL, CNV.CODIGO, CNV.SEQUENCIA, CNV.ABREVIATURA, HIS.DESCRICAO, USU.FILIAL_USUARIO,  USU.CLIENTE,  USU.CODIGO, USU.SEQUENCIA, USU.DIGITO, USU.NOME_COMPLETO, L.CODIGO_AUTORIZACAO, L.VALOR, L.CLIENTE, L.CODIGO_USUARIO ORDER BY TO_DATE(TO_CHAR(L.DATA_LANCAMENTO,'DD/MM/RR HH24:MI:SS'),'DD/MM/RR HH24:MI:SS'), CNV.CODIGO, CNV.SEQUENCIA, USU.CLIENTE";

            #endregion

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalConveniada = dr["TERMINAL_CONVENIADA"].ToString();
                        lanc.DataLancamento = dr["DATA_LANCAMENTO"].ToString();
                        lanc.DescricaoHistorico = dr["HISTORICO"].ToString();
                        lanc.NomeCompleto = dr["NOME_COMPLETO"].ToString();
                        lanc.CodigoAutorizacao = int.Parse(dr["CODIGO_AUTORIZACAO"].ToString());
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;
                        lanc.Cartao = dr["CARTAO"].ToString();

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR O TOTAL DAS VENDAS E A QUANTIDADE DE TRANSAÇÕES
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaValorTotalVendaFeira(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT CASE WHEN '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "' = 0 THEN TRIM(TO_CHAR(FUN_QTDE_TRANSACOES_CLI('" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "','" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "'), '999G990')) ELSE TRIM(TO_CHAR(FUN_QTDE_TRANSACOES_CLI_GRUPO('" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "','" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "','" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "'), '999G990')) END TRANSACOES, CASE WHEN '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "' = 0 THEN NVL(FUN_VENDAS_CNV_FEI('" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "'),0) ELSE NVL(FUN_VENDAS_CNV_FEI_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "'),0) END TOTAL, FUN_NOME_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "') NOME_GRUPO_CLIENTE FROM DUAL";

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.QteTransacao = dr["TRANSACOES"].ToString();
                        lanc.ValorTransacoes = double.Parse(dr["TOTAL"].ToString());
                        lanc.DescricaoGrupoCliente = dr["NOME_GRUPO_CLIENTE"].ToString();

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA GERAR O RELATÓRIO EXTRATO DE VENDAS CONVENIADAS MATRIZ E FILIAIS JUNTOS
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaExtratoVendaConveniadaMatrizFilial(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(L.FILIAL_CONVENIADA,5,0) || '-' || LPAD(L.CONVENIADA,8,0) || '-' || LPAD(L.SEQUENCIA_CONVENIADA,2,0) || ' - ' || CNV.ABREVIATURA TERMINAL_CONVENIADA, TO_DATE(TO_CHAR(L.DATA_LANCAMENTO,'DD/MM/RR HH24:MI:SS'),'DD/MM/RR HH24:MI:SS') DATA_LANCAMENTO, DECODE(L.STATUS,'C',HIS.DESCRICAO,'P',TRIM(HIS.DESCRICAO) || ' - PENDENTE') HISTORICO, USU.NOME_COMPLETO, L.CODIGO_AUTORIZACAO, SUM(DECODE(L.SINAL,'D',-1*(L.VALOR),L.VALOR)) VENDAS, LPAD(L.CLIENTE,6,0) || '-' || LPAD(L.CODIGO_USUARIO,8,0) CARTAO FROM FEI_LANCAMENTOS L, FEI_HISTORICO_LANCAMENTOS HIS, FEI_USUARIOS USU, FEI_CONVENIADAS CNV WHERE L.FILIAL_USUARIO = USU.FILIAL_USUARIO AND L.CLIENTE = USU.CLIENTE AND L.CODIGO_USUARIO = USU.CODIGO AND L.SEQUENCIA_USUARIO = USU.SEQUENCIA AND L.FILIAL_CONVENIADA = CNV.FILIAL AND L.CONVENIADA = CNV.CODIGO AND L.SEQUENCIA_CONVENIADA = CNV.SEQUENCIA AND L.HISTORICO = HIS.CODIGO AND L.COD_RETORNO = '000' AND L.GERADOR = 'C' AND L.SERVICO < 100 AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + _lancamento.DataFinalPlano + "' AND L.FATURAR_LANCAMENTO = 'S' AND L.STATUS = 'C'";

            #region ifs

            if (_lancamento.FilialConveniada != 0 && _lancamento.CodigoConveniada != 0)
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' ";
            }

            if (_lancamento.GrupoConveniada != 0)
            {
                sql = sql + " AND CNV.GRUPO_CONVENIADAS = '" + RemoveSpecialCharacters(_lancamento.GrupoConveniada.ToString(),true) + "' ";
            }

            if (_lancamento.NumeroDocumento != null && _lancamento.NumeroDocumento != "")
            {
                sql = sql + " AND L.BINA = '" + RemoveSpecialCharacters(_lancamento.NumeroDocumento,true) + "' ";
            }

            sql = sql + " GROUP BY L.DATA_LANCAMENTO, L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA, L.STATUS, CNV.ABREVIATURA, HIS.DESCRICAO, USU.FILIAL_USUARIO,  USU.CLIENTE,  USU.CODIGO, USU.SEQUENCIA, USU.DIGITO, USU.NOME_COMPLETO, L.CODIGO_AUTORIZACAO, L.VALOR, L.CLIENTE, L.CODIGO_USUARIO ORDER BY TO_DATE(TO_CHAR(L.DATA_LANCAMENTO,'DD/MM/RR HH24:MI:SS'),'DD/MM/RR HH24:MI:SS'), L.CONVENIADA, L.SEQUENCIA_CONVENIADA, USU.CLIENTE";

            #endregion

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalConveniada = dr["TERMINAL_CONVENIADA"].ToString();
                        lanc.DataLancamento = dr["DATA_LANCAMENTO"].ToString();
                        lanc.DescricaoHistorico = dr["HISTORICO"].ToString();
                        lanc.NomeCompleto = dr["NOME_COMPLETO"].ToString();
                        lanc.CodigoAutorizacao = int.Parse(dr["CODIGO_AUTORIZACAO"].ToString());
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;
                        lanc.Cartao = dr["CARTAO"].ToString();

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA GERAR O RELATÓRIO DE VENDAS CONVENIADAS POR CLIENTE
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaVendaConveniadaPorCliente(Lancamento _lancamento)
        {
            string orderByMF = "";
            string selectTerminal = "";

            if (_lancamento.TipoConta == "MF")
            {
                selectTerminal = "LPAD(L.FILIAL_CONVENIADA,5,0) || '-' || LPAD(L.CONVENIADA,8,0) || ' - ' || FUN_NOME_MATRIZ_FEIRA(L.FILIAL_CONVENIADA,L.CONVENIADA) ";
            }
            else
            {
                selectTerminal = " LPAD(L.FILIAL_CONVENIADA,5,0) || '-' || LPAD(L.CONVENIADA,8,0) || '-' || LPAD(L.SEQUENCIA_CONVENIADA,2,0) || ' - ' || FUN_NOME_FEIRA(L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA) ";
            }

            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(USU.FILIAL_USUARIO,6,0) || '-' || LPAD(USU.CLIENTE,6,0) || ' - ' || FUN_NOME_CLIENTE_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE) TERMINAL_CLIENTE, " + selectTerminal + " TERMINAL_CONVENIADA, TO_CHAR(L.DATA_LANCAMENTO,'DD/MM/YYYY') DATA_LANCAMENTO, DECODE(L.STATUS,'C',HIS.DESCRICAO,'P',TRIM(HIS.DESCRICAO) || ' - PENDENTE') HISTORICO, '3603 28'|| SUBSTR(LPAD(USU.CODIGO,8,0),1,2)||' '||SUBSTR(LPAD(USU.CODIGO,8,0),3,4)||' '|| SUBSTR(LPAD(USU.CODIGO,8,0),7,2)|| USU.SEQUENCIA||USU.DIGITO CARTAO, USU.NOME_COMPLETO, L.CODIGO_AUTORIZACAO, DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR) VENDAS FROM FEI_LANCAMENTOS L, FEI_HISTORICO_LANCAMENTOS HIS, FEI_USUARIOS USU, FEI_CLIENTES CLI WHERE L.FILIAL_USUARIO = USU.FILIAL_USUARIO AND L.CLIENTE = USU.CLIENTE AND L.CODIGO_USUARIO = USU.CODIGO AND L.SEQUENCIA_USUARIO = USU.SEQUENCIA AND L.FILIAL_USUARIO = CLI.FILIAL AND L.CLIENTE = CLI.CODIGO AND L.HISTORICO = HIS.CODIGO AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "' AND L.COD_RETORNO = '000' AND L.GERADOR = 'C' AND L.SERVICO < 100 AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.FATURAR_LANCAMENTO = 'S' AND L.STATUS = 'C'";
            #region ifs

            if (_lancamento.CodigoCliente != 0 && _lancamento.CodigoClienteFinal != 0)
            {
                sql = sql + " AND L.CLIENTE BETWEEN LPAD('" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(),true) + "',6,0) AND LPAD('" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(),true) + "',6,0) ";
            }

            if (_lancamento.FilialConveniada != 0 && _lancamento.CodigoConveniada != 0 && _lancamento.SequenciaConveniada != null && _lancamento.SequenciaConveniada != "")
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' AND L.SEQUENCIA_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada,true) + "'";
            }

            if (_lancamento.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "' ";
            }

            if (_lancamento.NumeroDocumento != null && _lancamento.NumeroDocumento != "")
            {
                sql = sql + " AND L.BINA = '" + RemoveSpecialCharacters(_lancamento.NumeroDocumento,true) + "' ";
            }

            if (_lancamento.TipoConta == "S") //quando for o filtro matriz sim
            {
                sql = sql + " AND SUBSTR(L.SEQUENCIA_CONVENIADA,0,1) = '0' ";
            }

            if (_lancamento.TipoConta == "MF") //quando for o filtro matriz/filial
            {
                if (_lancamento.SequenciaConveniada != null && _lancamento.SequenciaConveniada != "")
                {
                    sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' AND L.SEQUENCIA_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada,true) + "'";
                }
                else if (_lancamento.FilialConveniada != 0 && _lancamento.CodigoConveniada != 0)
                {
                    sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' ";
                }
            }
            else
            {
                orderByMF = "L.SEQUENCIA_CONVENIADA,";
            }

            sql = sql + " ORDER BY USU.CLIENTE, L.CONVENIADA, '" + orderByMF + "', TO_CHAR(L.DATA_LANCAMENTO,'DD/MM/YYYY')";
            #endregion

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        lanc.TerminalConveniada = dr["TERMINAL_CONVENIADA"].ToString();
                        lanc.DataLancamento = dr["DATA_LANCAMENTO"].ToString();
                        lanc.DescricaoHistorico = dr["HISTORICO"].ToString();
                        lanc.Cartao = dr["CARTAO"].ToString();
                        lanc.NomeCompleto = dr["NOME_COMPLETO"].ToString();
                        lanc.CodigoAutorizacao = int.Parse(dr["CODIGO_AUTORIZACAO"].ToString());
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA GERAR O RELATÓRIO DE VENDAS CLIENTE POR CONVENIADA SINTÉTICO
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaVendaConveniadaPorClientePorSintetico(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(L.FILIAL_USUARIO,6,0) || '-' || LPAD(L.CLIENTE,6,0) TERMINAL_CLIENTE, FUN_NOME_CLIENTE_FEIRA(L.FILIAL_USUARIO, L.CLIENTE) NOME_CLIENTE, RETORNA_CNPJ_CPF(L.FILIAL_USUARIO, L.CLIENTE) CNPJ, LPAD(L.FILIAL_CONVENIADA,5,0) || '-' || LPAD(L.CONVENIADA,8,0) || '-' || LPAD(L.SEQUENCIA_CONVENIADA,2,0) || ' - ' || FUN_NOME_CONVENIADA_FEIRA(L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA) || ' - CNPJ: ' || RETORNA_CNPJ_CPF_CNV(L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA) TERMINAL_CONVENIADA, SUM(DECODE(L.SINAL,'D',-1*(L.VALOR),L.VALOR)) VENDAS, FUN_NOME_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(), true) + "') NOME_GRUPO_CLIENTE FROM FEI_LANCAMENTOS L, FEI_CLIENTES CLI WHERE L.FILIAL_USUARIO = CLI.FILIAL AND L.CLIENTE = CLI.CODIGO AND L.COD_RETORNO = '000' AND L.GERADOR = 'C' AND L.SERVICO < 100 AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.FATURAR_LANCAMENTO = 'S' AND L.STATUS = 'C' ";

            #region if

            if (_lancamento.FilialCliente != 0 && _lancamento.CodigoCliente != 0 && _lancamento.CodigoClienteFinal != 0)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(),true) + "' AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(),true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(),true) + "' ";
            }

            if (_lancamento.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "' ";
            }

            if (_lancamento.SequenciaConveniada != null && _lancamento.SequenciaConveniada != "")
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' AND L.SEQUENCIA_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada,true) + "'";
            }
            else if (_lancamento.FilialConveniada != 0 && _lancamento.CodigoConveniada != 0)
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' ";
            }

            if (_lancamento.NumeroDocumento != null && _lancamento.NumeroDocumento != "")
            {
                sql = sql + " AND L.BINA = '" + RemoveSpecialCharacters(_lancamento.NumeroDocumento,true) + "' ";
            }

            sql = sql + " GROUP BY L.FILIAL_USUARIO, L.CLIENTE, L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA ORDER BY L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA, L.FILIAL_USUARIO, L.CLIENTE";

            #endregion

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        lanc.TerminalConveniada = dr["TERMINAL_CONVENIADA"].ToString();
                        lanc.NomeCliente = dr["NOME_CLIENTE"].ToString();
                        lanc.CnpjCliente = dr["CNPJ"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;
                        lanc.DescricaoGrupoCliente = dr["NOME_GRUPO_CLIENTE"].ToString();

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA GERAR O RELATÓRIO DE VENDAS CLIENTE POR CONVENIADA SINTÉTICO MATRIZ
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaVendaConveniadaPorClienteSinteticoMatriz(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(L.FILIAL_USUARIO,6,0) || '-' || LPAD(L.CLIENTE,6,0) TERMINAL_CLIENTE, FUN_NOME_CLIENTE_FEIRA(L.FILIAL_USUARIO, L.CLIENTE) NOME_CLIENTE, RETORNA_CNPJ_CPF(L.FILIAL_USUARIO, L.CLIENTE) CNPJ, LPAD(L.FILIAL_CONVENIADA,5,0) || '-' || LPAD(L.CONVENIADA,8,0) || ' - ' || FUN_NOME_MATRIZ_FEIRA(L.FILIAL_CONVENIADA,L.CONVENIADA) || ' - CNPJ: ' || RETORNA_CNPJ_CPF_CNV_MATRIZ(L.FILIAL_CONVENIADA, L.CONVENIADA) TERMINAL_CONVENIADA, NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)),0) VENDAS, FUN_NOME_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "') NOME_GRUPO_CLIENTE FROM FEI_LANCAMENTOS L, FEI_CLIENTES CLI WHERE L.FILIAL_USUARIO = CLI.FILIAL AND L.CLIENTE = CLI.CODIGO AND L.COD_RETORNO = '000' AND L.GERADOR = 'C' AND L.SERVICO < 100 AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano,true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano,true) + "' AND L.FATURAR_LANCAMENTO = 'S' AND SUBSTR(L.SEQUENCIA_CONVENIADA,0,1) = '0' AND L.STATUS = 'C' ";

            #region ifs

            if (_lancamento.FilialCliente != 0 && _lancamento.CodigoCliente != 0 && _lancamento.CodigoClienteFinal != 0)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(),true) + "' AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(),true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(),true) + "' ";
            }

            if (_lancamento.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "' ";
            }

            if (_lancamento.FilialConveniada != 0 && _lancamento.CodigoConveniada != 0)
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = LPAD('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "',5,0) AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' ";
            }

            if (_lancamento.NumeroDocumento != null && _lancamento.NumeroDocumento != "")
            {
                sql = sql + " AND L.BINA = '" + RemoveSpecialCharacters(_lancamento.NumeroDocumento,true) + "' ";
            }

            sql = sql + " GROUP BY L.FILIAL_USUARIO, L.CLIENTE, L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA ORDER BY L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA, L.FILIAL_USUARIO, L.CLIENTE";

            #endregion

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        lanc.TerminalConveniada = dr["TERMINAL_CONVENIADA"].ToString();
                        lanc.NomeCliente = dr["NOME_CLIENTE"].ToString();
                        lanc.CnpjCliente = dr["CNPJ"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;
                        lanc.DescricaoGrupoCliente = dr["NOME_GRUPO_CLIENTE"].ToString();

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA GERAR O RELATÓRIO DE VENDAS CLIENTE POR CONVENIADA SINTÉTICO MATRIZ/FILIAL
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaVendaConveniadaPorClienteSinteticoMatrizFilial(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT LPAD(L.FILIAL_USUARIO,6,0) || '-' || LPAD(L.CLIENTE,6,0) TERMINAL_CLIENTE, FUN_NOME_CLIENTE_FEIRA(L.FILIAL_USUARIO, L.CLIENTE) NOME_CLIENTE, RETORNA_CNPJ_CPF(L.FILIAL_USUARIO, L.CLIENTE) CNPJ, LPAD(L.FILIAL_CONVENIADA,5,0) || '-' || LPAD(L.CONVENIADA,8,0) || ' - ' || FUN_NOME_MATRIZ_FEIRA(L.FILIAL_CONVENIADA,L.CONVENIADA) || ' - CNPJ: ' || RETORNA_CNPJ_CPF_CNV_MATRIZ(L.FILIAL_CONVENIADA, L.CONVENIADA) TERMINAL_CONVENIADA, NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)),0) VENDAS, FUN_NOME_GRUPO_CLI('" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "') NOME_GRUPO_CLIENTE FROM FEI_LANCAMENTOS L, FEI_CLIENTES CLI WHERE L.FILIAL_USUARIO = CLI.FILIAL AND L.CLIENTE = CLI.CODIGO AND L.COD_RETORNO = '000' AND L.GERADOR = 'C' AND L.SERVICO < 100 AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano,true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano,true) + "' AND L.FATURAR_LANCAMENTO = 'S' AND L.STATUS = 'C' ";

            #region ifs

            if (_lancamento.FilialCliente != 0 && _lancamento.CodigoCliente != 0 && _lancamento.CodigoClienteFinal != 0)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(),true) + "' AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(),true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(),true) + "' ";
            }

            if (_lancamento.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_lancamento.GrupoCliente.ToString(),true) + "' ";
            }

            if (_lancamento.SequenciaConveniada != null && _lancamento.SequenciaConveniada != "")
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "' AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' AND L.SEQUENCIA_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada,true) + "'";
            }
            else if (_lancamento.FilialConveniada != 0 && _lancamento.CodigoConveniada != 0)
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(),true) + "' AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(),true) + "' ";
            }

            if (_lancamento.NumeroDocumento != null && _lancamento.NumeroDocumento != "")
            {
                sql = sql + " AND L.BINA = '" + RemoveSpecialCharacters(_lancamento.NumeroDocumento,true) + "' ";
            }

            sql = sql + " GROUP BY L.FILIAL_USUARIO, L.CLIENTE, L.FILIAL_CONVENIADA, L.CONVENIADA ORDER BY TERMINAL_CONVENIADA, L.FILIAL_USUARIO, L.CLIENTE";

            #endregion

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaValorTotal = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        lanc.TerminalConveniada = dr["TERMINAL_CONVENIADA"].ToString();
                        lanc.NomeCliente = dr["NOME_CLIENTE"].ToString();
                        lanc.CnpjCliente = dr["CNPJ"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VENDAS"].ToString());
                        somaValorTotal += lanc.ValorLancamento;
                        lanc.ValorTransacoes = somaValorTotal;
                        lanc.DescricaoGrupoCliente = dr["NOME_GRUPO_CLIENTE"].ToString();

                        cont++;

                        lanc.ContadorPosicao = cont;

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR OS LANÇAMENTO DE TRANSFERENCIA ENTRE DEPARTAMENTOS
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaTransferenciaEntreDepartamentos(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT L.*, L.CARTAO_CREDITO_DESTINO || ' - ' || L.NOME_CARTAO_DESTINO CARTAO_DESTINO FROM THE (SELECT CAST (FUN_RELACAO_TRANSF_DEPART('" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "', '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "','" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "','" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "') AS ADEB.TB_RELACAO_TRANSF_DEPARTAMENTO) FROM DUAL) L ORDER BY L.DATA_TRANSFERENCIA, L.NOME_CARTAO_DESTINO ASC";
           
            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.DataLancamento = dr["DATA_TRANSFERENCIA"].ToString();
                        lanc.DescricaoHistorico = dr["HISTORICO_DESTINO"].ToString();
                        lanc.NomeCartao = dr["NOME_CARTAO_ORIGEM"].ToString();
                        lanc.NumeroLote = dr["CARTAO_DEBITO_ORIGEM"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VALOR"].ToString());
                        lanc.DescricaoStatusCli = dr["DEPARTAMENTO_ORIGEM"].ToString();
                        lanc.DescricaoStatusCnv = dr["DEPARTAMENTO_DESTINO"].ToString();
                        lanc.CodigoAutorizacao = int.Parse(dr["CODIGO_AUTORIZACAO"].ToString());
                        lanc.NumeroDocumento = dr["CARTAO_DESTINO"].ToString();

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR OS LANÇAMENTOS DE VENDA POR DEPARTAMENTOS
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaExtratoVendaDepartamentos(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT DISTINCT L.CODIGO, LPAD(L.FILIAL_CONVENIADA, 5, 0)|| '-' || LPAD(L.CONVENIADA, 8, 0)|| '-'  || LPAD(L.SEQUENCIA_CONVENIADA,2,0) AS TERMINAL, FUN_NOME_CONVENIADA_FEIRA(L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA) AS NOME_CONVENIADA, ADEB.MOSTRA_CNPJ_CPF(CGC_CPF) AS CNPJ, TO_CHAR(L.DATA_LANCAMENTO, 'DD/MM/RR HH24:MI:SS') DATA_LANCAMENTO, LPAD(L.CODIGO_AUTORIZACAO, 6, '0') AS AUTORIZACAO, L.PLANO_FECHAMENTO AS PLANO, SUBSTR(HIS.DESCRICAO, 0, 10) AS DESCRICAO_HISTORICO, TO_CHAR(L.DATA_AUTORIZACAO, 'DD/MM/RR HH24:MI:SS') DATA_AUTORIZACAO, NVL(DEP.DESCRICAO,  'DEPARTAMENTO NÃO INFOMADO') || '  [' || LPAD( USU.FILIAL_USUARIO, 6, 0) || '-' || LPAD(USU.CLIENTE, 6, 0) || ' - ' || FUN_NOME_CLIENTE_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE) || ']' AS DEPARTAMENTO, SUBSTR(FUN_NOME_CARTAO_FEIRA(USU.NOME_COMPLETO), 1, 60) AS NOME_CARTAO, LPAD( USU.FILIAL_USUARIO, 6, 0) || '-' || LPAD(USU.CLIENTE, 6, 0) || ' - ' || FUN_NOME_CLIENTE_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE) AS NOME_CLIENTE, DECODE (L.SINAL, 'D',-1 * L.VALOR, L.VALOR) AS VALOR, '360328'|| SUBSTR(LPAD(USU.CODIGO,8,0),1,2)|| SUBSTR(LPAD(USU.CODIGO,8,0),3,4)|| SUBSTR(LPAD(USU.CODIGO,8,0),7,2)|| USU.SEQUENCIA||USU.DIGITO || ' - ' || USU.CODIGO_SEQUENCIAL AS CARTAO FROM FEI_LANCAMENTOS L, FEI_USUARIOS USU, FEI_HISTORICO_LANCAMENTOS HIS, FEI_CONVENIADAS CONV, FEI_DEPARTAMENTOS DEP WHERE L.FILIAL_USUARIO = USU.FILIAL_USUARIO AND L.CLIENTE = USU.CLIENTE AND L.CODIGO_USUARIO = USU.CODIGO AND L.FILIAL_CONVENIADA = CONV.FILIAL AND L.CONVENIADA = CONV.CODIGO AND L.SEQUENCIA_CONVENIADA = CONV.SEQUENCIA AND USU.CODIGO_DEPARTAMENTO = DEP.CODIGO AND L.HISTORICO = HIS.CODIGO AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.COD_RETORNO  = '000' AND L.GERADOR = 'C' AND L.STATUS = 'C' AND L.FATURAR_LANCAMENTO = 'S' AND L.SERVICO < 100";

            if (_lancamento.FilialConveniada != 0 && _lancamento.FilialConveniada != null)
            {
                sql = sql + " AND L.FILIAL_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(), true) + "' ";
            }

            if (_lancamento.CodigoConveniada != 0 && _lancamento.CodigoConveniada != null)
            {
                sql = sql + " AND L.CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(), true) + "' ";
            }
            
            if (_lancamento.SequenciaConveniada != null && _lancamento.SequenciaConveniada != "")
            {
                sql = sql + " AND L.SEQUENCIA_CONVENIADA = '" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada, true) + "'";
            }

            if (_lancamento.FilialCliente != 0 && _lancamento.FilialCliente != null)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "' ";
            }

            if (_lancamento.CodigoCliente != 0 && _lancamento.CodigoCliente != null && _lancamento.CodigoClienteFinal != 0 && _lancamento.CodigoClienteFinal != null)
            {
                sql = sql + " AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true) + "'";
            }

            if (_lancamento.CodigoUsuario != 0 && _lancamento.CodigoUsuario != null)
            {
                sql = sql + " AND L.CODIGO_USUARIO = '" + RemoveSpecialCharacters(_lancamento.CodigoUsuario.ToString(), true) + "' ";
            }

            if (_lancamento.DescricaoTipoTerminal != null && _lancamento.DescricaoTipoTerminal != "")
            {
                sql = sql + " AND UPPER(TRIM(DEP.DESCRICAO)) LIKE TRIM(UPPER('%" + RemoveSpecialCharactersAcento(_lancamento.DescricaoTipoTerminal, true) + "%')) ";
            }

            sql = sql + " ORDER BY 5,11 ASC ";

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.DataLancamento = dr["DATA_LANCAMENTO"].ToString();
                        lanc.DescricaoHistorico = dr["DESCRICAO_HISTORICO"].ToString();
                        lanc.NomeCartao = dr["NOME_CARTAO"].ToString();
                        lanc.NumeroLote = dr["DEPARTAMENTO"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VALOR"].ToString());
                        lanc.CodigoAutorizacao = int.Parse(dr["AUTORIZACAO"].ToString());
                        lanc.NumeroDocumento = dr["CARTAO"].ToString();
                        lanc.NomeConveniada = dr["NOME_CONVENIADA"].ToString();

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR OS LANÇAMENTOS DE VENDA POR DEPARTAMENTOS SINTÉTICO
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaExtratoVendaDepartamentosSintetico(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT DISTINCT LPAD(L.FILIAL_USUARIO,6,0) || '-' || LPAD(L.CLIENTE,6,0) AS TERMINAL_CLIENTE, FUN_NOME_CLIENTE_FEIRA(L.FILIAL_USUARIO, L.CLIENTE) AS NOME_CLIENTE, RETORNA_CNPJ_CPF(L.FILIAL_USUARIO, L.CLIENTE) AS CNPJ, NVL(SUM(DECODE(L.SINAL,'D',-1*L.VALOR,L.VALOR)),0) AS VALOR, NVL(DEP.DESCRICAO, 'DEPARTAMENTO NÃO INFORMADO') AS DEPARTAMENTOS FROM FEI_LANCAMENTOS L, FEI_USUARIOS USU, FEI_DEPARTAMENTOS DEP WHERE L.FILIAL_USUARIO = USU.FILIAL_USUARIO AND L.CLIENTE = USU.CLIENTE AND L.CODIGO_USUARIO = USU.CODIGO AND USU.CODIGO_DEPARTAMENTO = DEP.CODIGO AND TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.COD_RETORNO  = '000' AND L.GERADOR = 'C' AND L.STATUS = 'C' AND L.FATURAR_LANCAMENTO = 'S' AND L.SERVICO < 100";

            if (_lancamento.FilialCliente != 0 && _lancamento.FilialCliente != null)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "' ";
            }

            if (_lancamento.CodigoCliente != 0 && _lancamento.CodigoCliente != null)
            {
                sql = sql + " AND L.CLIENTE = '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "' ";
            }

            if (_lancamento.DescricaoTipoTerminal != null && _lancamento.DescricaoTipoTerminal != "")
            {
                sql = sql + " AND UPPER(TRIM(DEP.DESCRICAO)) LIKE TRIM(UPPER('%" + RemoveSpecialCharactersAcento(_lancamento.DescricaoTipoTerminal, true) + "%')) ";
            }

            sql = sql + " GROUP BY L.FILIAL_USUARIO, L.CLIENTE, DEP.DESCRICAO ORDER BY 5,1 ASC ";

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        lanc.NomeCliente = dr["NOME_CLIENTE"].ToString();
                        lanc.CnpjCliente = dr["CNPJ"].ToString();
                        lanc.NumeroLote = dr["DEPARTAMENTOS"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VALOR"].ToString());

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR OS LANÇAMENTOS DE VENDA POR CENTRO DE CUSTO
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaExtratoVendaCentroCusto(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string sql = "SELECT COUNT(1) QNT, SUM(DECODE(L.SINAL, 'C', L.VALOR*-1, L.VALOR)) AS VALOR, NVL(D.DESCRICAO, 'S/ DEPARTAMENTO') AS NOME_DEPARTAMENTO, NVL(C.DESCRICAO, 'S/ CENTRO CUSTO') AS NOME_CENTRO_CUSTO, LPAD(L.FILIAL_USUARIO,6,0) || '-' || LPAD(L.CLIENTE,6,0) AS TERMINAL, CLI.NOME_FANTASIA, LPAD(L.FILIAL_USUARIO,6,0) || '-' || LPAD(L.CLIENTE,6,0) || ' - ' || CLI.NOME_FANTASIA AS NOME_CLIENTE, LPAD(L.FILIAL_CONVENIADA, 5, 0)|| '-' || LPAD(L.CONVENIADA, 8, 0)|| '-' || LPAD(L.SEQUENCIA_CONVENIADA,2,0) AS TERMINAL_CONV, CONV.ABREVIATURA AS NOME_CONVENIADA FROM FEI_LANCAMENTOS L INNER JOIN FEI_USUARIOS U ON U.CODIGO = L.CODIGO_USUARIO INNER JOIN FEI_CLIENTES CLI ON L.FILIAL_USUARIO = CLI.FILIAL AND L.CLIENTE = CLI.CODIGO INNER JOIN FEI_CONVENIADAS CONV ON L.FILIAL_CONVENIADA = CONV.FILIAL AND L.CONVENIADA = CONV.CODIGO AND L.SEQUENCIA_CONVENIADA = CONV.SEQUENCIA LEFT JOIN FEI_DEPARTAMENTOS D ON D.CODIGO = U.CODIGO_DEPARTAMENTO LEFT JOIN FEI_CENTRO_CUSTO C ON D.CODIGO_CENTRO_CUSTO = C.CODIGO WHERE TRUNC(L.DATA_LANCAMENTO) >= '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "' AND TRUNC(L.DATA_LANCAMENTO) <= '" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "' AND L.COD_RETORNO = '000' AND L.GERADOR = 'U' ";

            if (_lancamento.FilialCliente != 0 && _lancamento.FilialCliente != null)
            {
                sql = sql + " AND L.FILIAL_USUARIO = '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "' ";
            }

            if (_lancamento.CodigoCliente != 0 && _lancamento.CodigoCliente != null && _lancamento.CodigoClienteFinal != 0 && _lancamento.CodigoClienteFinal != null)
            {
                sql = sql + " AND L.CLIENTE BETWEEN '" + RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true) + "' AND '" + RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true) + "'";
            }

            sql = sql + " GROUP BY D.DESCRICAO, C.DESCRICAO, L.FILIAL_USUARIO, L.CLIENTE, CLI.NOME_FANTASIA, L.FILIAL_CONVENIADA, L.CONVENIADA, L.SEQUENCIA_CONVENIADA, CONV.ABREVIATURA ORDER BY D.DESCRICAO ASC ";

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.QuantidadeCliente = int.Parse(dr["QNT"].ToString());
                        lanc.ValorLancamento = double.Parse(dr["VALOR"].ToString());
                        lanc.NumeroLote = dr["NOME_DEPARTAMENTO"].ToString();
                        lanc.DescricaoHistorico = dr["NOME_CENTRO_CUSTO"].ToString();
                        lanc.NomeCartao = dr["NOME_CLIENTE"].ToString();
                        lanc.NomeConveniada = dr["NOME_CONVENIADA"].ToString();

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR OS LANÇAMENTOS DE VENDA POR POS
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaExtratoVendaPOS(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string codigo_conveniada = RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(), true);

            if (codigo_conveniada == "0")
            {
                codigo_conveniada = "";
            }

            string sql = "SELECT L.* FROM THE (SELECT CAST (FUN_EXTRATO_VENDAS_POS('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(), true) + "', '" + codigo_conveniada + "','" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada, true) + "', '" + RemoveSpecialCharactersAcento(_lancamento.DescricaoTipoTerminal, true) + "','" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "','" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "') AS ADEB.TB_EXTRATO_VENDAS_POS) FROM DUAL) L ORDER BY L.DATA_LANCAMENTO DESC";

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.NumeroLote = dr["NUMERO_POS"].ToString();
                        lanc.NomeCartao = dr["NOME_CARTAO"].ToString();
                        lanc.NumeroDocumento = dr["NUMERO_CARTAO"].ToString();
                        lanc.DescricaoHistorico = dr["HISTORICO"].ToString();
                        lanc.CodigoAutorizacao = int.Parse(dr["CODIGO_AUTORIZACAO"].ToString());
                        lanc.DataLancamento = dr["DATA_LANCAMENTO"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VALOR"].ToString());

                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// <summary>
        /// MÉTODO PARA MOSTRAR OS LANÇAMENTOS DE VENDA CONVENIADA POR DEPARTAMENTO
        /// </summary>
        /// <param name="_lancamento"></param>
        /// <returns></returns>
        public List<Lancamento> BuscaExtratoVendaConveniadaDepartamentos(Lancamento _lancamento)
        {
            List<Lancamento> _lista = new List<Lancamento>();

            string codigo_conveniada = RemoveSpecialCharacters(_lancamento.CodigoConveniada.ToString(), true);
            string codigo_cliente = RemoveSpecialCharacters(_lancamento.CodigoCliente.ToString(), true);
            string codigo_cliente_final = RemoveSpecialCharacters(_lancamento.CodigoClienteFinal.ToString(), true);

            if (codigo_conveniada == "0")
            {
                codigo_conveniada = "";
            }

            if (codigo_cliente == "0")
            {
                codigo_cliente = "";
            }

            if (codigo_cliente_final == "0")
            {
                codigo_cliente_final = "";
            }

            string sql = "SELECT L.* FROM THE (SELECT CAST(FUN_EXTRATO_VENDA_DEPARTAMENTO('" + RemoveSpecialCharacters(_lancamento.FilialConveniada.ToString(), true) + "', '" + codigo_conveniada + "','" + RemoveSpecialCharacters(_lancamento.SequenciaConveniada, true) + "', '" + RemoveSpecialCharacters(_lancamento.FilialCliente.ToString(), true) + "', '" + codigo_cliente + "', '" + codigo_cliente_final + "', '" + RemoveSpecialCharacters(_lancamento.DataInicialPlano, true) + "','" + RemoveSpecialCharacters(_lancamento.DataFinalPlano, true) + "', '" + RemoveSpecialCharactersAcento(_lancamento.DescricaoTipoTerminal, true) + "') AS ADEB.TB_EXTRATO_VENDAS_DEPARTAMENTO) FROM DUAL) L ORDER BY L.NOME_DEPARTAMENTO, L.NOME_CONVENIADA, L.NOME_CLIENTE ASC";

            try
            {
                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Lancamento lanc = new Lancamento();

                        lanc.NomeConveniada = dr["NOME_CONVENIADA"].ToString();
                        lanc.NumeroLote = dr["NOME_DEPARTAMENTO"].ToString();
                        lanc.NomeCliente = dr["NOME_CLIENTE"].ToString();
                        lanc.CnpjCliente = dr["CNPJ_CLIENTE"].ToString();
                        lanc.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        lanc.ValorLancamento = double.Parse(dr["VALOR"].ToString());
                        
                        _lista.Add(lanc);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }
    }
}