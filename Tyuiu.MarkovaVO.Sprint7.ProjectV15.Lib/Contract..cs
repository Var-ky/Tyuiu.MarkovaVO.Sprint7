using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.MarkovaVO.Sprint7.ProjectV15.Lib
{
    public class Contract
    {
        public string Code { get; set; } = "";
        public string Organization { get; set; } = "";
        public string ContractType { get; set; } = "";
        public double Amount { get; set; }
        public bool IsCompleted { get; set; }

    }
}
