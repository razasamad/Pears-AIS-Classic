using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ChMME.BO;

namespace ChMME
{
    public class Formulae
    {
        private const double PerRound = 7.5;
        private const double StandardRound = 2.77;

        /// <summary>
        /// ParamList must be passed in similar order
        /// </summary>
        /// <param name="paramList">
        /// ThreadPurchasePrice, ZariPurchasePrice, SequncePurchasePrice,
        /// MachineNumber, ZariQuantity, SequenceQuantity, 
        /// TotalStitch, DesignStitch, HeadOff</param>
        /// <returns>Object of CostCalculation</returns>
        internal static CostCalculation GetCostCalculation(params object[] paramList)
        {
            CostCalculation costCal = new CostCalculation();

            /*** limits ***/
            // (thread per cone = 300,000)
            const int tpc = 300000;
            // (sequence per disc = 30,000)
            const int spd = 30000;
            // (zari per cone = 300,000)
            const int zpc = 300000;


            /*** purchase price ***/
            double threadPrice = Convert.ToDouble(paramList[0]);
            double zariPrice = Convert.ToDouble(paramList[1]);
            double seqPrice = Convert.ToDouble(paramList[2]);


            /*** input figures ***/
            int machineHeads = paramList[3].ToString().Contains("42") ? 42 : 21;
            double markedZariQty = Convert.ToDouble(paramList[4]);
            double markedSeqQty = Convert.ToInt32(paramList[5]);
            double ts = Convert.ToInt32(paramList[6]);
            double ds = Convert.ToInt32(paramList[7]);


            /*** calculated figures ***/
            // ( thread% = 100% - zari% )
            double markedThreadQty = 100 - markedZariQty;
            int workingHeads = machineHeads - Convert.ToInt32(paramList[8]);


            /*** marked count ***/
            markedZariQty = ts * (markedZariQty / 100) * workingHeads;
            markedThreadQty = ts * (markedThreadQty / 100) * workingHeads;
            markedSeqQty = ts * (markedSeqQty / ds) * workingHeads;


            /*** consumed quantity ***/
            double consumedThreadQty = (markedThreadQty / Convert.ToDouble(tpc));
            double consumedZariQty = (markedZariQty / Convert.ToDouble(zpc));
            double consumedSeqQty = (markedSeqQty / Convert.ToDouble(spd));


            /*** consumed cost ***/
            double consumedThreadCost = threadPrice * consumedThreadQty;
            double consumedZariCost = zariPrice * consumedZariQty;
            double consumedSeqCost = seqPrice * consumedSeqQty;



            /*** store in object values in object ***/
            costCal.ConsumedSequenceCost = HelperFunction.GetUpto2Decimals(consumedSeqCost);
            costCal.ConsumedSequenceDiscs = Convert.ToInt32(Math.Floor(consumedSeqQty));

            costCal.ConsumedThreadCost = HelperFunction.GetUpto2Decimals(consumedThreadCost);
            costCal.ConsumedThreadCones = Convert.ToInt32(Math.Floor(consumedThreadQty));

            costCal.ConsumedZariCost = HelperFunction.GetUpto2Decimals(consumedZariCost);
            costCal.ConsumedZariCones = Convert.ToInt32(Math.Floor(consumedZariQty));

            return costCal;
        }

        /// <summary>
        /// CurrentStitch is must required here.
        /// Get Total Yards Printed.
        /// Get Total Round Completed.
        /// Get Stitch Per Yard, for Total Stitch of a Production.
        /// </summary>
        /// <param name="isGetAll">Is getting only SPY or All</param>
        public static void SetResultantValues(int totalDesignStitch, int totalProductionStitch, int currentStitch, out double spy, out double totalYards,
            out double approximateCompletedRounds, bool isGetAll = false)
        {
            spy = Formulae.GetStitchPerYard(totalDesignStitch);
            totalYards = approximateCompletedRounds = 0;

            if (isGetAll)
            {
                totalYards = Formulae.GetTotalYardsPrint(totalProductionStitch, spy);
                approximateCompletedRounds = Formulae.GetApproximateTotalRounds(totalDesignStitch, currentStitch, totalProductionStitch);

                totalYards = HelperFunction.GetUpto2Decimals(totalYards);
                //completedRounds = Convert.ToInt32(Math.Floor(approximateCompletedRounds));
            }

            spy = Math.Floor(spy);
        }

        /// <summary>
        /// Get Stitch Per Yard of Design Stitch
        /// </summary>
        /// <param name="designStitch">Design Stitch of a Design</param>
        /// <returns></returns>
        public static double GetStitchPerYard(object designStitch)
        {
            int designSt = 0;
            double spy = 0;

            // (stitch per yard = design stitich / 7.5)            
            int.TryParse(designStitch.ToString(), out designSt);
            spy = designSt / PerRound;

            return spy;
        }

        /// <summary>
        /// Get Total Yards Printed out through a Production
        /// </summary>
        /// <param name="totalProductionStitch">Total Stitches marked by operator in a single Production (without including extension production)</param>
        /// <param name="spy">Stitch Per Yard of Design Stitch</param>
        /// <returns></returns>
        public static double GetTotalYardsPrint(object totalProductionStitch, double spy)
        {
            int totalSt = 0;
            double totalYards = 0;

            // (total yards print = total stitch / spy)
            int.TryParse(totalProductionStitch.ToString(), out totalSt);
            totalYards = totalSt / spy;

            return totalYards;
        }

        /// <summary>
        /// Get Approximate Total Rounds of Production
        /// </summary>
        /// <param name="totalDesignStitch">Sum of all design description Stitch Quantity</param>
        /// <param name="currentStitch">Incomplete Design Stitch (Stitch Marked) of calculating Production</param>
        /// <param name="totalProductionStitch">Total Stitches marked by operator in calculating Production (without including extension production)</param>
        /// <returns></returns>
        public static double GetApproximateTotalRounds(int totalDesignStitch, int currentStitch, int totalProductionStitch)
        {
            double totalRound = 0;

            if (totalDesignStitch > 0)
            {
                int stitchConcernWithTodayProduction = 0;
                stitchConcernWithTodayProduction = totalProductionStitch - currentStitch;

                // (number of rounds = total yards / 7.5)
                // (number of rounds = stitch of this production / design stitch)
                //exactTotalRounds = (stitchConcernwWithTodayProduction / spy) / 7.5;
                totalRound = (stitchConcernWithTodayProduction / totalDesignStitch);
            }

            return totalRound;
        }

        /// <summary>
        /// Get Compeleted No. of Rounds in this Stitch Count
        /// </summary>
        /// <param name="designStitch"></param>
        /// <param name="stitchQuantity"></param>
        /// <returns></returns>
        public static int GetCompletedRounds(int designStitch, int stitchQuantity)
        {
            double approximateCompletedRounds = Formulae.GetApproximateTotalRounds(designStitch, 0, stitchQuantity);

            return Convert.ToInt32(Math.Floor(approximateCompletedRounds));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="costPerMStitches">Cost Per 1000 Stitches</param>
        /// <param name="totalStitch">Total Design Stitch of Order</param>
        /// <returns>Cost Per Yard</returns>
        public static double GetCostPerYard(double costPerMStitches, int totalStitch)
        {
            // cost per yard
            // ( CPY = (Total Stitch / 1000) * CostPer1000Stitch * 2.77 )
            // or
            // ( CPY = Total Stitch * Rate * 2.77 )
            return Convert.ToDouble((totalStitch / 1000) * costPerMStitches) * StandardRound;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fabricLength">Total Fabric Length</param>
        /// <param name="designCount">Total Design Stitch</param>
        /// <returns>Total Number of Rounds in Order</returns>
        public static int GetCompletedRounds(double fabricLength, int designCount)
        {
            // total rounds (fabric length / 7.5 yards * fabric len * design count)
            return Convert.ToInt32(Math.Floor(fabricLength / PerRound) * designCount);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="CostPerYard"></param>
        /// <returns></returns>
        public static double GetCostPerRound(double CostPerYard)
        {
            // cost per round (1 round = 7.5 yards)                
            return CostPerYard * PerRound;
        }
    }
}
