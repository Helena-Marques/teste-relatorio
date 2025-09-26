using System;
using System.Collections.Generic;
using FrameWorkBrasilCard;
using Oracle.DataAccess.Client;

namespace FeirasBrasilcardDLL
{
    public class Conveniada : Filial
    {
        private int _filialConveniada;

        public int FilialConveniada
        {
            get { return _filialConveniada; }
            set { _filialConveniada = value; }
        }

        private int _codigoConveniada;

        public int CodigoConveniada
        {
            get { return _codigoConveniada; }
            set { _codigoConveniada = value; }
        }

        private int _codigoConveniadaFinal;

        public int CodigoConveniadaFinal
        {
            get { return _codigoConveniadaFinal; }
            set { _codigoConveniadaFinal = value; }
        }

        private string _sequenciaConveniada;

        public string SequenciaConveniada
        {
            get { return _sequenciaConveniada; }
            set { _sequenciaConveniada = value; }
        }

        private string _terminalConveniada;

        public string TerminalConveniada
        {
            get { return _terminalConveniada; }
            set { _terminalConveniada = value; }
        }

        private string _razaoSocial;

        public string RazaoSocial
        {
            get { return _razaoSocial; }
            set { _razaoSocial = value; }
        }

        private string _nomeConveniada;

        public string NomeConveniada
        {
            get { return _nomeConveniada; }
            set { _nomeConveniada = value; }
        }

        private string _cnpjConveniada;

        public string CnpjConveniada
        {
            get { return _cnpjConveniada; }
            set { _cnpjConveniada = value; }
        }

        private string _inscricaoEstadual;

        public string InscricaoEstadual
        {
            get { return _inscricaoEstadual; }
            set { _inscricaoEstadual = value; }
        }

        private double _percComissao;

        public double PercComissao
        {
            get { return _percComissao; }
            set { _percComissao = value; }
        }

        private double _aluguelMaquina;

        public double AluguelMaquina
        {
            get { return _aluguelMaquina; }
            set { _aluguelMaquina = value; }
        }

        private string _dataInicioContrato;

        public string DataInicioContrato
        {
            get { return _dataInicioContrato; }
            set { _dataInicioContrato = value; }
        }

        private string _dataVigenciaContrato;

        public string DataVigenciaContrato
        {
            get { return _dataVigenciaContrato; }
            set { _dataVigenciaContrato = value; }
        }

        private string _emailConveniada;

        public string EmailConveniada
        {
            get { return _emailConveniada; }
            set { _emailConveniada = value; }
        }

        private string _telefone;

        public string Telefone
        {
            get { return _telefone; }
            set { _telefone = value; }
        }

        private string _statusConveniada;

        public string StatusConveniada
        {
            get { return _statusConveniada; }
            set { _statusConveniada = value; }
        }

        private string _desricaoStatusCnv;

        public string DescricaoStatusCnv
        {
            get { return _desricaoStatusCnv; }
            set { _desricaoStatusCnv = value; }
        }

        private string _tipoTerminal;

        public string TipoTerminal
        {
            get { return _tipoTerminal; }
            set { _tipoTerminal = value; }
        }

        private string _descricaoTipoTerminal;

        public string DescricaoTipoTerminal
        {
            get { return _descricaoTipoTerminal; }
            set { _descricaoTipoTerminal = value; }
        }

        private string _observacao;

        public string Observacao
        {
            get { return _observacao; }
            set { _observacao = value; }
        }

        private string _permiteEstorno;

        public string PermiteEstorno
        {
            get { return _permiteEstorno; }
            set { _permiteEstorno = value; }
        }

        private int _maximoParcelas;

        public int MaximoParcela
        {
            get { return _maximoParcelas; }
            set { _maximoParcelas = value; }
        }

        private int _grupoConveniada;

        public int GrupoConveniada
        {
            get { return _grupoConveniada; }
            set { _grupoConveniada = value; }
        }

        private string _descricaoGrupoConveniada;

        public string DescricaoGrupoConveniada
        {
            get { return _descricaoGrupoConveniada; }
            set { _descricaoGrupoConveniada = value; }
        }

        private int _codigoBanco;

        public int CodigoBanco
        {
            get { return _codigoBanco; }
            set { _codigoBanco = value; }
        }

        private string _descricaobanco;

        public string DescricaoBanco
        {
            get { return _descricaobanco; }
            set { _descricaobanco = value; }
        }
        
        private string _agenciaBancaria;

        public string AgenciaBancaria
        {
            get { return _agenciaBancaria; }
            set { _agenciaBancaria = value; }
        }

        private string _digitoAgencia;

        public string DigitoAgencia
        {
            get { return _digitoAgencia; }
            set { _digitoAgencia = value; }
        }

        private string _contaCorrente;

        public string ContaCorrente
        {
            get { return _contaCorrente; }
            set { _contaCorrente = value; }
        }

        private string _digitoContaCorrente;

        public string DigitoContaCorrente
        {
            get { return _digitoContaCorrente; }
            set { _digitoContaCorrente = value; }
        }

        private string _tipoConta;

        public string TipoConta
        {
            get { return _tipoConta; }
            set { _tipoConta = value; }
        }

        private string _nomeCorrentista;

        public string NomeCorrentista
        {
            get { return _nomeCorrentista; }
            set { _nomeCorrentista = value; }
        }

        private string _cnpjCorrentista;

        public string CnpjCorrentista
        {
            get { return _cnpjCorrentista; }
            set { _cnpjCorrentista = value; }
        }

        private string _dataAlteracaoCadastro;

        public string DataAlteracaoCadastro
        {
            get { return _dataAlteracaoCadastro; }
            set { _dataAlteracaoCadastro = value; }
        }

        private string _usuarioAlteracaoConveniada;

        public string UsuarioAlteracaoConveniada
        {
            get { return _usuarioAlteracaoConveniada; }
            set { _usuarioAlteracaoConveniada = value; }
        }

        private string _validaCnpj;

        public string ValidaCnpj
        {
            get { return _validaCnpj; }
            set { _validaCnpj = value; }
        }

        private string _validaCnpjCorrentista;

        public string ValidaCnpjCorrentista
        {
            get { return _validaCnpjCorrentista; }
            set { _validaCnpjCorrentista = value; }
        }

        private string _nomeUsuario;

        public string NomeUsuario
        {
            get { return _nomeUsuario; }
            set { _nomeUsuario = value; }
        }

        private string _validaEmail;

        public string ValidaEmail
        {
            get { return _validaEmail; }
            set { _validaEmail = value; }
        }

        private string _validaNomeGrupoConveniada;

        public string ValidaNomeGrupoConveniada
        {
            get { return _validaNomeGrupoConveniada; }
            set { _validaNomeGrupoConveniada = value; }
        }

        private string _colunaOrdenada;

        public string ColunaOrdenada
        {
            get { return _colunaOrdenada; }
            set { _colunaOrdenada = value; }
        }

        private string _colunaNome;

        public string ColunaNome
        {
            get { return _colunaNome; }
            set { _colunaNome = value; }
        }

        private string _nomeProduto;

        public string NomeProduto
        {
            get { return _nomeProduto; }
            set { _nomeProduto = value; }
        }

        private string _nomeEvento;

        public string NomeEvento
        {
            get { return _nomeEvento; }
            set { _nomeEvento = value; }
        }

        private string _periodoInicial;

        public string PeriodoInicial
        {
            get { return _periodoInicial; }
            set { _periodoInicial = value; }
        }

        private string _periodoFinal;

        public string PeriodoFinal
        {
            get { return _periodoFinal; }
            set { _periodoFinal = value; }
        }

        private string _dataRelatorio;

        public string DataRelatorio
        {
            get { return _dataRelatorio; }
            set { _dataRelatorio = value; }
        }

        private string _dataPagamentoBoleto;

        public string DataPagamentoBoleto
        {
            get { return _dataPagamentoBoleto; }
            set { _dataPagamentoBoleto = value; }
        }

        private int _quantidadePos;

        public int QuantidadePos
        {
            get { return _quantidadePos; }
            set { _quantidadePos = value; }
        }

        private string _ano;

        public string Ano
        {
            get { return _ano; }
            set { _ano = value; }
        }

        private string _aluguelMaquinaContrato;

        public string AluguelMaquinaContrato
        {
            get { return _aluguelMaquinaContrato; }
            set { _aluguelMaquinaContrato = value; }
        }

        private string _senhaConveniada;

        public string SenhaConveniada
        {
            get { return _senhaConveniada; }
            set { _senhaConveniada = value; }
        }

        private int _quantidadeConveniada;

        public int QuantidadeConveniada
        {
            get { return _quantidadeConveniada; }
            set { _quantidadeConveniada = value; }
        }

        private int _quantidadeTotalPos;

        public int QuantidadeTotalPos
        {
            get { return _quantidadeTotalPos; }
            set { _quantidadeTotalPos = value; }
        }

        /// Metodo Para Buscar as Conveniadas na tela de Consulta Conveniadas
        /// </summary>
        /// <param name="_conveniada"></param>
        /// <returns></returns>
        public List<Conveniada> BuscaConveniadas(Conveniada _conveniada)
        {
            List<Conveniada> _lista = new List<Conveniada>();

            Autenticacao aut = new Autenticacao();

            string sql = "SELECT FILIAL, CODIGO, SEQUENCIA, LPAD(FILIAL,5,0) || '-' || LPAD(CODIGO,8,0) || '-' || LPAD(SEQUENCIA,2,0) TERMINAL, RAZAO_SOCIAL, ABREVIATURA, DECODE(LENGTH(CGC_CPF),11,SUBSTR(CGC_CPF,1,3)||'.'||SUBSTR(CGC_CPF,4,3)||'.'||SUBSTR(CGC_CPF,7,3)||'-'||SUBSTR(CGC_CPF,10,2),14,SUBSTR(CGC_CPF,1,2)||'.'||SUBSTR(CGC_CPF,3,3)||'.'||SUBSTR(CGC_CPF,6,3)||'/'||SUBSTR(CGC_CPF,9,4)||'-'||SUBSTR(CGC_CPF,13,2)) CNPJ, DECODE(STATUS,'A','ATIVO','B','BLOQUEADO','C','CANCELADO','I','INATIVO','E','EM ANÁLISE', STATUS) DESCRICAO_STATUS, STATUS STATUS_CNV, OBSERVACAO, ALUGUEL_MAQUINA, EMAIL, NVL(QUANTIDADE_POS,0) QUANTIDADE_POS FROM FEI_CONVENIADAS WHERE FILIAL = LPAD('" + RemoveSpecialCharacters(_conveniada.FilialConveniada.ToString(), true) + "',5,0) ";

            #region ifs

            if (_conveniada.CodigoConveniada != 0)
            {
                sql = sql + " AND CODIGO = LPAD('" + RemoveSpecialCharacters(_conveniada.CodigoConveniada.ToString(), true) + "',8,0) ";
            }

            if (_conveniada.SequenciaConveniada != "" && _conveniada.SequenciaConveniada != null)
            {
                sql = sql + " AND SEQUENCIA = LPAD('" + RemoveSpecialCharacters(_conveniada.SequenciaConveniada,true) + "',2,0) ";
            }

            if (_conveniada.RazaoSocial != "" && _conveniada.RazaoSocial != null)
            {
                sql = sql + " AND RAZAO_SOCIAL LIKE UPPER('" + RemoveSpecialCharacters(_conveniada.RazaoSocial, true) + '%' + "')";
            }

            if (_conveniada.NomeConveniada != "" && _conveniada.NomeConveniada != null)
            {
                sql = sql + " AND ABREVIATURA LIKE UPPER('" + RemoveSpecialCharacters(_conveniada.NomeConveniada, true) + '%' + "')";
            }

            if (_conveniada.CnpjConveniada != "" && _conveniada.CnpjConveniada != null)
            {
                sql = sql + " AND CGC_CPF = '" + RemoveSpecialCharacters(_conveniada.CnpjConveniada,true) + "'";
            }

            if (_conveniada.StatusConveniada != "T")
            {
                sql = sql + " AND STATUS = '" + RemoveSpecialCharacters(_conveniada._statusConveniada,true) + "'";
            }

            if (_conveniada.GrupoConveniada != 0)
            {
                sql = sql + " AND GRUPO_CONVENIADAS = '" + RemoveSpecialCharacters(_conveniada.GrupoConveniada.ToString(),true) + "' ";
            }

            sql = sql + " ORDER BY FILIAL, CODIGO, SEQUENCIA, ABREVIATURA";

            #endregion

            try
            {
                OracleDataReader dr = Conexao.RetornaDataReader(sql,ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    int cont = 0;
                    int totalPos = 0;
                    while (dr.Read())
                    {
                        Conveniada conveniada = new Conveniada();

                        conveniada.FilialConveniada = int.Parse(dr["FILIAL"].ToString());
                        conveniada.CodigoConveniada = int.Parse(dr["CODIGO"].ToString());
                        conveniada.SequenciaConveniada = dr["SEQUENCIA"].ToString();
                        conveniada.TerminalConveniada = dr["TERMINAL"].ToString();
                        conveniada.RazaoSocial = dr["RAZAO_SOCIAL"].ToString();
                        conveniada.NomeConveniada = dr["ABREVIATURA"].ToString();
                        conveniada.CnpjConveniada = dr["CNPJ"].ToString();
                        conveniada.DescricaoStatusCnv = dr["DESCRICAO_STATUS"].ToString();
                        conveniada.StatusConveniada = dr["STATUS_CNV"].ToString();
                        conveniada.Observacao = dr["OBSERVACAO"].ToString();
                        conveniada.AluguelMaquina = double.Parse(dr["ALUGUEL_MAQUINA"].ToString());
                        conveniada.EmailConveniada = dr["EMAIL"].ToString();
                        conveniada.QuantidadePos = int.Parse(dr["QUANTIDADE_POS"].ToString());
                        totalPos += conveniada.QuantidadePos;

                        cont++;

                        conveniada.QuantidadeConveniada = cont;
                        conveniada.QuantidadeTotalPos = totalPos;
                        
                        _lista.Add(conveniada);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// Metodo Para Buscar as Conveniadas para gerar os contratos de Prestação
        /// </summary>
        /// <param name="_conveniada"></param>
        /// <returns></returns>
        public List<Conveniada> BuscaConveniadasContratoPrestacao(Conveniada _conveniada)
        {
            List<Conveniada> _lista = new List<Conveniada>();

            string sql = "SELECT FILIAL, CODIGO, SEQUENCIA, LPAD(FILIAL,5,0) || '-' || LPAD(CODIGO,8,0) || '-' || LPAD(SEQUENCIA,2,0) TERMINAL, RAZAO_SOCIAL, ABREVIATURA, DECODE(LENGTH(CGC_CPF),11,SUBSTR(CGC_CPF,1,3)||'.'||SUBSTR(CGC_CPF,4,3)||'.'||SUBSTR(CGC_CPF,7,3)||'-'||SUBSTR(CGC_CPF,10,2),14,SUBSTR(CGC_CPF,1,2)||'.'||SUBSTR(CGC_CPF,3,3)||'.'||SUBSTR(CGC_CPF,6,3)||'/'||SUBSTR(CGC_CPF,9,4)||'-'||SUBSTR(CGC_CPF,13,2)) CNPJ, DECODE(STATUS,'A','ATIVO','B','BLOQUEADO','C','CANCELADO','I','INATIVO','E','EM ANÁLISE', STATUS) DESCRICAO_STATUS, STATUS STATUS_CNV, OBSERVACAO, TRIM(TO_CHAR(ALUGUEL_MAQUINA,'999999999D99')) ALUGUEL_MAQUINA, EMAIL, NVL(QUANTIDADE_POS,0) QUANTIDADE_POS, TO_CHAR(SYSDATE,'YYYY') ANO, (SELECT '" + RemoveSpecialCharacters(_conveniada.NomeProduto, true) + "' FROM DUAL) NOME_PRODUTO, (SELECT '" + RemoveSpecialCharacters(_conveniada.NomeEvento, true) + "' FROM DUAL) NOME_EVENTO, (SELECT '" + RemoveSpecialCharacters(_conveniada.PeriodoInicial, true) + "' FROM DUAL) PERIODO_INICIAL, (SELECT '" + RemoveSpecialCharacters(_conveniada.PeriodoFinal, true) + "' FROM DUAL) PERIODO_FINAL, (SELECT '" + _conveniada.DataRelatorio + "' FROM DUAL) DATA_RELATORIO, (SELECT '" + _conveniada.DataPagamentoBoleto + "' FROM DUAL) DATA_PAGAMENTO_BOLETO, (SELECT '" + RemoveSpecialCharacters(_conveniada.PercComissao.ToString(), true) + "' FROM DUAL) PERCENTUAL_BOLETO, (SELECT '" + RemoveSpecialCharacters(_conveniada.Cidade, true) + "' FROM DUAL) CIDADE, (SELECT '" + RemoveSpecialCharacters(_conveniada.Estado, true) + "' FROM DUAL) ESTADO FROM FEI_CONVENIADAS WHERE FILIAL = LPAD('" + RemoveSpecialCharacters(_conveniada.FilialConveniada.ToString(),true) + "',5,0) ";

            #region ifs

            if (_conveniada.CodigoConveniada != 0 && _conveniada.CodigoConveniadaFinal != 0)
            {
                sql = sql + " AND CODIGO BETWEEN LPAD('" + RemoveSpecialCharacters(_conveniada.CodigoConveniada.ToString(),true) + "',8,0) AND LPAD('" + RemoveSpecialCharacters(_conveniada.CodigoConveniadaFinal.ToString(),true) + "',8,0)";
            }

            if (_conveniada.FilialConveniada != 0 && _conveniada.CodigoConveniada != 0 && _conveniada.SequenciaConveniada != null && _conveniada.SequenciaConveniada != "")
            {
                sql = sql + " AND FILIAL = LPAD('" + RemoveSpecialCharacters(_conveniada.FilialConveniada.ToString(),true) + "',5,0) AND CODIGO = '" + RemoveSpecialCharacters(_conveniada.CodigoConveniada.ToString(),true) + "' AND SEQUENCIA = '" + RemoveSpecialCharacters(_conveniada.SequenciaConveniada,true) + "'";
            }

            if (_conveniada.GrupoConveniada != 0)
            {
                sql = sql + " AND GRUPO_CONVENIADAS = '" + RemoveSpecialCharacters(_conveniada.GrupoConveniada.ToString(),true) + "' ";
            }

            sql = sql + " ORDER BY FILIAL, CODIGO, SEQUENCIA, ABREVIATURA";

            #endregion

            try
            {
                OracleDataReader dr = Conexao.RetornaDataReader(sql, ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Conveniada conveniada = new Conveniada();

                        conveniada.FilialConveniada = int.Parse(dr["FILIAL"].ToString());
                        conveniada.CodigoConveniada = int.Parse(dr["CODIGO"].ToString());
                        conveniada.SequenciaConveniada = dr["SEQUENCIA"].ToString();
                        conveniada.TerminalConveniada = dr["TERMINAL"].ToString();
                        conveniada.RazaoSocial = dr["RAZAO_SOCIAL"].ToString();
                        conveniada.NomeConveniada = dr["ABREVIATURA"].ToString();
                        conveniada.CnpjConveniada = dr["CNPJ"].ToString();
                        conveniada.DescricaoStatusCnv = dr["DESCRICAO_STATUS"].ToString();
                        conveniada.StatusConveniada = dr["STATUS_CNV"].ToString();
                        conveniada.Observacao = dr["OBSERVACAO"].ToString();
                        conveniada.AluguelMaquinaContrato = dr["ALUGUEL_MAQUINA"].ToString();
                        conveniada.EmailConveniada = dr["EMAIL"].ToString();
                        conveniada.QuantidadePos = int.Parse(dr["QUANTIDADE_POS"].ToString());
                        conveniada.Ano = dr["ANO"].ToString();
                        conveniada.NomeProduto = dr["NOME_PRODUTO"].ToString();
                        conveniada.NomeEvento = dr["NOME_EVENTO"].ToString();
                        conveniada.PeriodoInicial = dr["PERIODO_INICIAL"].ToString();
                        conveniada.PeriodoFinal = dr["PERIODO_FINAL"].ToString();
                        conveniada.DataRelatorio = dr["DATA_RELATORIO"].ToString();
                        conveniada.DataPagamentoBoleto = dr["DATA_PAGAMENTO_BOLETO"].ToString();
                        conveniada.PercComissao = double.Parse(dr["PERCENTUAL_BOLETO"].ToString());
                        conveniada.Cidade = dr["CIDADE"].ToString();
                        conveniada.Estado = dr["ESTADO"].ToString();

                        _lista.Add(conveniada);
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
