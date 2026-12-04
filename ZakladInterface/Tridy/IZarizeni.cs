using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface.Tridy
{
    internal interface IZarizeni
    {
        public bool JeZapnuto { get; set; }
        public void Zapni();
        public void Vypni();
    }
}
