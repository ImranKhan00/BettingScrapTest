using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BettingScrap
{
    public partial class TransactionHistory : Form
    {
        public string username = "";
        public CoreWebView2Environment sharedEnvironment;
        public TransactionHistory()
        {
            InitializeComponent();
          //  InitializeComponentAsnc();
          
        }

        private async void InitializeComponentAsnc()
        {
            await webView21.EnsureCoreWebView2Async(sharedEnvironment);
        }

        private async void TransactionHistory_Load(object sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async(sharedEnvironment);
            //webView21.CoreWebView2.Navigate("https://www.citibet.com/new_history_live.jsp?uid=" + username);
            //webBrowser1.Navigate("http://ez123.mba139.com/new_history_live.jsp?uid=/http://www.citibet.com/new_history_live.jsp?uid=");
            //refreshTm.Start();
        }

        private void refreshTm_Tick(object sender, EventArgs e)
        {
           // webBrowser1.Refresh();
        }

        private void webView21_CoreWebView2InitializationCompleted(object sender, CoreWebView2InitializationCompletedEventArgs e)
        {
            webView21.CoreWebView2.Navigate("https://www.citibet.com/new_history_live.jsp?uid=" + username);
        }
    }
}
