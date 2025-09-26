using System;
using System.Collections.Generic;
using FrameWorkBrasilCard;
using Oracle.DataAccess.Client;

namespace FeirasBrasilcardDLL
{
    public class Usuario : Conveniada
    {
        private string _cartao;

        public string Cartao
        {
            get { return _cartao; }
            set { _cartao = value; }
        }

        private int _codigoUsuario;

        public int CodigoUsuario
        {
            get { return _codigoUsuario; }
            set { _codigoUsuario = value; }
        }

        private int _codigoUsuarioFinal;

        public int CodigoUsuarioFinal
        {
            get { return _codigoUsuarioFinal; }
            set { _codigoUsuarioFinal = value; }
        }

        private string _sequenciaUsuario;

        public string SequenciaUsuario
        {
            get { return _sequenciaUsuario; }
            set { _sequenciaUsuario = value; }
        }

        private string _digitoUsuario;

        public string DigitoUsuario
        {
            get { return _digitoUsuario; }
            set { _digitoUsuario = value; }
        }

        private int _numeroVia;

        public int NumeroVia
        {
            get { return _numeroVia; }
            set { _numeroVia = value; }
        }

        private string _viaAtiva;

        public string ViaAtiva
        {
            get { return _viaAtiva; }
            set { _viaAtiva = value; }
        }

        private string _nomeCompleto;

        public string NomeCompleto
        {
            get { return _nomeCompleto; }
            set { _nomeCompleto = value; }
        }

        private string _nomeCartao;

        public string NomeCartao
        {
            get { return _nomeCartao; }
            set { _nomeCartao = value; }
        }

        private string _matricula;

        public string Matricula
        {
            get { return _matricula; }
            set { _matricula = value; }
        }

        private string _cpf;

        public string Cpf
        {
            get { return _cpf; }
            set { _cpf = value; }
        }

        private string _descricaoStatusUsuario;

        public string DescricaoStatusUsuario
        {
            get { return _descricaoStatusUsuario; }
            set { _descricaoStatusUsuario = value; }
        }

        private string _statusUsuario;

        public string StatusUsuario
        {
            get { return _statusUsuario; }
            set { _statusUsuario = value; }
        }

        private string _dataCancelamentoCartao;

        public string DataCancelamentoCartao
        {
            get { return _dataCancelamentoCartao; }
            set { _dataCancelamentoCartao = value; }
        }

        private double _valorGastos;

        public double ValorGastos
        {
            get { return _valorGastos; }
            set { _valorGastos = value; }
        }

        private double _limiteCredito;

        public double LimiteCredito
        {
            get { return _limiteCredito; }
            set { _limiteCredito = value; }
        }

        private string _rg;

        public string Rg
        {
            get { return _rg; }
            set { _rg = value; }
        }

        private string _orgaoExp;

        public string OrgaoExp
        {
            get { return _orgaoExp; }
            set { _orgaoExp = value; }
        }

        private string _foneContato;

        public string FoneContato
        {
            get { return _foneContato; }
            set { _foneContato = value; }
        }

        private string _emailUsuario;

        public string EmailUsuario
        {
            get { return _emailUsuario; }
            set { _emailUsuario = value; }
        }

        private double _saldoAtual;

        public double SaldoAtual
        {
            get { return _saldoAtual; }
            set { _saldoAtual = value; }
        }

        private string _saldoParcelado;

        public string SaldoParcelado
        {
            get { return _saldoParcelado; }
            set { _saldoParcelado = value; }
        }

        private string _limiteCreditoFormatado;

        public string LimiteCreditoFormatado
        {
            get { return _limiteCreditoFormatado; }
            set { _limiteCreditoFormatado = value; }
        }

        private string _centroCusto;

        public string CentroCusto
        {
            get { return _centroCusto; }
            set { _centroCusto = value; }
        }

        private string _descricaoCentroCusto;

        public string DescricaoCentroCusto
        {
            get { return _descricaoCentroCusto; }
            set { _descricaoCentroCusto = value; }
        }

        private string _dataNascimento;

        public string DataNascimento
        {
            get { return _dataNascimento; }
            set { _dataNascimento = value; }
        }

        private string _estadoCivil;

        public string EstadoCivil
        {
            get { return _estadoCivil; }
            set { _estadoCivil = value; }
        }

        private int _qtdUsuarios;

        public int QtdUsuarios
        {
            get { return _qtdUsuarios; }
            set { _qtdUsuarios = value; }
        }

        private string _nomeResponsavel1;

        public string NomeResponsavel1
        {
            get { return _nomeResponsavel1; }
            set { _nomeResponsavel1 = value; }
        }

        private string _nomeResponsavel2;

        public string NomeResponsavel2
        {
            get { return _nomeResponsavel2; }
            set { _nomeResponsavel2 = value; }
        }

        private string _nomeResponsavel3;

        public string NomeResponsavel3
        {
            get { return _nomeResponsavel3; }
            set { _nomeResponsavel3 = value; }
        }

        private string _nomeResponsavel4;

        public string NomeResponsavel4
        {
            get { return _nomeResponsavel4; }
            set { _nomeResponsavel4 = value; }
        }

        private string _matriculaResponsavel1;

        public string MatriculaResponsavel1
        {
            get { return _matriculaResponsavel1; }
            set { _matriculaResponsavel1 = value; }
        }

        private string _matriculaResponsavel2;

        public string MatriculaResponsavel2
        {
            get { return _matriculaResponsavel2; }
            set { _matriculaResponsavel2 = value; }
        }

        private string _matriculaResponsavel3;

        public string MatriculaResponsavel3
        {
            get { return _matriculaResponsavel3; }
            set { _matriculaResponsavel3 = value; }
        }

        private string _matriculaResponsavel4;

        public string MatriculaResponsavel4
        {
            get { return _matriculaResponsavel4; }
            set { _matriculaResponsavel4 = value; }
        }

        private string _cpfResponsavel1;

        public string CpfResponsavel1
        {
            get { return _cpfResponsavel1; }
            set { _cpfResponsavel1 = value; }
        }

        private string _cpfResponsavel2;

        public string CpfResponsavel2
        {
            get { return _cpfResponsavel2; }
            set { _cpfResponsavel2 = value; }
        }

        private string _cpfResponsavel3;

        public string CpfResponsavel3
        {
            get { return _cpfResponsavel3; }
            set { _cpfResponsavel3 = value; }
        }

        private string _cpfResponsavel4;

        public string CpfResponsavel4
        {
            get { return _cpfResponsavel4; }
            set { _cpfResponsavel4 = value; }
        }

        private string _observacaoResponsavel1;

        public string ObservacaoResponsavel1
        {
            get { return _observacaoResponsavel1; }
            set { _observacaoResponsavel1 = value; }
        }

        private string _observacaoResponsavel2;

        public string ObservacaoResponsavel2
        {
            get { return _observacaoResponsavel2; }
            set { _observacaoResponsavel2 = value; }
        }

        private string _observacaoResponsavel3;

        public string ObservacaoResponsavel3
        {
            get { return _observacaoResponsavel3; }
            set { _observacaoResponsavel3 = value; }
        }

        private string _observacaoResponsavel4;

        public string ObservacaoResponsavel4
        {
            get { return _observacaoResponsavel4; }
            set { _observacaoResponsavel4 = value; }
        }

        private string _codigoLogistica;

        public string CodigoLogistica
        {
            get { return _codigoLogistica; }
            set { _codigoLogistica = value; }
        }

        private Int64 _codigoLotacao1;

        public Int64 CodigoLotacao1
        {
            get { return _codigoLotacao1; }
            set { _codigoLotacao1 = value; }
        }

        private Int64 _codigoLotacao2;

        public Int64 CodigoLotacao2
        {
            get { return _codigoLotacao2; }
            set { _codigoLotacao2 = value; }
        }

        private Int64 _codigoLotacao3;

        public Int64 CodigoLotacao3
        {
            get { return _codigoLotacao3; }
            set { _codigoLotacao3= value; }
        }

        private string _nomeLotacao1;

        public string NomeLotacao1
        {
            get { return _nomeLotacao1; }
            set { _nomeLotacao1 = value; }
        }

        private string _nomeLotacao2;

        public string NomeLotacao2
        {
            get { return _nomeLotacao2; }
            set { _nomeLotacao2 = value; }
        }

        private string _nomeLotacao3;

        public string NomeLotacao3
        {
            get { return _nomeLotacao3; }
            set { _nomeLotacao3 = value; }
        }

        private string _validaCpf;

        public string ValidaCpf
        {
            get { return _validaCpf; }
            set { _validaCpf = value; }
        }

        private string _tipoUnidade;

        public string TipoUnidade
        {
            get { return _tipoUnidade; }
            set { _tipoUnidade = value; }
        }

        private string _dataGeracaoCartao;

        public string DataGeracaoCartao
        {
            get { return _dataGeracaoCartao; }
            set { _dataGeracaoCartao = value; }
        }

        private string _dataAtivacaoCartao;

        public string DataAtivacaoCartao
        {
            get { return _dataAtivacaoCartao; }
            set { _dataAtivacaoCartao = value; }
        }

        private string _usuarioCadastroCartao;

        public string UsuarioCadastroCartao
        {
            get { return _usuarioCadastroCartao; }
            set { _usuarioCadastroCartao = value; }
        }

        private string _usuarioAlteracaoCartao;

        public string UsuarioAlteracaoCartao
        {
            get { return _usuarioAlteracaoCartao; }
            set { _usuarioAlteracaoCartao = value; }
        }

        private string _dataUltimaAtualizacaoCartao;

        public string DataUltimaAtualizacaoCartao
        {
            get { return _dataUltimaAtualizacaoCartao; }
            set { _dataUltimaAtualizacaoCartao = value; }
        }

        private string _senhaCartao;

        public string SenhaCartao
        {
            get { return _senhaCartao; }
            set { _senhaCartao = value; }
        }

        private string _controleLogistica;

        public string ControleLogistica
        {
            get { return _controleLogistica; }
            set { _controleLogistica = value; }
        }

        private string _validaCartao;

        public string ValidaCartao
        {
            get { return _validaCartao; }
            set { _validaCartao = value; }
        }

        public string _dataInicialPlano;

        public string DataInicialPlano
        {
            get { return _dataInicialPlano; }
            set { _dataInicialPlano = value; }
        }

        private string _dataFinalPlano;

        public string DataFinalPlano
        {
            get { return _dataFinalPlano; }
            set { _dataFinalPlano = value; }
        }

        private double _percentualUso;

        public double PercentualUso
        {
            get { return _percentualUso; }
            set { _percentualUso = value; }
        }

        private double _valorTransacoes;

        public double ValorTransacoes
        {
            get { return _valorTransacoes; }
            set { _valorTransacoes = value; }
        }

        private double _valorTotalLimite;

        public double ValorTotalLimite
        {
            get { return _valorTotalLimite; }
            set { _valorTotalLimite = value; }
        }

        private double _valorTotalSaldo;

        public double ValorTotalSaldo
        {
            get { return _valorTotalSaldo; }
            set { _valorTotalSaldo = value; }
        }

        private double _valorTotalPercentualUso;

        public double ValorTotalPercentualUso
        {
            get { return _valorTotalPercentualUso; }
            set { _valorTotalPercentualUso = value; }
        }

        private int _filialCliente;

        public int FilialCliente
        {
            get { return _filialCliente; }
            set { _filialCliente = value; }
        }

        private int _codigoCliente;

        public int CodigoCliente
        {
            get { return _codigoCliente; }
            set { _codigoCliente = value; }
        }

        private int _filialClienteFinal;

        public int FilialClienteFinal
        {
            get { return _filialClienteFinal; }
            set { _filialClienteFinal = value; }
        }

        private int _codigoClienteFinal;

        public int CodigoClienteFinal
        {
            get { return _codigoClienteFinal; }
            set { _codigoClienteFinal = value; }
        }

        private string _terminalCliente;

        public string TerminalCliente
        {
            get { return _terminalCliente; }
            set { _terminalCliente = value; }
        }

        private string _nomeCliente;

        public string NomeCliente
        {
            get { return _nomeCliente; }
            set { _nomeCliente = value; }
        }

        private string _cnpjCliente;

        public string CnpjCliente
        {
            get { return _cnpjCliente; }
            set { _cnpjCliente = value; }
        }

        private string _planoCliente;

        public string PlanoCliente
        {
            get { return _planoCliente; }
            set { _planoCliente = value; }
        }

        private string _descricaoPlanoCliente;

        public string DescricaoPlanoCliente
        {
            get { return _descricaoPlanoCliente; }
            set { _descricaoPlanoCliente = value; }
        }

        private int _grupoCliente;

        public int GrupoCliente
        {
            get { return _grupoCliente; }
            set { _grupoCliente = value; }
        }

        private string _descricaoGrupoCliente;

        public string DescricaoGrupoCliente
        {
            get { return _descricaoGrupoCliente; }
            set { _descricaoGrupoCliente = value; }
        }

        private string _emailCliente;

        public string EmailCliente
        {
            get { return _emailCliente; }
            set { _emailCliente = value; }
        }

        private string _responsavelCliente;

        public string ResponsavelCliente
        {
            get { return _responsavelCliente; }
            set { _responsavelCliente = value; }
        }

        private string _statusCliente;

        public string StatusCliente
        {
            get { return _statusCliente; }
            set { _statusCliente = value; }
        }

        private string _desricaoStatusCli;

        public string DescricaoStatusCli
        {
            get { return _desricaoStatusCli; }
            set { _desricaoStatusCli = value; }
        }

        private string _dataCadastroCli;

        public string DataCadastroCli
        {
            get { return _dataCadastroCli; }
            set { _dataCadastroCli = value; }
        }

        private string _usuarioAlteracaoCliente;

        public string UsuarioAlteracaoCliente
        {
            get { return _usuarioAlteracaoCliente; }
            set { _usuarioAlteracaoCliente = value; }
        }

        private string _validaNomeGrupoCliente;

        public string ValidaNomeGrupoCliente
        {
            get { return _validaNomeGrupoCliente; }
            set { _validaNomeGrupoCliente = value; }
        }

        private int _quantidadeCliente;

        public int QuantidadeCliente
        {
            get { return _quantidadeCliente; }
            set { _quantidadeCliente = value; }
        }
        
        /// Metodo Para Buscar os Cartões para emissao de protocolo de entrega de cartao
        /// </summary>
        /// <param name="_usuario"></param>
        /// <returns>List Usuario</Usuario></returns>
        public List<Usuario> BuscaEmissaoProtocolo(Usuario _usuario)
        {
            List<Usuario> _lista = new List<Usuario>();

            string sql = "SELECT USU.FILIAL_USUARIO, USU.CLIENTE, USU.CODIGO, USU.SEQUENCIA, LPAD(USU.FILIAL_USUARIO,6,0) || '-' || LPAD(USU.CLIENTE,6,0) CLIENTE, '3603 28'||SUBSTR(LPAD(USU.CODIGO,8,0),1,2)||' '||SUBSTR(LPAD(USU.CODIGO,8,0),3,4)||' '|| SUBSTR(LPAD(USU.CODIGO,8,0),7,2)|| USU.SEQUENCIA||USU.DIGITO CARTAO, USU.NOME_COMPLETO, SUBSTR(USU.CPF,1,3)||'.'||SUBSTR(USU.CPF,4,3)||'.'||SUBSTR(USU.CPF,7,3)||'-'||SUBSTR(USU.CPF,10,2) CPF, USU.MATRICULA, NVL(USU.LIMITE_CREDITO,0) LIMITE_CREDITO, NVL(USU.CODIGO_LOTACAO1,0) CODIGO_LOTACAO1, NVL(USU.CODIGO_LOTACAO2,0) CODIGO_LOTACAO2, SUBSTR(USU.CONTROLE_LOGISTICA,9,8) CONTROLE_LOGISTICA FROM FEI_USUARIOS USU WHERE USU.FILIAL_USUARIO = LPAD('" + RemoveSpecialCharacters(_usuario.FilialCliente.ToString(),true) + "',6,0) AND USU.CLIENTE BETWEEN LPAD('" + RemoveSpecialCharacters(_usuario.CodigoCliente.ToString(), true) + "',6,0) AND LPAD('" + RemoveSpecialCharacters(_usuario.CodigoClienteFinal.ToString(), true) + "',6,0) AND CODIGO BETWEEN LPAD('" + RemoveSpecialCharacters(_usuario.CodigoUsuario.ToString(), true) + "',8,0) AND LPAD('" + RemoveSpecialCharacters(_usuario.CodigoUsuarioFinal.ToString(),true) + "',8,0) AND USU.STATUS NOT IN ('C','S')";

            if (_usuario.ColunaNome != "null" && _usuario.ColunaOrdenada != "null" && _usuario.ColunaNome != null && _usuario.ColunaOrdenada != null)
            {
                switch (_usuario.ColunaNome)
                {
                    case "ControleLogistica":
                        _usuario.ColunaNome = "USU.CONTROLE_LOGISTICA";
                        break;
                    case "TerminalCliente":
                        _usuario.ColunaNome = "1";
                        break;
                    case "Cartao":
                        _usuario.ColunaNome = "2";
                        break;
                    case "NomeCompleto":
                        _usuario.ColunaNome = "USU.NOME_COMPLETO";
                        break;
                    case "Cpf":
                        _usuario.ColunaNome = "USU.CPF";
                        break;
                    case "Matricula":
                        _usuario.ColunaNome = "USU.MATRICULA";
                        break;
                    case "LimiteCredito":
                        _usuario.ColunaNome = "6";
                        break;
                    case "CodigoLotacao1":
                        _usuario.ColunaNome = "USU.CODIGO_LOTACAO1";
                        break;
                    case "CodigoLotacao2":
                        _usuario.ColunaNome = "USU.CODIGO_LOTACAO2";
                        break;
                }
                sql = sql + " ORDER BY " + _usuario.ColunaNome + " " + _usuario.ColunaOrdenada + " ";
            }
            else
            {
                sql = sql + " ORDER BY USU.FILIAL_USUARIO, USU.CLIENTE, USU.CODIGO, USU.CONTROLE_LOGISTICA";
            }

            try
            {
                OracleDataReader dr = Conexao.RetornaDataReader(sql,ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    int cont = 0;

                    while (dr.Read())
                    {
                        Usuario newUsuario = new Usuario();

                        newUsuario.FilialCliente = int.Parse(dr["FILIAL_USUARIO"].ToString());
                        newUsuario.CodigoCliente = int.Parse(dr["CLIENTE"].ToString());
                        newUsuario.CodigoUsuario = int.Parse(dr["CODIGO"].ToString());
                        newUsuario.SequenciaUsuario = dr["SEQUENCIA"].ToString();
                        newUsuario.TerminalCliente = dr["CLIENTE"].ToString();
                        newUsuario.Cartao = dr["CARTAO"].ToString();
                        newUsuario.NomeCompleto = dr["NOME_COMPLETO"].ToString();
                        newUsuario.Cpf = dr["CPF"].ToString();
                        newUsuario.Matricula = dr["MATRICULA"].ToString();
                        newUsuario.LimiteCredito = double.Parse(dr["LIMITE_CREDITO"].ToString());
                        newUsuario.CodigoLotacao1 = Int64.Parse(dr["CODIGO_LOTACAO1"].ToString());
                        newUsuario.CodigoLotacao2 = Int64.Parse(dr["CODIGO_LOTACAO2"].ToString());
                        newUsuario.ControleLogistica = dr["CONTROLE_LOGISTICA"].ToString();

                        cont++;

                        newUsuario.QtdUsuarios = cont;

                        _lista.Add(newUsuario);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

       /// Metodo Para gerar o relatório de relação de limites
        /// </summary>
        /// <param name="_usuario"></param>
        /// <returns>List Usuario</Usuario></returns>
        public List<Usuario> RelacaoLimites(Usuario _usuario)
        {
            List<Usuario> _lista = new List<Usuario>();

            string sql = "SELECT USU.FILIAL_USUARIO, USU.CLIENTE, USU.CODIGO, USU.SEQUENCIA, '3603 28'||SUBSTR(LPAD(USU.CODIGO,8,0),1,2)||' '||SUBSTR(LPAD(USU.CODIGO,8,0),3,4)||' '|| SUBSTR(LPAD(USU.CODIGO,8,0),7,2)|| USU.SEQUENCIA||USU.DIGITO CARTAO, USU.NOME_COMPLETO, USU.NOME_CARTAO, USU.MATRICULA, SUBSTR(USU.CPF,1,3)||'.'||SUBSTR(USU.CPF,4,3)||'.'||SUBSTR(USU.CPF,7,3)||'-'||SUBSTR(USU.CPF,10,2) CPF, DECODE(USU.STATUS,'A','ATIVO','B','BLOQUEADO','C','CANCELADO','I','INATIVO','S','SINISTRO','E','EM ANÁLISE','D','DESISTÊNCIA') DESCRICAO_STATUS, USU.STATUS STATUS_USU, TRIM(NVL(USU.LIMITE_CREDITO,0)) LIMITE_CREDITO, NVL(DECODE(USU.STATUS,'C',0,USU.SALDO_ATUAL),0) SALDO_ATUAL, FUN_NOME_CLIENTE_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE) NOME_CLIENTE, TRIM(FUN_GASTOS_USUARIO_FEIRA(FILIAL_USUARIO,CLIENTE, CODIGO,'" + RemoveSpecialCharacters(_usuario.DataInicialPlano,true) + "', '" + RemoveSpecialCharacters(_usuario.DataFinalPlano,true) + "',FUN_PLANO_FEIRA(FILIAL_USUARIO, CLIENTE))) TOTAL_GASTOS, FUN_PLANO_FEIRA(FILIAL_USUARIO, CLIENTE) PLANO FROM FEI_USUARIOS USU WHERE USU.FILIAL_USUARIO = LPAD('" + RemoveSpecialCharacters(_usuario.FilialCliente.ToString(),true) + "',6,0) AND USU.CLIENTE = LPAD('" + RemoveSpecialCharacters(_usuario.CodigoCliente.ToString(),true) + "',6,0) ";

            #region ifs

            if (_usuario.StatusUsuario != "T" && _usuario.StatusUsuario != null && _usuario.StatusUsuario != "")
            {
                sql = sql + " AND USU.STATUS = '" + RemoveSpecialCharacters(_usuario.StatusUsuario,true) + "'";
            }

            sql = sql + " ORDER BY USU.FILIAL_USUARIO, USU.CLIENTE, USU.CODIGO, USU.NOME_COMPLETO";

            #endregion

            try
            {
                OracleDataReader dr = Conexao.RetornaDataReader(sql,ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaLimiteCredito = 0;
                    double somaGastos = 0;
                    double somaSaldo = 0;
                    double somaPercUso = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Usuario newUsuario = new Usuario();

                        newUsuario.FilialCliente = int.Parse(dr["FILIAL_USUARIO"].ToString());
                        newUsuario.CodigoCliente = int.Parse(dr["CLIENTE"].ToString());
                        newUsuario.CodigoUsuario = int.Parse(dr["CODIGO"].ToString());
                        newUsuario.SequenciaUsuario = dr["SEQUENCIA"].ToString();
                        newUsuario.Cartao = dr["CARTAO"].ToString();
                        newUsuario.NomeCompleto = dr["NOME_COMPLETO"].ToString();
                        newUsuario.Matricula = dr["MATRICULA"].ToString();
                        newUsuario.Cpf = dr["CPF"].ToString();
                        newUsuario.DescricaoStatusUsuario = dr["DESCRICAO_STATUS"].ToString();
                        newUsuario.StatusUsuario = dr["STATUS_USU"].ToString();
                        newUsuario.PlanoCliente = dr["PLANO"].ToString();
                        newUsuario.LimiteCredito = double.Parse(dr["LIMITE_CREDITO"].ToString());
                        somaLimiteCredito += newUsuario.LimiteCredito;
                        newUsuario.ValorTotalLimite = somaLimiteCredito; // soma total limite de crédito
                        newUsuario.SaldoAtual = double.Parse(dr["SALDO_ATUAL"].ToString());
                        somaSaldo += newUsuario.SaldoAtual;
                        newUsuario.ValorTotalSaldo = somaSaldo; // soma total saldo atual
                        newUsuario.NomeCliente = dr["NOME_CLIENTE"].ToString();
                        newUsuario.ValorGastos = double.Parse(dr["TOTAL_GASTOS"].ToString());
                        somaGastos += newUsuario.ValorGastos;
                        newUsuario.ValorTransacoes = somaGastos; // soma total gastos
                        
                        if(newUsuario.ValorGastos == 0 || newUsuario.LimiteCredito == 0 || newUsuario.LimiteCredito == 0.01 )
                        {
                            newUsuario.PercentualUso = 0;
                            somaPercUso += newUsuario.PercentualUso;
                        }
                        else
                        {
                            newUsuario.PercentualUso = (newUsuario.ValorGastos / newUsuario.LimiteCredito)*100;
                            somaPercUso += newUsuario.PercentualUso;
                        }

                        newUsuario.ValorTotalPercentualUso = (newUsuario.ValorTransacoes / newUsuario.ValorTotalLimite) * 100; //somaPercUso; // soma o percentual de uso de cada cartão

                        cont++;

                        newUsuario.QtdUsuarios = cont;

                        _lista.Add(newUsuario);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _lista;
        }

        /// Metodo Para gerar o relatório de débito por cliente
        /// </summary>
        /// <param name="_usuario"></param>
        /// <returns>List Usuario</Usuario></returns>
        public List<Usuario> DebitoPorCliente(Usuario _usuario)
        {
            List<Usuario> _lista = new List<Usuario>();

            string sql = "SELECT USU.FILIAL_USUARIO, USU.CLIENTE, USU.CODIGO, USU.SEQUENCIA, LPAD(USU.FILIAL_USUARIO,6,0) || '-' || LPAD(USU.CLIENTE,6,0) || ' - ' || FUN_NOME_CLIENTE_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE) TERMINAL_CLIENTE, '3603 28'||SUBSTR(LPAD(USU.CODIGO,8,0),1,2)||' '||SUBSTR(LPAD(USU.CODIGO,8,0),3,4)||' '|| SUBSTR(LPAD(USU.CODIGO,8,0),7,2)|| USU.SEQUENCIA||USU.DIGITO CARTAO, USU.NOME_COMPLETO, USU.MATRICULA, SUBSTR(USU.CPF,1,3)||'.'||SUBSTR(USU.CPF,4,3)||'.'||SUBSTR(USU.CPF,7,3)||'-'||SUBSTR(USU.CPF,10,2) CPF, NVL(USU.LIMITE_CREDITO,0) LIMITE_CREDITO, FUN_GASTOS_USUARIO_FEIRA(USU.FILIAL_USUARIO,USU.CLIENTE, USU.CODIGO,'" + RemoveSpecialCharacters(_usuario.DataInicialPlano, true) + "', '" + RemoveSpecialCharacters(_usuario.DataFinalPlano, true) + "',FUN_PLANO_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE)) TOTAL_GASTOS, NVL(DECODE(USU.STATUS,'C',0,USU.SALDO_ATUAL),0) SALDO_ATUAL FROM FEI_USUARIOS USU, FEI_CLIENTES CLI WHERE USU.FILIAL_USUARIO = CLI.FILIAL AND USU.CLIENTE = CLI.CODIGO AND USU.FILIAL_USUARIO = LPAD('" + RemoveSpecialCharacters(_usuario.FilialCliente.ToString(),true) + "',6,0) ";

            #region ifs

            //AND FUN_GASTOS_USUARIO_FEIRA(USU.FILIAL_USUARIO,USU.CLIENTE, USU.CODIGO,'" + _usuario.DataInicialPlano + "', '" + _usuario.DataFinalPlano + "',FUN_PLANO_FEIRA(USU.FILIAL_USUARIO, USU.CLIENTE)) > 0

            if (_usuario.CodigoCliente != 0 && _usuario.CodigoClienteFinal != 0)
            {
                sql = sql + " AND USU.CLIENTE BETWEEN LPAD('" + RemoveSpecialCharacters(_usuario.CodigoCliente.ToString(),true) + "',6,0) AND LPAD('" + RemoveSpecialCharacters(_usuario.CodigoClienteFinal.ToString(),true) + "',6,0) ";
            }
            
            if (_usuario.GrupoCliente != 0)
            {
                sql = sql + " AND CLI.GRUPO_CLIENTES = '" + RemoveSpecialCharacters(_usuario.GrupoCliente.ToString(),true) +"' ";
            }

            sql = sql + " ORDER BY USU.FILIAL_USUARIO, USU.CLIENTE, USU.CODIGO, USU.NOME_COMPLETO";

            #endregion

            try
            {
                OracleDataReader dr = Conexao.RetornaDataReader(sql,ClasseGlobal.Servidor);

                if (dr.HasRows)
                {
                    double somaLimiteCredito = 0;
                    double somaGastos = 0;
                    double somaSaldo = 0;
                    double somaPercUso = 0;
                    int cont = 0;

                    while (dr.Read())
                    {
                        Usuario newUsuario = new Usuario();

                        newUsuario.FilialCliente = int.Parse(dr["FILIAL_USUARIO"].ToString());
                        newUsuario.CodigoCliente = int.Parse(dr["CLIENTE"].ToString());
                        newUsuario.CodigoUsuario = int.Parse(dr["CODIGO"].ToString());
                        newUsuario.SequenciaUsuario = dr["SEQUENCIA"].ToString();
                        newUsuario.TerminalCliente = dr["TERMINAL_CLIENTE"].ToString();
                        newUsuario.Cartao = dr["CARTAO"].ToString();
                        newUsuario.NomeCompleto = dr["NOME_COMPLETO"].ToString();
                        newUsuario.LimiteCredito = double.Parse(dr["LIMITE_CREDITO"].ToString());
                        somaLimiteCredito += newUsuario.LimiteCredito;
                        newUsuario.ValorTotalLimite = somaLimiteCredito; // soma total limite de crédito
                        newUsuario.SaldoAtual = double.Parse(dr["SALDO_ATUAL"].ToString());
                        somaSaldo += newUsuario.SaldoAtual;
                        newUsuario.ValorTotalSaldo = somaSaldo; // soma total saldo atual
                        newUsuario.ValorGastos = double.Parse(dr["TOTAL_GASTOS"].ToString());
                        somaGastos += newUsuario.ValorGastos;
                        newUsuario.ValorTransacoes = somaGastos; // soma total gastos

                        if (newUsuario.ValorGastos == 0 || newUsuario.LimiteCredito == 0 || newUsuario.LimiteCredito == 0.01)
                        {
                            newUsuario.PercentualUso = 0;
                            somaPercUso += newUsuario.PercentualUso;
                        }
                        else
                        {
                            newUsuario.PercentualUso = (newUsuario.ValorGastos / newUsuario.LimiteCredito) * 100;
                            somaPercUso += newUsuario.PercentualUso;
                        }

                        newUsuario.ValorTotalPercentualUso = (newUsuario.ValorTransacoes / newUsuario.ValorTotalLimite) * 100; // soma o percentual de uso de cada cartão

                        cont++;

                        newUsuario.QtdUsuarios = cont;

                        _lista.Add(newUsuario);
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
