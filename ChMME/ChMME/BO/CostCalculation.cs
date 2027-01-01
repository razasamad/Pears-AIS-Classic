using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class CostCalculation
    {
        private long _PkProductionId;

        public long PkProductionId
        {
            get { return _PkProductionId; }
            set { _PkProductionId = value; }
        }

        private long _MarkedStitches;

        public long MarkedStitches
        {
            get { return _MarkedStitches; }
            set { _MarkedStitches = value; }
        }
        private double _CostPerCone;

        public double CostPerCone
        {
            get { return _CostPerCone; }
            set { _CostPerCone = value; }
        }
        private decimal _ConsumptionPerDesign;

        public decimal ConsumptionPerDesign
        {
            get { return _ConsumptionPerDesign; }
            set { _ConsumptionPerDesign = value; }
        }
        private double _ConeConsumption;

        public double ConeConsumption
        {
            get { return _ConeConsumption; }
            set { _ConeConsumption = value; }
        }
        private double _TotalConsumption;

        public double TotalConsumption
        {
            get { return _TotalConsumption; }
            set { _TotalConsumption = value; }
        }
    }
}
