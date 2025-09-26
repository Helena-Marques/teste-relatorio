using System;
using System.Collections.Generic;
using FrameWorkBrasilCard;
using Oracle.DataAccess.Client;
using System.Text.RegularExpressions; // Garanta que esta linha esteja no seu using

namespace FeirasBrasilcardDLL
{
    public class Autenticacao : Filial
    {
        private string _loginUsuario;

        public string LoginUsuario
        {
            get { return _loginUsuario; }
            set { _loginUsuario = value; }
        }

        private string _senhaUsuario;

        public string SenhaUsuario
        {
            get { return _senhaUsuario; }
            set { _senhaUsuario = value; }
        }

        private bool _retornoAutenticacao;

        public bool RetornoAutenticacao
        {
            get { return _retornoAutenticacao; }
            set { _retornoAutenticacao = value; }
        }

        private string _nomeUsuario;

        public string NomeUsuario
        {
            get { return _nomeUsuario; }
            set { _nomeUsuario = value; }
        }

        private string _loginEncrypt;

        public string LoginEncrypt
        {
            get { return _loginEncrypt; }
            set { _loginEncrypt = value; }
        }

        private string _senhaEncrypt;

        public string SenhaEncrypt
        {
            get { return _senhaEncrypt; }
            set { _senhaEncrypt = value; }
        }

        private string _dataAtual;

        public string DataAtual
        {
            get { return _dataAtual; }
            set { _dataAtual = value; }
        }

        // codigo do usuario na tabela usuarios_portal_feira
        private int _codigoUsuarioFeira;

        public int CodigoUsuarioFeira
        {
            get { return _codigoUsuarioFeira; }
            set { _codigoUsuarioFeira = value; }
        }

        private string _statusUsuariosPortal;

        public string StatusUsuariosPortal
        {
            get { return _statusUsuariosPortal; }
            set { _statusUsuariosPortal = value; }
        }

        private string _emailUsuarioPortal;
        
        public string EmailUsuarioPortal
        {
            get { return _emailUsuarioPortal; }
            set { _emailUsuarioPortal = value; }
        }

        private string _descricaoStatus;

        public string DescricaoStatus
        {
            get { return _descricaoStatus; }
            set { _descricaoStatus = value; }
        }

        private string _validaLogin;

        public string ValidaLogin
        {
            get { return _validaLogin; }
            set { _validaLogin = value; }
        }

        private string _validaEmail;

        public string ValidaEmail
        {
            get { return _validaEmail; }
            set { _validaEmail = value; }
        }

        public List<Autenticacao> AutenticaUsuario(Autenticacao _autenticacao)
        {
            List<Autenticacao> _lista = new List<Autenticacao>();

            try
            {
                string sql = "SELECT CODIGO_USUARIO , LOGIN, SENHA, EMAIL, NOME_USUARIO,STATUS, DECODE(TO_NUMBER(TO_CHAR(SYSDATE,'D')),2,'Segunda-feira',3,'Terça-feira',4,'Quarta-feira', 5,'Quinta-feira',6,'Sexta-feira',7,'Sábado',1,'Domingo')||', '|| TO_CHAR(SYSDATE,'dd','nls_date_language=portuguese') || ' de ' || TO_CHAR(SYSDATE,'Fmmonth','nls_date_language=portuguese') ||  ' de ' || TO_CHAR(SYSDATE,'YYYY','nls_date_language=portuguese') DIAMES_EXTENSO, FILIAL_RESPONSAVEL FROM ADEB.USUARIOS_PORTAL_FEIRA WHERE LOGIN = '" + RemoveSpecialCharacters(_autenticacao._loginUsuario,true) + "' AND SENHA = '" + RemoveSpecialCharacters(_autenticacao.SenhaUsuario,true) + "' AND STATUS = 'A' AND TIPO = 3";

                OracleDataReader dr = null;
                dr = Conexao.RetornaDataReader(sql,ClasseGlobal.Servidor);
                
                if (dr.HasRows)
                {
                    if (dr.Read())
                    {
                        _autenticacao.CodigoUsuarioFeira = int.Parse(dr["CODIGO_USUARIO"].ToString());
                        _autenticacao.LoginUsuario = dr["LOGIN"].ToString();
                        _autenticacao.SenhaUsuario = dr["SENHA"].ToString();
                        _autenticacao.NomeUsuario = dr["NOME_USUARIO"].ToString();
                        _autenticacao.DataAtual = dr["DIAMES_EXTENSO"].ToString();
                        _autenticacao.FilialResponsavel = int.Parse(dr["FILIAL_RESPONSAVEL"].ToString());
                        
                        _autenticacao.RetornoAutenticacao = true;
                    }

                    Criptografia cripto = new Criptografia();

                    cripto.VrDecrypt = _autenticacao.LoginUsuario;
                    _autenticacao.LoginEncrypt = cripto.Encrypt(cripto);

                    cripto.VrDecrypt = _autenticacao.SenhaUsuario;
                    _autenticacao.SenhaEncrypt = cripto.Encrypt(cripto);
                }
                else
                {
                    _autenticacao.RetornoAutenticacao = false;
                }
                
                _lista.Add(_autenticacao);
            }
            catch (Exception)
            {
                throw;
            }
            return _lista;
        }

        public string FormataTitleCase(string texto)
        {
            texto = texto.Replace(" De ", " de ");
            texto = texto.Replace(" E ", " e ");
            return texto;
        }

        public static string RemoveSpecialCharacters_Old(string text, bool allowSpace = false)
        {
            string ret = text;

            if (string.IsNullOrEmpty(ret))
                return ret;

            if (allowSpace)
                ret = System.Text.RegularExpressions.Regex.Replace(text, @"[^0-9a-zA-ZéúíóáÉÚÍÓÁèùìòàÈÙÌÒÀõãñÕÃÑêûîôâÊÛÎÔÂëÿüïöäËYÜÏÖÄçÇ\s]+?", string.Empty);
            else
                ret = System.Text.RegularExpressions.Regex.Replace(text, @"[^0-9a-zA-ZéúíóáÉÚÍÓÁèùìòàÈÙÌÒÀõãñÕÃÑêûîôâÊÛÎÔÂëÿüïöäËYÜÏÖÄçÇ]+?", string.Empty);

            return ret.Replace("/(from|select|insert|delete|where|drop|script|database|lenght|schema|floor|union|limit|#|--|\\\\)/", "");
        }

        // Regex pré-compiladas para melhor performance.
        // Usamos RegexOptions.Compiled para compilar a expressão apenas uma vez.
        // Usamos RegexOptions.None pois não precisamos de outras opções globais.

        // Regex para remover caracteres especiais, permitindo espaços
        private static readonly Regex _regexAllowSpace = new Regex(
            @"[^0-9a-zA-ZéúíóáÉÚÍÓÁèùìòàÈÙÌÒÀõãñÕÃÑêûîôâÊÛÎÔÂëÿüïöäËYÜÏÖÄçÇ\s]+",
            RegexOptions.Compiled
        );

        // Regex para remover caracteres especiais, SEM permitir espaços
        private static readonly Regex _regexNoSpace = new Regex(
            @"[^0-9a-zA-ZéúíóáÉÚÍÓÁèùìòàÈÙÌÒÀõãñÕÃÑêûîôâÊÛÎÔÂëÿüïöäËYÜÏÖÄçÇ]+",
            RegexOptions.Compiled
        );

        // Regex para remover palavras-chave SQL/Shell script.
        // Usamos \b para corresponder a limites de palavra e RegexOptions.IgnoreCase para ignorar maiúsculas/minúsculas.
        // O quantificador + dentro do grupo (?:...) não é necessário aqui, pois já estamos combinando a palavra inteira.
        // Para escapar o '\' e o '-' (se estiverem no meio de um conjunto de caracteres), seria necessário.
        // No entanto, para as palavras-chave que você listou, eles são literais ou estão dentro de um set de caracteres.
        // '#' e '--' são tratados fora do grupo de palavras para maior clareza.
        private static readonly Regex _regexSqlKeywords = new Regex(
            @"\b(?:from|select|insert|delete|where|drop|script|database|length|schema|floor|union|limit|update|alter|create|exec|execute|declare|cast|convert)\b|#|--|\\",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        /// <summary>
        /// Remove caracteres especiais e palavras-chave de uma string.
        /// </summary>
        /// <param name="text">A string de entrada.</param>
        /// <param name="allowSpace">Se true, permite espaços na string resultante.</param>
        /// <returns>A string limpa.</returns>
        public static string RemoveSpecialCharacters(string text, bool allowSpace = false)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            string cleanedText;

            if (allowSpace)
            {
                // Usamos a regex pré-compilada que permite espaços
                cleanedText = _regexAllowSpace.Replace(text, string.Empty);
            }
            else
            {
                // Usamos a regex pré-compilada que NÃO permite espaços
                cleanedText = _regexNoSpace.Replace(text, string.Empty);
            }

            // Agora, aplicamos a regex para remover as palavras-chave indesejadas
            cleanedText = _regexSqlKeywords.Replace(cleanedText, string.Empty);

            return cleanedText;
        }
    }
}
