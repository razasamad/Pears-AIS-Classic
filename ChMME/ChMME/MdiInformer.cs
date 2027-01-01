using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ChMME
{
    class MdiInformer
    {
        public static DateTime LastLoginDate;
        public static bool IsLogin = false;
        public enum Windows
        {
            None = -1,
            Employee = 0, PurchasePrice, Production, Order, CostCalculation, Policy, Invoice,
            SalaryPayment, ExpensePayment, ReceivePayment,
            MonthlySalarySheet, PaidSalaryBalanceSheet, InvoiceBalanceSheet, ReceivePaymentBalanceSheet,
            OrderReport, ProductionReport, CostCalculationReport, InvoiceReport, ExpenseReport,
            PaidSalaryBalanceReport, MonthlySalaryReport, ReceivingBalanceReport, InvoiceBalanceReport
        };
        private static Dictionary<Windows, Form> _openWindows = new Dictionary<Windows, Form>();

        public static void OpenForm(Form childForm, Windows windowName, Form parentForm)
        {
            if (!IsOpen(windowName, childForm))
            {
                childForm.MdiParent = parentForm;
                childForm.Show();
            }
            else
            {
                _openWindows[windowName].Refresh();
                _openWindows[windowName].Activate();
            }
        }

        /// <summary>
        /// is this window is already open or close
        /// </summary>
        /// <param name="windowName"></param>
        /// <returns></returns>
        public static bool IsOpen(Windows windowName, Form formToOpen)
        {
            bool isOpen = true;

            // if window is not open
            if (!_openWindows.ContainsKey(windowName))
            {
                _openWindows.Add(windowName, formToOpen);
                isOpen = false;
            }

            return isOpen;
        }

        /// <summary>
        /// This window is currently opened or not
        /// </summary>
        /// <param name="windowName"></param>
        /// <returns></returns>
        public static bool IsOpen(Windows windowName)
        {
            bool isOpen = false;

            // if window is not open
            if (_openWindows.ContainsKey(windowName))
                isOpen = true;

            return isOpen;
        }

        /// <summary>
        /// close open window
        /// </summary>
        /// <param name="windowName"></param>
        public static void CloseWindow(Windows windowName)
        {
            if (_openWindows.ContainsKey(windowName))
                _openWindows.Remove(windowName);
        }

        /// <summary>
        /// get value by key
        /// </summary>
        /// <param name="formName"></param>
        /// <returns></returns>
        public static Windows GetKeyByValue(Form formName)
        {
            Form frm = new Form();
            Windows win = Windows.None;

            foreach (var i in _openWindows.Keys)
            {
                if (_openWindows.TryGetValue(i, out frm) && frm == formName)
                {
                    win = i;
                    break;
                }
            }

            return win;
        }
    }
}