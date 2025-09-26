using System.Text.RegularExpressions; // Garanta que esta linha esteja no seu using

namespace FeirasBrasilcardDLL
{
    public class Endereco
    {
        private string _nomeEndereco;

        public string NomeEndereco
        {
            get { return _nomeEndereco; }
            set { _nomeEndereco = value; }
        }

        private string _complemento;

        public string Complemento
        {
            get { return _complemento; }
            set { _complemento = value; }
        }

        private string _numero;

        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        private string _bairro;

        public string Bairro
        {
            get { return _bairro; }
            set { _bairro = value; }
        }

        private string _cep;

        public string Cep
        {
            get { return _cep; }
            set { _cep = value; }
        }

        private string _cidade;

        public string Cidade
        {
            get { return _cidade; }
            set { _cidade = value; }
        }

        private string _estado;

        public string Estado
        {
            get { return _estado; }
            set { _estado = value; }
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

        public static string RemoveSpecialCharactersAcento_Old(string text, bool allowSpace = false)
        {
            string ret = text;

            if (string.IsNullOrEmpty(ret))
                return ret;

            /*
            if (allowSpace)
                ret = System.Text.RegularExpressions.Regex.Replace(text, @"[^0-9a-zA-ZéúíóáÉÚÍÓÁèùìòàÈÙÌÒÀõãñÕÃÑêûîôâÊÛÎÔÂëÿüïöäËYÜÏÖÄçÇ\s]+?", string.Empty);
            else
                ret = System.Text.RegularExpressions.Regex.Replace(text, @"[^0-9a-zA-ZéúíóáÉÚÍÓÁèùìòàÈÙÌÒÀõãñÕÃÑêûîôâÊÛÎÔÂëÿüïöäËYÜÏÖÄçÇ]+?", string.Empty);
             */

            return ret.Replace("/(from|select|insert|delete|where|drop|script|database|lenght|schema|floor|union|limit|#|--|\\\\)/", "");
        }

        public static string RemoveSpecialCharactersAcento(string text, bool allowSpace = false)
        {
            // Se a string de entrada é nula ou vazia, não há o que fazer.
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            // Usa a regex pré-compilada para substituir as palavras-chave por uma string vazia.
            string cleanedText = _regexSqlKeywords.Replace(text, string.Empty);

            return cleanedText;
        }
    }
}
