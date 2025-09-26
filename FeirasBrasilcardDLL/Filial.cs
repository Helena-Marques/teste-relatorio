using System;
using System.Collections.Generic;
using FrameWorkBrasilCard;
using Oracle.DataAccess.Client;

namespace FeirasBrasilcardDLL
{
    public class Filial : Endereco
    {
        private int _filialResponsavel;

        public int FilialResponsavel
        {
            get { return _filialResponsavel; }
            set { _filialResponsavel = value; }
        }
        
        private int _codigoFilial;

        public int CodigoFilial
        {
            get { return _codigoFilial; }
            set { _codigoFilial = value; }
        }

        private string _descricaoFilial;
        
        public string DescricaoFilial
        {
            get { return _descricaoFilial; }
            set { _descricaoFilial = value; }
        }
    }
}
