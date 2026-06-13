using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SampleCodeTKU
{
    internal static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // UI 執行緒例外處理
            Application.ThreadException += Application_ThreadException;

            // 非 UI 執行緒例外處理
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        /// <summary>
        /// UI 執行緒錯誤
        /// </summary>
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show(
                "程式發生錯誤：\n" + e.Exception.Message,
                "系統錯誤",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

        }

        /// <summary>
        /// 非 UI 執行緒錯誤
        /// </summary>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;

            MessageBox.Show(
                "系統發生嚴重錯誤：\n" + ex.Message,
                "重大錯誤",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

          
        }
    }
}