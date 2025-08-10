using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.IO;
using System.Threading;
using BettingScrap.Properties;
using RestSharp;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net.NetworkInformation;
using System.Timers;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
using HtmlAgilityPack;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Data.Common;
using System.Drawing.Drawing2D;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace BettingScrap
{
    public partial class MainFrom : Form
    {
        string BET_OK = "BET Request accepted.";
        string BET_OK2 = "Your BET order has been fully transacted";
        string EAT_OK = "Your EAT order has been fully transacted";
        string EAT_OK2 = "EAT Request accepted";
        string BET_OK3 = "Your BET order has been partially transacted";
        string EAT_OK3 = "Your EAT order has been partially transacted";

        private CoreWebView2Environment sharedEnvironment;

        List<Presetting> prebetslist = new List<Presetting>();
        List<Presetting> preeatslist = new List<Presetting>();
        List<Presetting> preeats1list = new List<Presetting>();
        List<Presetting> preeats2list = new List<Presetting>();
        List<Presetting> preautobetslist = new List<Presetting>();
        List<Presetting> preautoeatslist = new List<Presetting>();
        TransactionHistory TForm;
        bool transHistory = true;
        static bool flag = true;
        string url = null;
        List<Runner> runners = new List<Runner>();
        List<CBMarket> cBMarkets = new List<CBMarket>();
        string path = System.IO.Path.GetDirectoryName(Application.ExecutablePath);
        string horse, dog, harness;
        static string race_country = "";
        static string code = "";
        string source = string.Empty;
        //. set the app id for the PGI 33 as "33".
        string m_app_id = "33";
        GotSpotAPI m_api;
        public MainFrom()
        {
            InitializeComponent();
            InitializeAsync();
            horse = path + "\\horse.png";
            dog = path + "\\dog.png";
            harness = path + "\\harness.png";
            this.MinimumSize = new Size(1024, 719);
            Presetting();
            ReadCSNews();
            ReadCancel();
            ReadAbbreviation();
        }
        private async void InitializeAsync()
        {
            string userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MySharedWebView2Profile");
            sharedEnvironment = await CoreWebView2Environment.CreateAsync(null, userDataFolder);

            await webView21.EnsureCoreWebView2Async(sharedEnvironment);
            webView21.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested;
            webView21.CoreWebView2.DOMContentLoaded += WebView21_DOMContentLoaded;

          //  webView21.CoreWebView2.Navigate("https://www.citibet.com/login.jsp");
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //FixBrowserEmulation();
         //  await webView21.EnsureCoreWebView2Async();
            
            this.KeyPreview = true;
            using (StreamReader readtext = new StreamReader(path + "\\ccrate.txt"))
            {
                string readMeText = null;
                while ((readMeText = readtext.ReadLine()) != null)
                {
                    ccrateTxt.Text = readMeText;
                }
            }

            typeof(System.Windows.Forms.ListView).InvokeMember("DoubleBuffered",
             System.Reflection.BindingFlags.SetProperty 
             | System.Reflection.BindingFlags.Instance 
             | System.Reflection.BindingFlags.NonPublic,
             null, marketLview, new object[] { true });

            marketLview.Columns.Add("Remain", 75);
            marketLview.Columns.Add("Country", 35);
            marketLview.Columns.Add("Location", 150);
            PGI_Check_Thread.Start();

            dividendLview.Clear();
            dividendLview.View = View.Details;
            dividendLview.Columns.Add("CB Runner Name", 200);
            dividendLview.Columns.Add("Unmatch", 70);
            dividendLview.Columns.Add("30%", 56);
            dividendLview.Columns.Add("70%", 63);
            dividendLview.Columns.Add("TOTAL", 70);
            dividendLview.Columns.Add("PGI", 70);
            dividendLview.Columns.Add("BAL", 70);
            dividendLview.Columns.Add("DELETE", 50);

            MenuItem[] mi = new MenuItem[] { 
                new MenuItem("FP", onFPCheck_click),
                new MenuItem("Diff", onDiffCheck_click),
                new MenuItem("Win", onWinCheck_click),
                new MenuItem("Place", onPlaceCheck_click) ,
                new MenuItem("Matched", onMatchedCheck_click) ,
                new MenuItem("Unmatched", onUnmatchedCheck_click) ,
                new MenuItem("Bet", onBetCheck_click) ,
                new MenuItem("Eat", onEatCheck_click) ,
                new MenuItem("Eat1", onEat1Check_click) ,
                new MenuItem("Eat2", onEat2Check_click) ,
                new MenuItem("30%", on30Check_click) ,
                new MenuItem("70%", on70Check_click) ,
                new MenuItem("PG", onPGCheck_click) ,
                new MenuItem("Total", onTotalCheck_click) ,
                new MenuItem("PGI", onPGICheck_click) ,
                new MenuItem("BAL", onBALCheck_click)

            };
            dividendLview.ContextMenu = new ContextMenu(mi);

            unmatchLView.Columns.Add("Rc", 30);
            unmatchLView.Columns.Add("Hs", 30);
            unmatchLView.Columns.Add("Win", 30);
            unmatchLView.Columns.Add("Plc", 30);
            unmatchLView.Columns.Add("$", 30);
            unmatchLView.Columns.Add("Limit", 50);
            matchLView.Columns.Add("Rc", 30);
            matchLView.Columns.Add("Hs", 30);
            matchLView.Columns.Add("Win", 30);
            matchLView.Columns.Add("Plc", 30);
            matchLView.Columns.Add("$", 30);
            matchLView.Columns.Add("Limit", 50);


            newsLView.Clear();
            newsLView.Columns.Add("CitiBet Name", 200);
            newsLView.Columns.Add("CitiBet News", 600);

            eataryTimer.Start();
            //webBrowser1.AllowNavigation = true;
            //webBrowser1.AllowWebBrowserDrop = true;
            //webBrowser1.ScriptErrorsSuppressed = true;
         //   webView21.CoreWebView2.Navigate("https://www.citibet.com/login.jsp");
            //webBrowser1.Navigate("http://www.mba139.com/login.jsp?e=3&s=true/http://www.citibet.com/login.jsp?e=3&s=true");

            //while (webBrowser1 != null && webBrowser1.ReadyState != WebBrowserReadyState.Interactive)
            //    Application.DoEvents();
            
        }

        private void CoreWebView2_NewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;
            webView21.CoreWebView2.Navigate(e.Uri);
        }

        //private void FixBrowserEmulation()
        //{
        //    string appName = System.IO.Path.GetFileName(Application.ExecutablePath);
        //    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION",
        //                      appName, 11001, RegistryValueKind.DWord); // 11001 = IE11
        //}
        private void updateDividedColumns(int index, int width = 70)
        {
            if (flag_columns[index])
            {
                flag_columns[index] = false;
                dividendLview.Columns[index + 1].Width = 0;
            }
            else
            {
                flag_columns[index] = true;
                dividendLview.Columns[index + 1].Width = width;
            }
            WriteFlagsInfo();
          //  Application.DoEvents();
        }

        private void onEatCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(7, 30);
        }
        private void onEat1Check_click(object sender, EventArgs e)
        {
            updateDividedColumns(8, 35);
        }
        private void onEat2Check_click(object sender, EventArgs e)
        {
            updateDividedColumns(9, 35);
        }
        private void onBetCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(6, 40);
        }

        private void onBALCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(15);
        }

        private void onPGICheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(14);
        }

        private void onTotalCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(13);
        }

        private void onPGCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(12);
        }

        private void on70Check_click(object sender, EventArgs e)
        {
            updateDividedColumns(11, 63);
        }

        private void on30Check_click(object sender, EventArgs e)
        {
            updateDividedColumns(10,56);
        }

        private void onUnmatchedCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(5);
        }

        private void onMatchedCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(4);

        }

        private void onPlaceCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(3);

        }

        private void onWinCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(2);
        }

        private void onDiffCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(1);
        }

        private void onFPCheck_click(object sender, EventArgs e)
        {
            updateDividedColumns(0);
        }

        bool[] flag_columns = new bool[20];
        bool cancel_option = true;
        private async void timer1_Tick(object sender, EventArgs e)
        {
            
            DisplayInfo();
            //CB market info && PGI EX info showing 

            if (cbinfoOpt.Checked)
            {
                cbGbx.Visible = true;
                pgiGbx.Visible = false;
            }
            else if (pgiinfoOpt.Checked)
            {
                cbGbx.Visible = false;
                pgiGbx.Visible = true;
            }

            //get race number  class  dd - selected - text
            try
            {

                source = await GetPageSourceAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(source);
                var view2 = doc.GetElementbyId("view2");
                if (view2 != null)
                {
                    var nds = view2.SelectNodes(".//label");
                    foreach (var label in view2.SelectNodes(".//label"))
                    {

                        if (label.Attributes["class"].Value.Equals("dd-selected-text"))
                        {
                            string raceNumber = label.InnerText;
                            string raceN = raceNumber.Replace("Race ", "");
                            if (raceNLb.Text != raceN)
                                raceNLb.Text = raceN;

                            break;
                        }

                    }
                }
           
            }
            catch { }
           

            //auto delete option
            if (newsLView.Items.Count > 0 && cancel_option)
            {
                string news = newsLView.Items[0].SubItems[1].Text;
                foreach (var cskeyword in delete_ary)
                {
                    if (news.Contains(cskeyword))
                    {
                        //auto delete eat
                        if (eatcancelRd.Checked)
                        {
                            DeleteAll(true, false);
                        }
                        //auto delete bet
                        if (betcancelRd.Checked)
                        {
                            DeleteAll(false, true);
                        }
                        //auto delete all
                        if (allcancelRd.Checked)
                        {
                            DeleteAll(true, true);
                        }
                    }
                }
            }


        }
        //private HtmlElement FindALink(string href, string innerText)
        //{
        //    DateTime startTime = DateTime.Now;

        //    HtmlElement upcomingA = null;

        //    while ((webBrowser1.Document == null || upcomingA == null) && DateTime.Now.Subtract(startTime).TotalSeconds < 30)
        //    {
        //        Application.DoEvents();
        //        foreach (HtmlElement el in webBrowser1.Document.GetElementsByTagName("a"))
        //        {
        //            if (el.InnerText == innerText)
        //            {
        //                upcomingA = el;
        //                break;
        //            }
        //            else
        //                continue;
        //        }

        //    }
        //    return upcomingA;
        //}


        bool linksPageLoaded = false;
        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {

            if (e.Url.AbsoluteUri.StartsWith("https://www.citibet.com/player.jsp"))
                linksPageLoaded = true;

            //if (e.Url.AbsoluteUri.StartsWith("http://ez123.mba139.com/player.jsp/http://web.citibet.com/player.jsp"))
            //    linksPageLoaded = true;

            if (linksPageLoaded)
            {
                //. Connect to Active Server...
                if(!CheckSuspendState())
                {
                    linksPageLoaded = false;
                    ResetMarketInfo();
                    ResetRunnerInfo();
                    acting_auto = true;
                    cancel_option = true;
                    timer1.Start();
                    autoTimer.Start();
                }
                else
                {
                    ExitAppOnSupended("You are already suspended.");
                }
            }

        }

        private bool CheckSuspendState()
        {
            bool isSuspended = false;
            if (m_api == null)
            {
                //. Initialize API.
            //    m_api = new GotSpotAPI(m_app_id, label3.Text, webBrowser1.Document.GetElementById("username").InnerText);

                //if (m_api.check_active())
                //{
                //    //. setup the callback function.
                //    m_api.OnDeactive(OnDeactiveHandler);
                //    isSuspended = false;
                //}
                //else
                //{
                //    isSuspended = true;
                //}
            }

            return isSuspended;
        }

        private void OnDeactiveHandler(bool p_active)
        {
            if (!p_active)
            {
                ExitAppOnSupended("Sorry, you are suspended now.");
            }
            return;
        }

        private void ExitAppOnSupended(string message)
        {
            autoTimer.Stop();
            timer1.Stop();

            // disable all control.
            set_disable();

            //. logout
            m_api.logout();
            //. Popup MessageBox.
            MessageBox.Show(message);
            //. exit application.
            Application.Exit();
        }
        public void disable(Control con)
        {
            foreach (Control c in con.Controls)
            {
                disable(c);
            }
            con.Enabled = false;
        }
        public void set_disable()
        {
            Control cc = (Control)this;
            disable(cc);
            this.Enabled = true;
        }

        List<Runner> runs = new List<Runner>();
        public void DisplayInfo()
        {
           // Presetting();
            CBMarketInfo();
            CBRunnerInfo();
            AccountBox();
            News();
            try
            {
                PGIMarket();
            }
            catch { }
        
            UpdateReadyPGIService();
            UpdateTotalPGIBal();
            if (enabled_pgi)
            {
                if (pgiBalLb.Text == "")
                {
                    GetPGIBalance();
                    PGIBalanceTm.Start();
                }
            }

        }

        private void AccountBox()
        {
            try
            {
                if (string.IsNullOrEmpty(source))
                {
                    return;
                }
         //       source = await GetPageSourceAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(source);
                if (doc.GetElementbyId("username") == null)
                {
                    return;
                }
                string username = doc.GetElementbyId("username").InnerText.Trim();
                string credit_balance = doc.GetElementbyId("AC_BAL").InnerText.Trim();
                string my_pl = doc.GetElementbyId("AC_PL").InnerText.Trim();
                userLb.Text = username;
                creditLb.Text = credit_balance;
                myplLb.Text = my_pl;
            }
            catch (Exception)
            {

            }
        }
        
        private bool updatingNews = false;
        private void News()
        {
            try
            {
                if (string.IsNullOrEmpty(source))
                {
                    return;
                }
                //       source = await GetPageSourceAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(source);
                HtmlNode news1st = doc.GetElementbyId("news1st");
                if (news1st == null)
                {
                    return;
                }
                string newss = news1st.SelectSingleNode("//marquee[@id = 'nwsByLoc']").InnerText.Replace("&nbsp;", "").Trim();
                string news1 = newss; //webBrowser1.Document.GetElementById("news1st").Document.GetElementById("nwsByLoc").InnerText;

                string mar1 = "";
                mar1 = country + "-" + location;

                if (!updatingNews)
                {
                    ListViewItem item1 = new ListViewItem(new[] { mar1, news1 });
                    newsLView.Items.Add(item1);
                }
                else
                {
                    if (newsLView.Items[0].SubItems[0].Text != mar1)
                        newsLView.Items[0].SubItems[0].Text = mar1;

                    if (news1 != null && newsLView.Items[0].SubItems[1].Text != news1)
                        newsLView.Items[0].SubItems[1].Text = news1;

                }

            }
            catch (Exception)
            {
            }

            updatingNews = true;
        }

        private void ResetMarketInfo()
        {
            marketLview.Clear();
            marketLview.Columns.Add("Remain", 75);
            marketLview.Columns.Add("Country", 35);
            marketLview.Columns.Add("Location", 150);
            //marketLview.Columns.Add("   RC |  Citibet Market", 250);
            updatingMarketInfo = false;
        }



        bool updatingMarketInfo = false;

   
        private async void CBMarketInfo()
        {
            try
            {
                
                 source = await GetPageSourceAsync();
                 var doc = new HtmlDocument();
                 doc.LoadHtml(source);

                 var up_content = doc.GetElementbyId("Row_All_CONTENT");
                if (up_content == null)
                {
                    return;
                }
                 var divs = up_content.SelectNodes("div");

                 List<HtmlNode> cardcontaiers_e = new List<HtmlNode>();
                foreach (var div in divs)
                {
                    //string cls = div.GetAttributes("className").ToString();
                    if (div.Attributes["class"].Value.Contains("cardcontaioner"))
                    {
                        int subcount = 0;
                        var divp = div.SelectNodes("div");
                        foreach (var sub in divp)
                        {
                            if (sub.Attributes["class"].Value.Contains("expendline"))
                            {
                                cardcontaiers_e.Add(div);
                                subcount++;
                            }
                        }
                        if (subcount == 0)
                             cardcontaiers_e.Add(div);
                    }




                    int count = cardcontaiers_e.Count;
                    string[] icons = new string[count];
                    string[] links = new string[count];
                    string[] countries = new string[count];
                    string[] locations = new string[count];
                    string[] remains = new string[count];
                    int I = 0;
                    string icon = "";

                    //List<HtmlElement> times_e = new List<HtmlElement>();
                    //List<HtmlElement> locations_e = new List<HtmlElement>();
                    //List<HtmlElement> countries_e = new List<HtmlElement>();
                    cBMarkets.Clear();

                    foreach (HtmlNode item in cardcontaiers_e)
                    {
                        icon = item.Attributes["class"].Value;
                        if (icon.Contains("horse"))
                            icons[I] = horse;
                        else if (icon.Contains("harness"))
                            icons[I] = harness;
                        else if (icon.Contains("dog"))
                            icons[I] = dog;

                        var btns = item.SelectNodes(".//a");
                        foreach (HtmlNode a in btns)
                        {
                            if (a.InnerText.Length > 1)
                            {
                                string outer = a.OuterHtml;
                                string[] aa = outer.Split('\"');
                                string onclick = "";

                                if (aa.Length > 5)
                                    onclick = aa[5];

                                if (onclick.Split(',').Count() > 1)
                                {
                                    string link1 = onclick.Split(',')[1];
                                    if (link1.Contains("player.jsp"))
                                    {
                                        links[I] = "https://www.citibet.com" + link1.Replace('\'', ' ').Trim();
                                        //links[I] = "http://ez123.mba139.com/http://web.citibet.com" + link1.Replace('\'', ' ').Trim();
                                        break;
                                    }
                                }
                            }
                        }

                        foreach (HtmlNode dd in item.SelectNodes(".//dd"))
                        {
                            if (dd.Attributes["class"].Value.Contains("country_name"))
                                countries[I] = WebUtility.HtmlDecode(dd.InnerText);

                            if (dd.Attributes["class"].Value.Contains("location_name"))
                                locations[I] = WebUtility.HtmlDecode(dd.InnerText);

                            if (dd.Attributes["class"].Value.Contains("rc_time"))
                            {
                                remains[I] = WebUtility.HtmlDecode(dd.InnerText);
                                break;
                            }
                        }

                        if (!String.IsNullOrEmpty(remains[I]))
                        {

                            CBMarket cBMarket = new CBMarket();
                            cBMarket.country = countries[I];
                            cBMarket.location = locations[I];
                            cBMarket.remain_time = remains[I];
                            cBMarket.link = links[I];
                            cBMarket.icon = icons[I];
                            cBMarket.index = I;
                            var check = cBMarkets.FirstOrDefault(s => s.link == links[I]);
                            if (check == null)
                                cBMarkets.Add(cBMarket);
                            cBMarket = null;

                        }

                        I++;
                    }

                    string filter = filterTxt.Text.Trim();
                    string[] filters = filter.Split(',');

                    ImageList imageList = new ImageList();
                    imageList.ImageSize = new Size(30, 30);

                    foreach (var item in cBMarkets)
                    {
                        if ((horseChk.Checked && item.icon.Contains("horse.png")) || (harnessChk.Checked && item.icon.Contains("harness.png")) || (dogChk.Checked && item.icon.Contains("dog.png")))
                            if (!string.IsNullOrEmpty(item.icon))
                            {
                                if (filter.Length > 1)
                                {
                                    foreach (var f in filters)
                                    {
                                        if (f.ToLower().Trim().Contains(item.country.ToLower().Trim()))
                                        {
                                            imageList.Images.Add(Image.FromFile(item.icon));
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    imageList.Images.Add(Image.FromFile(item.icon));
                                }
                            }
                    }
                 
                    marketLview.BeginUpdate();
                    if (!updatingMarketInfo)
                    {
                        marketLview.SmallImageList = imageList;
                    }

                    int market_index = 0;
                    for (int i = 0; i < cBMarkets.Count; i++)
                    {
                        if ((horseChk.Checked && cBMarkets[i].icon.Contains("horse.png")) || (harnessChk.Checked && cBMarkets[i].icon.Contains("harness.png")) || (dogChk.Checked && cBMarkets[i].icon.Contains("dog.png")))
                            if (!string.IsNullOrEmpty(cBMarkets[i].icon))
                            {
                                if (filter.Length > 1)
                                {
                                    foreach (var f in filters)
                                    {
                                        if (f.ToLower().Trim().Contains(cBMarkets[i].country.ToLower().Trim()))
                                        {
                                            if (market_index > marketLview.Items.Count - 1)
                                            {
                                                ListViewItem item1 = new ListViewItem();
                                                item1.SubItems.Add(cBMarkets[i].remain_time);
                                                item1.SubItems.Add(cBMarkets[i].country);
                                                item1.SubItems.Add(cBMarkets[i].location);
                                                item1.ImageIndex = market_index;
                                                item1.Tag = cBMarkets[i];
                                                marketLview.Items.Add(item1);
                                                item1 = null;
                                            }
                                            else
                                            {
                                                marketLview.Items[market_index].Tag = cBMarkets[i];
                                                if (marketLview.Items[market_index].SubItems[0].Text != cBMarkets[i].remain_time)
                                                    marketLview.Items[market_index].SubItems[0].Text = cBMarkets[i].remain_time;

                                                if (marketLview.Items[market_index].SubItems[1].Text != cBMarkets[i].country)
                                                    marketLview.Items[market_index].SubItems[1].Text = cBMarkets[i].country;

                                                if (marketLview.Items[market_index].SubItems[2].Text != cBMarkets[i].location)
                                                    marketLview.Items[market_index].SubItems[2].Text = cBMarkets[i].location;
                                            }
                                            market_index++;
                                            break;
                                        }
                                    }
                                }
                                else
                                {


                                    if (market_index > marketLview.Items.Count - 1)
                                    {
                                        ListViewItem item1 = new ListViewItem();
                                        item1.SubItems.Add(cBMarkets[i].remain_time);
                                        item1.SubItems.Add(cBMarkets[i].country);
                                        item1.SubItems.Add(cBMarkets[i].location);
                                        item1.ImageIndex = market_index;
                                        marketLview.Items.Add(item1);
                                        item1 = null;

                                    }
                                    else
                                    {
                                        if (marketLview.Items[market_index].SubItems[0].Text != cBMarkets[i].remain_time)
                                            marketLview.Items[market_index].SubItems[0].Text = cBMarkets[i].remain_time;

                                        if (marketLview.Items[market_index].SubItems[1].Text != cBMarkets[i].country)
                                            marketLview.Items[market_index].SubItems[1].Text = cBMarkets[i].country;

                                        if (marketLview.Items[market_index].SubItems[2].Text != cBMarkets[i].location)
                                            marketLview.Items[market_index].SubItems[2].Text = cBMarkets[i].location;
                                    }
                                    market_index++;
                                }

                            }
                    }


                    if (marketLview.Items.Count > market_index)
                    {
                        for (int k = market_index; k < marketLview.Items.Count; k++)
                        {
                            marketLview.Items.RemoveAt(k);
                        }
                    }

                    marketLview.EndUpdate();
                }
                
            }
            catch (Exception e)
            {
                // throw e;
            }

            if (marketLview.Items.Count > 0)
            {
                updatingMarketInfo = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            string temp = filterTxt.Text.Trim();
            if (temp.Length < 2)
            {
                updatingMarketInfo = false;
                CBMarketInfo();
                return;
            }
            string[] filters = filterTxt.Text.Split(',');
            marketLview.Clear();
            marketLview.Columns.Add("   RC |  Citibet Market", 250);
            ImageList imageList = new ImageList();
            imageList.ImageSize = new Size(30, 30);
            
            List<CBMarket> cbs = new List<CBMarket>();
            foreach (var item in filters)
            {
                foreach (var market in cBMarkets)
                {
                    if (market.country.ToLower().Trim().Contains(item.ToLower().Trim()) && market.icon != null)
                    {
                            imageList.Images.Add(Image.FromFile(market.icon));
                            cbs.Add(market);
                    }
                }
            }
            marketLview.SmallImageList = imageList;

            for (int i = 0; i < cbs.Count; i++)
            {
                marketLview.Items.Add(cbs[i].GetMarketInfo(), i);
            }
            imageList = null;
            cbs = null;
            updatingMarketInfo = true;
        }

        private void marketLview_MouseDoubleClick(object sender, MouseEventArgs e)
        {

            if (marketLview.Items.Count > 0 && marketLview.SelectedItems.Count > 0)
            {
                timer1.Stop();
                string remain = marketLview.SelectedItems[0].SubItems[0].Text;
                string country = marketLview.SelectedItems[0].SubItems[1].Text;
                string location = marketLview.SelectedItems[0].SubItems[2].Text;
                foreach (var item in cBMarkets)
                {

                    if (item.remain_time == remain && item.country == country && item.location == location)
                    {
                        var market = item;
                        url = market.link.Replace("&amp;", "&");
                        set_first_price = true;
                        if (country.Contains("HK"))
                        {
                            url = url.Replace("3S", "3H");
                        }
                        try
                        {
                            //  webBrowser1.Navigate(new Uri(url));
                            webView21.Source = new Uri(url);
                            filebetLbx.Items.Clear();
                            responsLbx.Items.Clear();
                            statusLbx.Items.Clear();
                        }
                        catch (System.UriFormatException ur)
                        {
                            MessageBox.Show(ur.ToString());
                        }
                        break;
                    }
                }

            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
        }

        private void webBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
        }
        bool new_popup = true;
        private void webBrowser1_NewWindow(object sender, CancelEventArgs e)
        {
            e.Cancel = new_popup;

        }

        private void ResetRunnerInfo()
        {
            dividendLview.Clear();
            dividendLview.Columns.Add("CB Runner Name", 200);
            dividendLview.Columns.Add("FP", 0);
            dividendLview.Columns.Add("Diff(%)", 0);
            dividendLview.Columns.Add("Win", 0);
            dividendLview.Columns.Add("Place", 0);
            dividendLview.Columns.Add("Match", 50);
            dividendLview.Columns.Add("Unmatch", 50);
            dividendLview.Columns.Add("Bet", 0);
            dividendLview.Columns.Add("Eat", 0);
            dividendLview.Columns.Add("Eat1", 0);
            dividendLview.Columns.Add("Eat2", 0);
            dividendLview.Columns.Add("30%", 56);
            dividendLview.Columns.Add("70%", 63);
            dividendLview.Columns.Add("PG", 25);
            dividendLview.Columns.Add("TOTAL", 70);
            dividendLview.Columns.Add("PGI", 70);
            dividendLview.Columns.Add("BAL", 70);
            dividendLview.Columns.Add("DELETE", 50);
            ReadFlagsInfo();
            updatingRunnerInfo = false;
        }

        bool updatingRunnerInfo = false;

        private void presetBtn_Click(object sender, EventArgs e)
        {
            PresetForm presetForm = new PresetForm(this);
            presetForm.ShowDialog();
        }

        private void dividendLview_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (dividendLview.Bounds.Contains(new Point(e.X, e.Y)))
                    dividendLview.ContextMenu.Show(dividendLview, new Point(e.X, e.Y));
            }
            else
            {
                var info = dividendLview.HitTest(e.X, e.Y);
                var col = info.Item.SubItems.IndexOf(info.SubItem);
                
                var runnerObj = info.Item.Tag as Runner;
                int horse = runnerObj.Index;
                var value = dividendLview.Columns[col].Text;
                if(col==0)
                {
                    dividendLview.Items[horse - 1].Checked = !dividendLview.Items[horse - 1].Checked;
                }
                else if (value == "Bet")
                {
                    betting_ary.Add(runnerObj);
                    if (bet_ary)
                        betaryTimer.Start();
                }
                else if (value == "Eat")
                {
                   // timer1.Stop();
                    eatting_ary.Add(new KeyValuePair<Runner, List<Presetting>>(runnerObj, preeatslist));

                    //if (eat_ary)
                    //    eataryTimer.Start();
                }
                else if (value == "Eat1")
                {
                   // timer1.Stop();
                    eatting_ary.Add(new KeyValuePair<Runner, List<Presetting>>(runnerObj, preeats1list));
                    //if (eat_ary)
                    //    eataryTimer.Start();
                }
                else if (value == "Eat2")
                {
                  //  timer1.Stop();
                    eatting_ary.Add(new KeyValuePair<Runner, List<Presetting>>(runnerObj, preeats2list));
                    //if (eat_ary)
                    //    eataryTimer.Start();
                }

                else if (value == "30%")
                {

                    string bet_file = CreateBetFile(0.3, horse);
                    SubmitPGIDividend(1, bet_file);
                }
                else if (value == "70%")
                {
                    string bet_file = CreateBetFile(0.7, horse);
                    SubmitPGIDividend(2, bet_file);
     
                }
                else if (value == "PG")
                {
                    string bet_file = CreateBetFile(1, horse);
                    SubmitPGIDividend(0, bet_file);
                }
                else if (value == "DELETE")
                {
                    DeleteTicket(horse);
                //    Application.DoEvents();
                    //Thread.Sleep(500);
                    DeleteTicket(horse);
                  //  Application.DoEvents();
                }
            }
        }

        private async void InputBrowserValueAsync(string inputName,string inputValue)
        {
            //await webView21.ExecuteScriptAsync($@"
            //               document.getElementById('newEAT').getElementsByName('{inputName}')[0].value = '{inputValue}'");
            //        await webView21.ExecuteScriptAsync($@"
            //(function() {{
            //    var el = document.getElementById('newEAT');
            //    if (el) {{
            //        var input = el.getElementsByName('{inputName}')[0];
            //        if (input) {{
            //            input.value = '{inputValue.Replace("'", "\\'")}';
            //        }}
            //    }}
            //}})();");
            string query = string.Format(@"
                        (function() {{
                            var form = document.getElementById('newEAT');
                            if (form) {{
                                var btn = form.querySelector('input[name=""{0}""]');
                                if (btn) {{
                                    btn.value = '{1}';
                                }}
                            }}
                        }})();", inputName, inputValue.Replace("'", "\\'"));
            await webView21.ExecuteScriptAsync(query);
            //Thread.Sleep(500);
        }
        private async void InputBrowserBetValueAsync(string inputName, string inputValue)
        {
            string query = string.Format(@"
                        (function() {{
                            var form = document.getElementById('newBET');
                            if (form) {{
                                var btn = form.querySelector('input[name=""{0}""]');
                                if (btn) {{
                                    btn.value = '{1}';
                                }}
                            }}
                        }})();", inputName, inputValue.Replace("'", "\\'"));
            await webView21.ExecuteScriptAsync(query);
           // Thread.Sleep(500);
        }
        private string getRaceDetails(string mStrWebResponse, string currRC)
        {
            int start = mStrWebResponse.IndexOf(currRC);

            if (start > 0)
            {
                start = start + currRC.Length;
                int end = mStrWebResponse.IndexOf("\";", start);

                if (end > start)
                {
                    var CurrentRace = mStrWebResponse.Substring(start, end - start);
                    CurrentRace = CurrentRace.Replace("\"", string.Empty).Trim();
                    return CurrentRace;
                }
            }
            return null;
        }

        private string GetRandom()
        {
            Random random = new Random();
            double mantissa = (random.NextDouble() * 2.0) - 1.0;
            double exponent = Math.Pow(2.0, random.Next(0, 1));
            return (Math.Abs((float)(mantissa * exponent)).ToString().Trim());
        }
        private async Task PreEatSubmitNew(int v, double win, double plc, List<Presetting> presettings)
        {
  
            //https://www.citibet.com/erequest?t=frm&race=6&horse=3&win=1&place=1&amount=3.9&l_win=55&l_place=15&race_type=48A&race_date=20-07-2025&wptck=1&show=6&post=1&rd=0.5245571750167994
            // TimeSpan ts = new TimeSpan(0, 0, 0, 0, Settings.Default.EatOrderDelayMS);

            foreach (var prebet in presettings)
            {

                if (win >= double.Parse(prebet.min) && win < double.Parse(prebet.max))
                {

                    TimeSpan ts1 = new TimeSpan(0, 0, 0, 0, Settings.Default.EatOrderDelayMS);
                    var max = Math.Floor((int.Parse(prebet.win) / 100 + 1) * win * 5) + 1;
                    var min = Math.Floor((int.Parse(prebet.plc) / 100 + 1) * plc * 5) + 1;

                    BetValue betValue = new BetValue();
                    betValue.horse = v.ToString();
                   // betValue.win = prebet.tickets;
                    betValue.price = prebet.price;

                    if (prebet.win.Trim() == "0")
                        betValue.win = "0";
                    else
                        betValue.win = prebet.tickets;

                    if (int.Parse(prebet.plc) == 0)
                        betValue.plc = "0";
                    else
                        betValue.plc = prebet.tickets;

                    if (int.Parse(prebet.win) == 0 || int.Parse(prebet.win) == 120 || int.Parse(prebet.win) == 150 || int.Parse(prebet.win) == 55 || int.Parse(prebet.win) == 300)
                        betValue.w_lmt = prebet.win;
                    else
                        betValue.w_lmt = max.ToString();

                    if (int.Parse(prebet.plc) == 0 || int.Parse(prebet.plc) == 50 || int.Parse(prebet.plc) == 100 || int.Parse(prebet.plc) == 15 || int.Parse(prebet.plc) == 30)
                        betValue.p_lmt = prebet.plc;
                    else
                        betValue.p_lmt = min.ToString();

                    Thread.Sleep(ts1);
                    await getRaceInfoAndBetorEat(betValue, true);
                  
                    
                }
            }

        }

        private async void PreEatSubmit(int v, double win, double plc, List<Presetting> presettings)
        {
            source = await GetPageSourceAsync();
            var doc = new HtmlDocument();
            doc.LoadHtml(source);

            var bet = doc.GetElementbyId("newEAT");
            HtmlNode runner_tag = null;
            HtmlNode win_tag = null;
            HtmlNode plc_tag = null;
            HtmlNode price_tag = null;
            HtmlNode w_limit_tag = null;
            HtmlNode p_limit_tag = null;

            HtmlNode runner_tag1 = null;
            HtmlNode win_tag1 = null;
            HtmlNode plc_tag1 = null;
            HtmlNode price_tag1 = null;
            HtmlNode w_limit_tag1 = null;
            HtmlNode p_limit_tag1 = null;

            HtmlNode order_tag = null;
            HtmlNode reset_tag = null;

            var bets = bet.SelectNodes(".//input");
            foreach (HtmlNode item in bets)
            {
                switch (item.Attributes["name"].Value)
                {
                    case "Horse":
                        runner_tag = item;
                        break;
                    case "Win":
                        win_tag = item;
                        break;
                    case "Place":
                        plc_tag = item;
                        break;
                    case "Price":
                        price_tag = item;
                        break;
                    case "W_Lmt":
                        w_limit_tag = item;
                        break;
                    case "P_Lmt":
                        p_limit_tag = item;
                        break;
                    case "Horse2":
                        runner_tag1 = item;
                        break;
                    case "Win2":
                        win_tag1 = item;
                        break;
                    case "Place2":
                        plc_tag1 = item;
                        break;
                    case "Price2":
                        price_tag1 = item;
                        break;
                    case "W_Lmt2":
                        w_limit_tag1 = item;
                        break;
                    case "P_Lmt2":
                        p_limit_tag1 = item;
                        break;
                    case "Order":
                        order_tag = item;
                        break;
                    case "Clear":
                        reset_tag = item;
                        break;
                }

            }

            int index = 0;
           // TimeSpan ts = new TimeSpan(0, 0, 0, 0, Settings.Default.EatOrderDelayMS);

            foreach (var prebet in presettings)
            {
             
                if (win >= double.Parse(prebet.min) && win < double.Parse(prebet.max))
                {

                    TimeSpan ts1 = new TimeSpan(0, 0, 0, 0, 100);
                    var max = Math.Floor((int.Parse(prebet.win) / 100 + 1) * win * 5) + 1;
                    var min = Math.Floor((int.Parse(prebet.plc) / 100 + 1) * plc * 5) + 1;

                    if (index % 2 == 0)
                    {

                        InputBrowserValueAsync("Horse", v.ToString());
                        // runner_tag.SetAttributeValue("value", v.ToString());
                        Thread.Sleep(ts1);
                        if (prebet.win.Trim() == "0")
                             InputBrowserValueAsync("Win", "0");
                        //win_tag.SetAttributeValue("value", "0");
                        else
                             InputBrowserValueAsync("Win", prebet.tickets);
                        // win_tag.SetAttributeValue("value", prebet.tickets);
                        Thread.Sleep(ts1);
                        if (int.Parse(prebet.plc) == 0)
                            //plc_tag.SetAttributeValue("value", "0");
                             InputBrowserValueAsync("Place", "0");
                        else
                             InputBrowserValueAsync("Place", prebet.tickets);
                        //plc_tag.SetAttributeValue("value", prebet.tickets);
                        Thread.Sleep(ts1);
                         InputBrowserValueAsync("Price", prebet.price);
                        // price_tag.SetAttributeValue("value", prebet.price);
                        Thread.Sleep(ts1);
                        if (int.Parse(prebet.win) == 0 || int.Parse(prebet.win) == 120 || int.Parse(prebet.win) == 150 || int.Parse(prebet.win) == 55 || int.Parse(prebet.win) == 300)
                            // w_limit_tag.SetAttributeValue("value", prebet.win);
                             InputBrowserValueAsync("W_Lmt", prebet.win);
                        else
                             InputBrowserValueAsync("W_Lmt", max.ToString());
                        //w_limit_tag.SetAttributeValue("value", max.ToString());
                        Thread.Sleep(ts1);
                        if (int.Parse(prebet.plc) == 0 || int.Parse(prebet.plc) == 50 || int.Parse(prebet.plc) == 100 || int.Parse(prebet.plc) == 15 || int.Parse(prebet.plc) == 30)
                            // p_limit_tag.SetAttributeValue("value", prebet.plc);
                             InputBrowserValueAsync("P_Lmt", prebet.plc);
                        else
                             InputBrowserValueAsync("P_Lmt", min.ToString());
                        // p_limit_tag.SetAttributeValue("value", min.ToString());
                        Thread.Sleep(ts1);
                    }
                    else
                    {
                        //runner_tag1.SetAttributeValue("value", v.ToString());
                        InputBrowserValueAsync("Horse2", v.ToString());
                        Thread.Sleep(ts1);
                        if (prebet.win.Trim() == "0")
                            // win_tag1.SetAttributeValue("value", "0");
                             InputBrowserValueAsync("Win2", "0");
                        else
                            //win_tag1.SetAttributeValue("value", prebet.tickets);
                             InputBrowserValueAsync("Win2", prebet.tickets);
                        Thread.Sleep(ts1);
                        if (int.Parse(prebet.plc) == 0)
                             InputBrowserValueAsync("Place2", "0");
                          //  plc_tag1.SetAttributeValue("value", "0");
                        else
                             InputBrowserValueAsync("Place2", prebet.tickets);
                        // plc_tag1.SetAttributeValue("value", prebet.tickets);
                        Thread.Sleep(ts1);
                         InputBrowserValueAsync("Price2", prebet.price);
                        //price_tag1.SetAttributeValue("value", prebet.price);
                        Thread.Sleep(ts1);
                        if (int.Parse(prebet.win) == 0 || int.Parse(prebet.win) == 120 || int.Parse(prebet.win) == 150 || int.Parse(prebet.win) == 55 || int.Parse(prebet.win) == 300)
                            // w_limit_tag1.SetAttributeValue("value", prebet.win);
                             InputBrowserValueAsync("W_Lmt2", prebet.win);
                        else
                             InputBrowserValueAsync("W_Lmt2", prebet.max);
                        // w_limit_tag1.SetAttributeValue("value", max.ToString());
                        Thread.Sleep(ts1);
                        if (int.Parse(prebet.plc) == 0 || int.Parse(prebet.plc) == 50 || int.Parse(prebet.plc) == 100 || int.Parse(prebet.plc) == 15 || int.Parse(prebet.plc) == 30)
                            // p_limit_tag1.SetAttributeValue("value", prebet.plc);
                             InputBrowserValueAsync("P_Lmt2", prebet.plc);
                        else
                             InputBrowserValueAsync("P_Lmt2", min.ToString());
                        //p_limit_tag1.SetAttributeValue("value", min.ToString());
                        Thread.Sleep(ts1);
                    }


                    if (index == presettings.Count - 1 || index % 2 == 1)
                    {

                        //Thread.Sleep(1000);
                        //DateTime startTime = DateTime.Now;
                        //    bool clicked = false;
                        //while (clicked != true && DateTime.Now.Subtract(startTime).TotalSeconds < 30)
                        //{

                        //string orderTagValue = await webView21.ExecuteScriptAsync(@"
                        //            (function() {
                        //                var form = document.getElementById('newEAT');
                        //                if (form) {
                        //                    var btn = form.querySelector('input[name=Order]');
                        //                    if (btn) {
                        //                        return btn.getAttribute('value');
                        //                    }
                        //                }
                        //                return null;
                        //            })();
                        //        ");

                        ////  if (order_tag.Attributes["value"].Value == "Submit")
                        //if (orderTagValue == "\"Submit\"")
                        //{
                  
                                await webView21.ExecuteScriptAsync(@"
                                       
                                            var form = document.getElementById('newEAT');
                                            if (form) {
                                                var btn = form.querySelector('input[type=submit][name=Order]');
                                                if (btn) {
                                                    btn.click();
                                                }
                                            };
                                        
                                    ");
                            //    break;
                            //}
                           // Thread.Sleep(1000);
                        
                        


                        //await webView21.ExecuteScriptAsync(@"
                        //                (function() {
                        //                    var checkAndClick = setInterval(function() {
                        //                        var form = document.getElementById('newEAT');
                        //                        if (form) {
                        //                            var btn = form.querySelector('input[type=submit][name=Order]');
                        //                            if (btn && !btn.disabled) {
                        //                                btn.click();
                        //                                clearInterval(checkAndClick);
                        //                            }
                        //                        }
                        //                    }, 500); // Check every 100ms
                        //                })();
                        //            ");

                        //TimeSpan ts = new TimeSpan(0, 0, 0, 0, Settings.Default.EatOrderDelayMS);
                        Thread.Sleep(1000);
                               
                                //await Task.Delay(1000);
                            //    clicked = true;
                            //    break;
                            //}
                            //else
                            //    //await Task.Delay(1000);
                            //    Thread.Sleep(1000);

                        //}

                        //  Application.DoEvents();
                       // InputBrowserValueAsync("Horse", "");
                       // InputBrowserValueAsync("Win", "");
                       // InputBrowserValueAsync("Place", "");
                       // InputBrowserValueAsync("Price", "");
                       // //InputBrowserValueAsync("W_Lmt", "");
                       // //InputBrowserValueAsync("P_Lmt", "");

                       //InputBrowserValueAsync("Horse2", "");
                       //InputBrowserValueAsync("Win2", "");
                       //InputBrowserValueAsync("Place2", "");
                       //InputBrowserValueAsync("Price2", "");
                        //InputBrowserValueAsync("W_Lmt2", "");
                        //InputBrowserValueAsync("P_Lmt2", "");            

                    }
                    index++;
                }
            }

        }

        int sort_win = 0;
        List<Transaction> match_t = new List<Transaction>();
        List<Transaction> unmatch_t = new List<Transaction>();
        bool set_first_price = true;
        double[] first_price;


 
        private async void CBRunnerInfo()
        {

            try
            {
                source = await GetPageSourceAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(source);

                var tables = doc.DocumentNode.SelectNodes("//table");
                if (tables == null)
                {
                    return;
                }
                HtmlNode horse_tb = null;
                foreach (HtmlNode table in tables)
                {
                    if (table.Attributes["class"] == null)
                    {
                        continue;
                    }
                    if (table.Attributes["class"].Value.Contains("horse_information"))
                    {
                        horse_tb = table;
                        //Console.WriteLine(horse_tb.InnerText);
                        break;
                    }
                }

                if (horse_tb != null)
                {

                    var dds = horse_tb.SelectNodes(".//p");
                    List<HtmlNode> hs_names_e = new List<HtmlNode>();
                    foreach (var dd in dds)
                    {
                        if (dd.Attributes["class"] == null)
                            continue;
                        if (dd.Attributes["class"].Value.Contains("hs_name"))
                            hs_names_e.Add(dd);
                    }

                    int hs_count = hs_names_e.Count;

                    int I = 0;
                    runners.Clear();

                    double[,] win_place = await DevidendInfo();

                    foreach (HtmlNode item in hs_names_e)
                    {

                        var runner = new Runner();
                        runner.Index = I + 1;
                        runner.Horse_name = WebUtility.HtmlDecode(item.InnerText);

                        if (win_place != null && win_place.Length > 0)
                        {
                            try
                            {
                                runner.win = win_place[0, I];
                            }
                            catch (Exception ee)
                            {

                                Console.WriteLine(ee.ToString());
                                runner.win = 0;
                            }
                            try
                            {
                                runner.place = win_place[1, I];
                            }
                            catch (Exception ee)
                            {
                                runner.place = 0;
                                Console.WriteLine(ee.ToString());
                            }

                        }

                        runners.Add(runner);
                        I++;
                    }

                    if (set_first_price && runners.Count > 0)
                        first_price = new double[runners.Count];

                    if (sort_win > 0)
                        runners = runners.OrderBy(s => s.win).ToList();
                    else if (sort_win < 0)
                        runners = runners.OrderByDescending(s => s.win).ToList();

                    if (sort_plc > 0)
                        runners = runners.OrderBy(s => s.place).ToList();
                    else if (sort_plc < 0)
                        runners = runners.OrderByDescending(s => s.place).ToList();

        
                    UpdateRunnerList();
                }

                //match info 

                //string src = string.Empty;

                List<Transaction> match_t = new List<Transaction>();
                List<Transaction> unmatch_t = new List<Transaction>();

                var iframe = await GetIframeSource();
                var doc2 = new HtmlDocument();
                doc2.LoadHtml(iframe);

                if (iframe == "")
                {
                    return;
                }
                //var iframe = webBrowser1.Document.Window.Frames["frmTRANS"];
                var trs = doc2.GetElementbyId("TRANS_DATA").SelectNodes(".//tr");

                //var transData22 = doc.DocumentNode.SelectNodes("//div[@id='TRANS_DATA']");
                //HtmlNode node = doc2.DocumentNode.SelectSingleNode("//pre[@ id='TRANS_DATA']");

                int match_id = 0;
                int match_count = matchLView.Items.Count;
                int unmatch_id = 0;
                int unmatch_count = unmatchLView.Items.Count;
                int j = 0;

                if (trs != null)
                {


                    foreach (HtmlNode tr in trs)
                    {

                        if (tr.SelectNodes(".//td").Count == 7)
                        {

                            var tds = tr.SelectNodes(".//td");

                            Transaction transaction = new Transaction();
                            transaction.race = int.Parse(tds[0].InnerText);
                            transaction.runner = int.Parse(tds[1].InnerText);
                            transaction.win = double.Parse(tds[2].InnerText);
                            transaction.plc = double.Parse(tds[3].InnerText);
                            transaction.transaction = double.Parse(tds[4].InnerText);
                            transaction.limit = tds[5].InnerText;


                            if (tr.Attributes["class"].Value == "xbs" || tr.Attributes["class"].Value == "xes")
                            {

                                if (match_count > match_id)
                                {
                                    if (matchLView.Items[match_id].SubItems[0].Text != transaction.race.ToString())
                                        matchLView.Items[match_id].SubItems[0].Text = transaction.race.ToString();

                                    if (matchLView.Items[match_id].SubItems[1].Text != transaction.runner.ToString())
                                        matchLView.Items[match_id].SubItems[1].Text = transaction.runner.ToString();

                                    if (matchLView.Items[match_id].SubItems[2].Text != transaction.win.ToString())
                                        matchLView.Items[match_id].SubItems[2].Text = transaction.win.ToString();

                                    if (matchLView.Items[match_id].SubItems[3].Text != transaction.plc.ToString())
                                        matchLView.Items[match_id].SubItems[3].Text = transaction.plc.ToString();

                                    if (matchLView.Items[match_id].SubItems[4].Text != transaction.transaction.ToString())
                                        matchLView.Items[match_id].SubItems[4].Text = transaction.transaction.ToString();

                                    if (matchLView.Items[match_id].SubItems[5].Text != transaction.limit)
                                        matchLView.Items[match_id].SubItems[5].Text = transaction.limit;

                                }
                                else
                                {
                                    ListViewItem item1 = new ListViewItem(new[] { transaction.race.ToString(), transaction.runner.ToString(), transaction.win.ToString(), transaction.plc.ToString(), transaction.transaction.ToString(), transaction.limit });
                                    matchLView.Items.Add(item1);
                                }

                                //set eat and bet color
                                if (tr.Attributes["class"].Value == "xbs")
                                {
                                    transaction.type = "xbs";
                                    matchLView.Items[match_id].ForeColor = Color.Green;
                                }
                                else if (tr.Attributes["class"].Value == "xes")
                                {
                                    transaction.type = "xes";
                                    matchLView.Items[match_id].ForeColor = Color.Orange;
                                }

                                if (match_t.Count > match_id)
                                    match_t[match_id] = transaction;
                                else
                                    match_t.Add(transaction);

                                match_id++;
                            }
                            else
                            {

                                if (unmatch_count > unmatch_id)
                                {
                                    if (unmatchLView.Items[unmatch_id].SubItems[0].Text != transaction.race.ToString())
                                        unmatchLView.Items[unmatch_id].SubItems[0].Text = transaction.race.ToString();

                                    if (unmatchLView.Items[unmatch_id].SubItems[1].Text != transaction.runner.ToString())
                                        unmatchLView.Items[unmatch_id].SubItems[1].Text = transaction.runner.ToString();

                                    if (unmatchLView.Items[unmatch_id].SubItems[2].Text != transaction.win.ToString())
                                        unmatchLView.Items[unmatch_id].SubItems[2].Text = transaction.win.ToString();

                                    if (unmatchLView.Items[unmatch_id].SubItems[3].Text != transaction.plc.ToString())
                                        unmatchLView.Items[unmatch_id].SubItems[3].Text = transaction.plc.ToString();

                                    if (unmatchLView.Items[unmatch_id].SubItems[4].Text != transaction.transaction.ToString())
                                        unmatchLView.Items[unmatch_id].SubItems[4].Text = transaction.transaction.ToString();

                                    if (unmatchLView.Items[unmatch_id].SubItems[5].Text != transaction.limit)
                                        unmatchLView.Items[unmatch_id].SubItems[5].Text = transaction.limit;

                                }
                                else
                                {
                                    ListViewItem item1 = new ListViewItem(new[] { transaction.race.ToString(), transaction.runner.ToString(), transaction.win.ToString(), transaction.plc.ToString(), transaction.transaction.ToString(), transaction.limit });
                                    unmatchLView.Items.Add(item1);
                                }
                                if (tds[6].SelectNodes("span")[0].Attributes["class"].Value == "del")
                                {
                                    transaction.type = "del";
                                    unmatchLView.Items[unmatch_id].ForeColor = Color.Green;
                                }
                                if (tds[6].SelectNodes("span")[0].Attributes["class"].Value == "del2")
                                {
                                    transaction.type = "del2";
                                    unmatchLView.Items[unmatch_id].ForeColor = Color.Orange;
                                }
                                if (unmatch_t.Count > unmatch_id)
                                    unmatch_t[unmatch_id] = transaction;
                                else
                                    unmatch_t.Add(transaction);

                                unmatch_id++;
                            }

                        }

                    }
                }

           

                this.match_t = match_t;
                this.unmatch_t = unmatch_t;
                for (int i = 0; i < runners.Count; i++)
                {
                    double mwin = 0;
                    double mplc = 0;
                    foreach (var item in match_t)
                    {
                        int runner = item.runner;
                        if (runner == i + 1)
                        {
                            if (item.type == "xbs")
                            {
                                mwin += item.win;
                                mplc += item.plc;
                            }
                            if (item.type == "xes")
                            {
                                mwin -= item.win;
                                mplc -= item.plc;
                            }
                        }
                    }

                    string match = "";
                    if (mwin > 0)
                        match += "+" + mwin;
                    else
                        match += mwin;
                    match += "/";

                    if (mplc > 0)
                        match += "+" + mplc;
                    else
                        match += mplc;

                    string unmatch = "";
                    double uwin = 0;
                    double uplc = 0;

                    foreach (var item in unmatch_t)
                    {
                        int runner = item.runner;
                        if (runner == i + 1)
                        {
                            if (item.type == "del")
                            {
                                uwin += item.win;
                                uplc += item.plc;
                            }
                            if (item.type == "del2")
                            {
                                uwin -= item.win;
                                uplc -= item.plc;
                            }
                        }
                    }

                    if (uwin > 0)
                        unmatch += "+" + uwin;
                    else
                        unmatch += uwin;

                    unmatch += "/";
                    if (uplc > 0)
                        unmatch += "+" + uplc;
                    else
                        unmatch += uplc;

                    int k = 0;
                    foreach (var item in runners)
                    {

                        if (item.Index == i + 1)
                        {
                            if (dividendLview.Items[k].SubItems[5].Text != match)
                                dividendLview.Items[k].SubItems[5].Text = match;

                            if (dividendLview.Items[k].SubItems[6].Text != unmatch)
                                dividendLview.Items[k].SubItems[6].Text = unmatch;
                        }
                        k++;
                    }


                }


               if (match_id < match_count)
                {
                    for (int i = match_id; i < match_count; i++)
                    {
                        matchLView.Items.RemoveAt(i);
                    }
                }
                if (unmatch_id < unmatch_count)
                {
                    for (int i = unmatch_id; i < unmatch_count; i++)
                    {
                        unmatchLView.Items.RemoveAt(i);
                    }
                }
            }
            catch (Exception e)
            {
            }

            if (dividendLview.Items.Count > 0)
                updatingRunnerInfo = true;

        }

        private void UpdateRunnerList()
        {

            int I = 0;

            foreach (var runner in runners)
            {
                double diff = (runner.win - first_price[runner.Index - 1]) * 100 / first_price[runner.Index - 1];
                string win_s = runner.win.ToString("0.00");
                string plc_s = runner.place.ToString("0.00");

                if (!updatingRunnerInfo)
                {
                    ListViewItem item1 = new ListViewItem(new[] { runner.GetRunnerInfo(), first_price[runner.Index - 1].ToString("0.00"), diff.ToString("0.00"), win_s, plc_s, "0/0", "0/0" });
                    item1.Tag = runner;

                    if (diff > 0)
                        item1.SubItems[2].ForeColor = Color.Red;
                    else
                        item1.SubItems[2].ForeColor = Color.LightGreen;

                    item1.SubItems.Add("Bet", Color.Black, Color.LightGreen, dividendLview.Font);
                    item1.SubItems.Add("E", Color.Black, Color.LemonChiffon, dividendLview.Font);
                    item1.SubItems.Add("E1", Color.Black, Color.LemonChiffon, dividendLview.Font);
                    item1.SubItems.Add("E2", Color.Black, Color.LemonChiffon, dividendLview.Font);
                    item1.SubItems.Add("30%", Color.Black, dividendLview.BackColor, dividendLview.Font);
                    item1.SubItems.Add("70%", Color.Black, dividendLview.BackColor, dividendLview.Font);
                    item1.SubItems.Add("PG", Color.Black, dividendLview.BackColor, dividendLview.Font);
                    item1.SubItems.Add("0.00/0.00", Color.Black, dividendLview.BackColor, dividendLview.Font);
                    item1.SubItems.Add("0.00/0.00", Color.Black, dividendLview.BackColor, dividendLview.Font);
                    item1.SubItems.Add("0.00/0.00", Color.Black, dividendLview.BackColor, dividendLview.Font);
                    item1.SubItems.Add("DEL", Color.Red, Color.LightCoral, dividendLview.Font);
                    item1.UseItemStyleForSubItems = false;
                    item1.Checked = true;

                    dividendLview.Items.Add(item1);

                
                }
                else
                {

                    try
                    {
                        dividendLview.Items[I].Tag = runner;

                        if (dividendLview.Items[I].SubItems[0].Text != runner.GetRunnerInfo())
                            dividendLview.Items[I].SubItems[0].Text = runner.GetRunnerInfo();

                        if (dividendLview.Items[I].SubItems[1].Text != first_price[runner.Index - 1].ToString("0.00"))
                            dividendLview.Items[I].SubItems[1].Text = first_price[runner.Index - 1].ToString("0.00");

                        if (dividendLview.Items[I].SubItems[2].Text != diff.ToString("0.00"))
                        {
                            if (diff > 0)
                                dividendLview.Items[I].SubItems[2].ForeColor = Color.Red;
                            else
                                dividendLview.Items[I].SubItems[2].ForeColor = Color.LightGreen;

                            dividendLview.Items[I].SubItems[2].Text = diff.ToString("0.00");
                        }
                        if (dividendLview.Items[I].SubItems[3].Text != win_s)
                            dividendLview.Items[I].SubItems[3].Text = win_s;

                        if (dividendLview.Items[I].SubItems[4].Text != plc_s)
                            dividendLview.Items[I].SubItems[4].Text = plc_s;

                    }
                    catch (Exception)
                    {

                    }

                }
                I++;
            }

        }

        private async Task<double[,]> DevidendInfo()
        {
            double[,] win_place = null;
            try
            {
                source = await GetPageSourceAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(source);

                var dividend_e = doc.GetElementbyId("tdat");
                if (dividend_e.InnerText.Length > 1)
                {
                    var wins_places_e = dividend_e.SelectNodes(".//div");

                    int index_run = wins_places_e.Count;
                    int j = 0;
                    double[] wins = new double[index_run];
                    double[] places = new double[index_run];
                    int[] indexs = new int[index_run];
                    int win_id = 0;
                    int place_id = 0;
                    int index_id = 0;
                    foreach (HtmlNode item in wins_places_e)
                    {

                        {
                            if (j % 3 == 0)
                            {
                                double value;
                                if (double.TryParse(item.InnerText, out value))
                                    wins[win_id] = value / 5;
                                else
                                    wins[win_id] = 0.0;            // No it's not.
                                win_id++;
                            }
                            else if (j % 3 == 2)
                            {
                                //   place_id = int.Parse(wins_places_e[j - 1].Text);
                                double value;
                                if (double.TryParse(item.InnerText, out value))
                                    places[place_id] = value / 5;
                                else
                                    places[place_id] = 0.0;
                                place_id++;// No it's not.
                            }
                            else if (j % 3 == 1)
                            {
                                int value;
                                if (int.TryParse(item.InnerText, out value))
                                    indexs[index_id] = value;
                                else
                                    indexs[index_id] = -1;            // No it's not.
                                index_id++;
                            }

                        }
                        j++;

                    }
                    int temp = 0;
                    double tem = 0.0;
                    for (j = 0; j < index_id; j++)
                    {

                        for (int k = j + 1; k < index_id; k++)
                        {
                            if (indexs[j] > indexs[k] && indexs[j] > -1)
                            {
                                temp = indexs[j];
                                indexs[j] = indexs[k];
                                indexs[k] = temp;

                                tem = wins[j];
                                wins[j] = wins[k];
                                wins[k] = tem;

                                tem = places[j];
                                places[j] = places[k];
                                places[k] = tem;
                            }
                        }

                    }
                    win_place = new double[2, index_id];
                    int kk = 0;
                    for (int i = 0; i < index_id; i++)
                    {
                        if (indexs[i] == -1) continue;
                        win_place[0, kk] = wins[i];
                        win_place[1, kk] = places[i];
                        kk++;
                    }
                }

            }
            catch (Exception)
            {
            }

            return win_place;
        }

        int sort_plc = 0;
        private void dividendLview_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == 3)
            {

                if (sort_win >= 0)
                    sort_win = -1;
                else if (sort_win < 0)
                    sort_win = 1;

                sort_plc = 0;

            }
            if (e.Column == 4)
            {

                if (sort_plc >= 0)
                    sort_plc = -1;
                else if (sort_plc < 0)
                    sort_plc = 1;

                sort_win = 0;
            }
            for (int i = 0; i < dividendLview.Items.Count; i++)
            {
                dividendLview.Items[i].Checked = true;
            }
        }

        private async Task<string> GetIframeSource() {

            string iframeHtml = await webView21.ExecuteScriptAsync(@"
                (function() {
                    let frame = window.frames['frmTRANS'];
                    if (frame && frame.document && frame.document.documentElement) {
                        return frame.document.documentElement.outerHTML;
                    }
                    return '';
                })();
            ");
            iframeHtml = JsonConvert.DeserializeObject<string>(iframeHtml);
            return iframeHtml;
        }

        //delete eat 
        private async void DeleteAll(bool eat, bool bet)
        {
            try
            {
                var iframe = await GetIframeSource();
                var doc = new HtmlDocument();
                doc.LoadHtml(iframe);
                //var iframe = webBrowser1.Document.Window.Frames["frmTRANS"];
                var trs = doc.GetElementbyId("TRANS_DATA").SelectNodes(".//tr");

                if (trs == null)
                    return;
     
                foreach (HtmlNode tr in trs)
                {
                    if (tr.Attributes["class"] == null)
                    {
                        continue;
                    }
                    if (bet && tr.Attributes["class"].Value == "xb" && tr.InnerText.Contains("DelAll"))
                    {
                        //var span = tr.SelectSingleNode(".//span");
                        //span.InvokeMember("onclick");
   
                        string result = await webView21.ExecuteScriptAsync(@"
                                (function() {
                                    let frame = window.frames['frmTRANS'];
                                    if (frame) {
                                        let el = frame.document.querySelector('tr.xb span.del');
                                        if (el) {
                                            el.click();
                                            return 'clicked';
                                        }
                                    }
                                    return 'not clicked';
                                })();
                                ");

                    }
                    if (eat && tr.Attributes["class"].Value == "xe" && tr.InnerText.Contains("DelAll"))
                    {
                        // var span = tr.SelectSingleNode(".//span");
                        //span.InvokeMember("onclick");
                        string result = await webView21.ExecuteScriptAsync(@"
                                (function() {
                                    let frame = window.frames['frmTRANS'];
                                    if (frame) {
                                        let el = frame.document.querySelector('tr.xe span.del2');
                                        if (el) {
                                            el.click();
                                            return 'clicked';
                                        }
                                    }
                                    return 'not clicked';
                                })();
                                ");
                    }
                }
                //Application.DoEvents();
            }
            catch (Exception)
            {

            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            foreach (ListViewItem item in dividendLview.Items)
            {
                var runner = item.Tag as Runner;

                if (item.Checked)
                {
                    DeleteTicket(runner.Index);
                }
            }
        }

        private async void DeleteTicket(int del_runner)
        {
           // int count = 0;
            try
            {
                var iframe = await GetIframeSource();
                var doc = new HtmlDocument();
                doc.LoadHtml(iframe);
                //var iframe = webBrowser1.Document.Window.Frames["frmTRANS"];
                var trs = doc.GetElementbyId("TRANS_DATA").SelectNodes(".//tr");
                if (trs == null)
                    return;
                List<HtmlNode> dels = new List<HtmlNode>();
                foreach (HtmlNode tr in trs)
                {

                    if (tr.SelectNodes(".//td").Count == 7)
                    {
                        var tds = tr.SelectNodes(".//td");

                        try
                        {
                            var span = tr.SelectSingleNode(".//span");
                            if (span != null  && span.InnerText.Contains("Del"))
                            {
                                var runner = int.Parse(tds[1].InnerText);

                                if (runner == del_runner)
                                {
                                    string onclickValue = tr.GetAttributeValue("onclick", "");
                                    // count++;
                                    await webView21.ExecuteScriptAsync(onclickValue);
                                    //   tr.InvokeMember("onclick");
                                    dels.Add(tr);
                                }
                            }

                        }
                        catch { }

                    }
                }

                for (int i = dels.Count - 1; i >= 0; i--)
                {
                    var tr = dels[i];
                    string onclickValue = tr.GetAttributeValue("onclick", "");
                    // count++;
              //      await webView21.ExecuteScriptAsync(onclickValue);
                    //tr.InvokeMember("onclick");
                    //tr.Style = "visibility:hidden;";
                    Thread.Sleep(100);
                }




            }
            catch (Exception)
            {

            }
           // return count;
        }
        //delete bet 
        static ServiceClient.ServiceClient service = new ServiceClient.ServiceClient();
        private void button3_Click_1(object sender, EventArgs e)
        {
            DeleteAll(false, true);
        }

        //delete all 
        private void button4_Click(object sender, EventArgs e)
        {
            DeleteAll(true, true);
        }


        private void LoadPresettingSub(List<Presetting> prelist, string filename)
        {
            prelist.Clear();
            using (StreamReader readtext = new StreamReader(filename))
            {
                string readMeText = null;
                while ((readMeText = readtext.ReadLine()) != null)
                {

                    string[] prebets = readMeText.Split('\t');
                    string action = prebets[0];
                    string win = prebets[1];
                    string plc = prebets[2];
                    string tickets = prebets[3];
                    string price = prebets[4];
                    string min = prebets[5];
                    string max = prebets[6];
                    if (action == "check")
                    {
                        Presetting presetting = new Presetting();
                        presetting.win = win;
                        presetting.plc = plc;
                        presetting.tickets = tickets;
                        presetting.price = price;
                        presetting.min = min;
                        presetting.max = max;

                        prelist.Add(presetting);
                    }
                }
            }
        }

        public void Presetting()
        {

            using (StreamReader readtext = new StreamReader(path + "\\auto_times.txt"))
            {
                string readMeText = null;
                int k = 0;
                while ((readMeText = readtext.ReadLine()) != null)
                {
                    if (k == 0)
                        bet_times = int.Parse(readMeText);

                    if (k == 1)
                    {
                        eat_times = int.Parse(readMeText);
                        break;
                    }
                    k++;
                }
            }

            LoadPresettingSub(prebetslist, path + "\\prebet.txt");
            LoadPresettingSub(preeatslist, path + "\\preeat.txt");
            LoadPresettingSub(preeats1list, path + "\\preeat1.txt");
            LoadPresettingSub(preeats2list, path + "\\preeat2.txt");
            LoadPresettingSub(preautobetslist, path + "\\preautobet.txt");
            LoadPresettingSub(preautoeatslist, path + "\\preautoeat.txt");
            string text = File.ReadAllText(path + "\\pgi_max_amount.txt");
            bool res = Int32.TryParse(text, out pgi_max_amount);

            string order_dealy = File.ReadAllText(path + "\\order_delay.txt");
            Settings.Default.EatOrderDelayMS = Convert.ToInt32(order_dealy);

        }

        public int bet_times = 1;
        public int eat_times = 1;

        private async Task<bool> getRaceInfoAndBetorEat(BetValue b, bool isEat)
        {
            source = await GetPageSourceAsync();
            string url = "";
            string rc = getRaceDetails(source, "PageConfig.currRC=");
            string rt = getRaceDetails(source, "PageConfig.race_type =");
            string rd = getRaceDetails(source, "PageConfig.race_date =");

     
            var cookieManager = webView21.CoreWebView2.CookieManager;
            var cookies = await cookieManager.GetCookiesAsync(null);
            var cookieContainer = new CookieContainer();
            foreach (var cookie in cookies)
            {
                cookieContainer.Add(new System.Net.Cookie(cookie.Name, cookie.Value, cookie.Path, cookie.Domain));
            }

            var handler = new HttpClientHandler
            {
                CookieContainer = cookieContainer,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            if (isEat)
            {
                url = $"https://www.citibet.com/erequest?t=frm&race={rc}&horse={b.horse}&win={b.win}&place={b.plc}&amount={b.price}&l_win={b.w_lmt}&l_place={b.p_lmt}&race_type={rt}&race_date={rd}&wptck=1&show={rc}&post=1&rd=" + GetRandom();
            }
            else
            {
                url = $"https://www.citibet.com/brequest?t=frm&race={rc}&horse={b.horse}&win={b.win}&place={b.plc}&amount={b.price}&l_win={b.w_lmt}&l_place={b.p_lmt}&race_type={rt}&race_date={rd}&wptck=1&show={rc}&post=1&rd=" + GetRandom();
            }

            using (var client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/138.0.0.0 Safari/537.36 Edg/138.0.0.0");
                client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
                client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
                client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br, zstd");
                var response = await client.GetAsync(url);
                string mStrWebResponse = await response.Content.ReadAsStringAsync();



                if (mStrWebResponse.Contains(EAT_OK) || mStrWebResponse.Contains(EAT_OK2) || mStrWebResponse.Contains(EAT_OK3))
                {
                    string eatPlaced = string.Format("PlaceEat, Horse: {0} {1} {2}/{3} @ {4} {5}/{6}",
                       rc +" - "+ b.horse,
                       rt,
                       b.win,
                       b.plc,
                       b.price,
                       b.w_lmt,
                       b.p_lmt);
                    using (TextWriter tw= new StreamWriter(path + "\\Log.txt", true))
                    {
                        tw.WriteLine(" Time: " + DateTime.Now.ToString() +" : " +eatPlaced);
                    }
                    return true;
                }
                else if(mStrWebResponse.Contains(BET_OK) || mStrWebResponse.Contains(BET_OK2) || mStrWebResponse.Contains(BET_OK3))
                {
                    string betPlaced = string.Format("PlaceBet, Horse: {0} {1} {2}/{3} @ {4} {5}/{6}",
                      rc + " - " + b.horse,
                      rt,
                      b.win,
                      b.plc,
                      b.price,
                      b.w_lmt,
                      b.p_lmt);
                    using (TextWriter tw = new StreamWriter(path + "\\Log.txt", true))
                    {
                        tw.WriteLine(" Time: " + DateTime.Now.ToString() + " : " + betPlaced);
                    }
                    return true;
                }
                else
                {
                   var mDoc = new HtmlDocument();
                    mDoc.LoadHtml(mStrWebResponse);
                    var errorMessage = mDoc.DocumentNode.InnerHtml;
                    string errror = filterResult(errorMessage);

                    string errorPlaced = string.Format("{7}, Horse: {0} {1} {2}/{3} @ {4} {5}/{6}",
                    rc + " - " + b.horse,
                    rt,
                    b.win,
                    b.plc,
                    b.price,
                    b.w_lmt,
                    b.p_lmt, errror);
                    using (TextWriter tw = new StreamWriter(path + "\\Log.txt", true))
                    {
                        tw.WriteLine(" Time: " + DateTime.Now.ToString() + " : " + errorPlaced);
                    }
                    return false;
                }
            }
        }

        private string filterResult(string str)
        {
            if (str.Contains(","))
            {
                var mm = str.Split(',');
                return mm[1].Replace("@", "").Replace("'", "").Replace(");</script>", "");
            }
            return str;
        }
        private async Task PreBetSubmitNew(int v, double win, double plc, List<Presetting> presettings)
        {
            if (betting_ary.Count > 0)
                betting_ary.RemoveAt(0);

            foreach (var prebet in presettings)
            {
                if (win >= double.Parse(prebet.min) && win < double.Parse(prebet.max))
                { 
                    TimeSpan ts1 = new TimeSpan(0, 0, 0, 0, Settings.Default.EatOrderDelayMS);
                    var max = Math.Floor((int.Parse(prebet.win) / 100 + 1) * win * 5) + 1;
                    var min = Math.Floor((int.Parse(prebet.plc) / 100 + 1) * plc * 5) + 1;

                    BetValue betValue = new BetValue();
                    betValue.horse = v.ToString();
                    betValue.win= prebet.tickets;
                    betValue.price = prebet.price;

                    if (int.Parse(prebet.plc) == 0)
                        betValue.plc = "0";
                    else
                        betValue.plc = prebet.tickets;

                    if (int.Parse(prebet.win) == 120 || int.Parse(prebet.win) == 150)
                        betValue.w_lmt = prebet.win;
                    else
                        betValue.w_lmt = max.ToString();

                    if (int.Parse(prebet.plc) == 50 || int.Parse(prebet.plc) == 30)
                        betValue.p_lmt = prebet.plc;
                    else
                        betValue.p_lmt = min.ToString();

                     Thread.Sleep(ts1);
                     await getRaceInfoAndBetorEat(betValue,false);
                    //Thread.Sleep(ts1);
                }
            }
        }
        private async void PreBetSubmit(int v, double win, double plc, List<Presetting> presettings)
        {
            if (betting_ary.Count > 0)
                betting_ary.RemoveAt(0);

            source = await GetPageSourceAsync();
            var doc = new HtmlDocument();
            doc.LoadHtml(source);

            var bet = doc.GetElementbyId("newBET");

           // var bet = webBrowser1.Document.GetElementById("newBET");
            HtmlNode runner_tag = null;
            HtmlNode win_tag = null;
            HtmlNode plc_tag = null;
            HtmlNode price_tag = null;
            HtmlNode w_limit_tag = null;
            HtmlNode p_limit_tag = null;

            HtmlNode runner_tag1 = null;
            HtmlNode win_tag1 = null;
            HtmlNode plc_tag1 = null;
            HtmlNode price_tag1 = null;
            HtmlNode w_limit_tag1 = null;
            HtmlNode p_limit_tag1 = null;

            HtmlNode order_tag = null;
            HtmlNode reset_tag = null;

            var bets = bet.SelectNodes(".//input");
            foreach (HtmlNode item in bets)
            {
                switch (item.Attributes["name"].Value)
                {
                    case "Horse":
                        runner_tag = item;
                        break;
                    case "Win":
                        win_tag = item;
                        break;
                    case "Place":
                        plc_tag = item;
                        break;
                    case "Price":
                        price_tag = item;
                        break;
                    case "W_Lmt":
                        w_limit_tag = item;
                        break;
                    case "P_Lmt":
                        p_limit_tag = item;
                        break;
                    case "Horse2":
                        runner_tag1 = item;
                        break;
                    case "Win2":
                        win_tag1 = item;
                        break;
                    case "Place2":
                        plc_tag1 = item;
                        break;
                    case "Price2":
                        price_tag1 = item;
                        break;
                    case "W_Lmt2":
                        w_limit_tag1 = item;
                        break;
                    case "P_Lmt2":
                        p_limit_tag1 = item;
                        break;
                    case "Order":
                        order_tag = item;
                        break;
                    case "Clear":
                        reset_tag = item;
                        break;
                }

            }

            int index = 0;
       

            foreach (var prebet in presettings)
            {
                if (win >= double.Parse(prebet.min) && win < double.Parse(prebet.max))
                {
                    var max = Math.Floor((int.Parse(prebet.win) / 100 + 1) * win * 5) + 1;
                    var min = Math.Floor((int.Parse(prebet.plc) / 100 + 1) * plc * 5) + 1;

                    if (index % 2 == 0)
                    {
                        InputBrowserBetValueAsync("Horse", v.ToString());

                        InputBrowserBetValueAsync("Win", prebet.tickets);
                       // win_tag.SetAttribute("value", prebet.tickets);

                        if (int.Parse(prebet.plc) == 0)
                            //plc_tag.SetAttribute("value", "0");
                            InputBrowserBetValueAsync("Place", "0");
                        else
                            InputBrowserBetValueAsync("Place", prebet.tickets);
                       // plc_tag.SetAttribute("value", prebet.tickets);

                       // price_tag.SetAttribute("value", prebet.price);
                        InputBrowserBetValueAsync("Price", prebet.price);

                        if (int.Parse(prebet.win) == 120 || int.Parse(prebet.win) == 150)
                           // w_limit_tag.SetAttribute("value", prebet.win);
                            InputBrowserBetValueAsync("W_Lmt", prebet.win);
                        else
                            InputBrowserBetValueAsync("W_Lmt", max.ToString());
                        // w_limit_tag.SetAttribute("value", max.ToString());

                        if (int.Parse(prebet.plc) == 50 || int.Parse(prebet.plc) == 30)
                            //p_limit_tag.SetAttribute("value", prebet.plc);
                            InputBrowserBetValueAsync("P_Lmt", prebet.plc);
                        else
                            InputBrowserBetValueAsync("P_Lmt", min.ToString());
                        //p_limit_tag.SetAttribute("value", min.ToString());
                    }
                    else
                    {
                        InputBrowserBetValueAsync("Horse2", v.ToString());

                        InputBrowserBetValueAsync("Win2", prebet.tickets);
                        //runner_tag1.SetAttribute("value", v.ToString());
                        //win_tag1.SetAttribute("value", prebet.tickets);

                        if (int.Parse(prebet.plc) == 0)
                            //plc_tag1.SetAttribute("value", "0");
                            InputBrowserBetValueAsync("Place2", "0");
                        else
                            InputBrowserBetValueAsync("Place2", prebet.tickets);
                        //plc_tag1.SetAttribute("value", prebet.tickets);

                        //price_tag1.SetAttribute("value", prebet.price);
                        InputBrowserBetValueAsync("Price2", prebet.price);

                        if (int.Parse(prebet.win) == 120 || int.Parse(prebet.win) == 150)
                            //w_limit_tag1.SetAttribute("value", prebet.win);
                            InputBrowserBetValueAsync("W_Lmt2", prebet.win);
                        else
                            InputBrowserBetValueAsync("W_Lmt2", max.ToString());
                            //w_limit_tag1.SetAttribute("value", max.ToString());

                        if (int.Parse(prebet.plc) == 50 || int.Parse(prebet.plc) == 30)
                            // p_limit_tag1.SetAttribute("value", prebet.plc);
                            InputBrowserBetValueAsync("P_Lmt2", prebet.plc);
                        else
                            InputBrowserBetValueAsync("P_Lmt2", min.ToString());
                        //p_limit_tag1.SetAttribute("value", min.ToString());
                    }


                    if (index == prebetslist.Count - 1 || index % 2 == 1)
                    {
                        DateTime startTime = DateTime.Now;
                        bool clicked = false;
                        while (clicked != true && DateTime.Now.Subtract(startTime).TotalSeconds < 30)
                        {
                            string orderTagValue = await webView21.ExecuteScriptAsync(@"
                                        (function() {
                                            var form = document.getElementById('newBET');
                                            if (form) {
                                                var btn = form.querySelector('input[name=Order]');
                                                if (btn) {
                                                    return btn.getAttribute('type');
                                                }
                                            }
                                            return null;
                                        })();
                                    ");
                            //  if (order_tag.Attributes["value"].Value == "Submit")
                            if (orderTagValue == "\"submit\"")
                            {
                                await webView21.ExecuteScriptAsync(@"
                                     (function() {
                                         var form = document.getElementById('newBET');
                                         if (form) {
                                             var btn = form.querySelector('input[type=submit][name=Order]');
                                             if (btn) {
                                                 btn.click();
                                             }
                                         }
                                     })();
                                 ");

                                //await webView21.ExecuteScriptAsync(@"
                                //        (function() {
                                //            var checkAndClick = setInterval(function() {
                                //                var form = document.getElementById('newBET');
                                //                if (form) {
                                //                    var btn = form.querySelector('input[type=submit][name=Order]');
                                //                    if (btn && !btn.disabled) {
                                //                        btn.click();
                                //                        clearInterval(checkAndClick);
                                //                    }
                                //                }
                                //            }, 500); // Check every 100ms
                                //        })();
                                //    ");

                                // TimeSpan ts = new TimeSpan(0, 0, 0, 0, Settings.Default.EatOrderDelayMS);
                                // Thread.Sleep(1000);
                              //  await Task.Delay(1000);
                                // order_tag.InvokeMember("click");
                                clicked = true;
                                break;
                            }
                            //else
                            //    await Task.Delay(500);

                        }


                        InputBrowserBetValueAsync("Horse", "");
                        InputBrowserBetValueAsync("Win", "");
                        InputBrowserBetValueAsync("Place", "");
                        InputBrowserBetValueAsync("Price", "");
                        //InputBrowserBetValueAsync("W_Lmt", "");
                        //InputBrowserBetValueAsync("P_Lmt", "");

                        InputBrowserBetValueAsync("Horse2", "");
                        InputBrowserBetValueAsync("Win2", "");
                        InputBrowserBetValueAsync("Place2", "");
                        InputBrowserBetValueAsync("Price2", "");
                        //InputBrowserBetValueAsync("W_Lmt2", "");
                        //InputBrowserBetValueAsync("P_Lmt2", "");
                    }

                    index++;
                }
            }
        }

        bool auto_bet = false;
        bool auto_eat = false;
        bool bet_ary = true;
        bool eat_ary = true;

        private void betaryTimer_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            while (betting_ary.Count > 0)
            {
                bet_ary = false;
                var runner = betting_ary[0];
                int horse = runner.Index;
                double win = runner.win;
                double plc = runner.place;
                PreBetSubmitNew(horse, win, plc, prebetslist);
               // Application.DoEvents();
            }
            betaryTimer.Stop();
            bet_ary = true;
            timer1.Start();
        }

        List<Runner> betting_ary = new List<Runner>();
        List<KeyValuePair<Runner, List<Presetting>>> eatting_ary = new List<KeyValuePair<Runner, List<Presetting>>>();
        List<string> csnews_ary = new List<string>();

        private void RunEatArray()
        {
            while (eatting_ary.Count > 0)
            {

                eat_ary = false;
                Runner runner = eatting_ary[0].Key;
                var preset = eatting_ary[0].Value;

                int horse = runner.Index;
                double win = runner.win;
                double plc = runner.place;
                try
                {
                    PreEatSubmitNew(horse, win, plc, preset);
                }
                catch { }

                if (eatting_ary.Count > 0)
                {
                    eatting_ary.RemoveAt(0);
                }
               
              //  Application.DoEvents();
            }
            eat_ary = true;
        }

        private void eataryTimer_Tick(object sender, EventArgs e)
        {
            if (eat_ary)
            {
                while (eatting_ary.Count > 0)
                {

                    eat_ary = false;
                    Runner runner = eatting_ary[0].Key;
                    var preset = eatting_ary[0].Value;

                    int horse = runner.Index;
                    double win = runner.win;
                    double plc = runner.place;
                    if (eatting_ary.Count > 0)
                    {
                        eatting_ary.RemoveAt(0);
                    }
                    try
                    {
                        PreEatSubmitNew(horse, win, plc, preset);
                    }
                    catch { }

                    Thread.Sleep(200);
                  //  Application.DoEvents();
                }
                eat_ary = true;
            }
          
         //   eataryTimer.Stop();
         //   timer1.Start();
         //   eat_ary = true;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            auto_bet = checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            auto_eat = checkBox2.Checked;
        }

        private void ReadCSNews()
        {
            StreamReader reader = new StreamReader(File.OpenRead(path + @"\\csnews_keywords.csv"));

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (!String.IsNullOrWhiteSpace(line))
                {
                    string[] values = line.Split(',');

                    csnews_ary.Add(values[0]);
                }
            }
        }
        List<string> delete_ary = new List<string>();
        private void ReadCancel()
        {
            StreamReader reader = new StreamReader(File.OpenRead(path + @"\\delete all.csv"));

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (!String.IsNullOrWhiteSpace(line))
                {
                    string[] values = line.Split(',');

                    delete_ary.Add(values[0]);
                }
            }
        }

        List<Abbreviation> abbreviations = new List<Abbreviation>();
        private void ReadAbbreviation()
        {
            try
            {
                StreamReader reader = new StreamReader(File.OpenRead(path + @"\\tt_abbreviations.csv"));

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (!String.IsNullOrWhiteSpace(line))
                    {
                        string[] values = line.Split(',');
                        Abbreviation abbreviation = new Abbreviation();
                        abbreviation.RaceName = values[0];
                        abbreviation.abb = values[1];
                        abbreviation.type = values[2];

                        abbreviations.Add(abbreviation);
                    }
                }
            }
            catch (Exception e)
            {
            }
        }

        private void autoTimer_Tick(object sender, EventArgs e)
        {
            if (acting_auto)
            {
                if (dividendLview.Items.Count > 0)
                {
                    runs = runners;
                    CheckAutoBetEat(runs);
                }
            }
        }

        private void horseChk_CheckedChanged(object sender, EventArgs e)
        {
            updatingMarketInfo = true;
        }

        private void harnessChk_CheckedChanged(object sender, EventArgs e)
        {
            updatingMarketInfo = false;
        }

        private void dogChk_CheckedChanged(object sender, EventArgs e)
        {
            updatingMarketInfo = false;
        }

        bool acting_auto = true;
        private void CheckAutoBetEat(List<Runner> runs)
        {

            if (newsLView.Items.Count > 0)
            {
                string news = newsLView.Items[0].SubItems[1].Text;
                foreach (var cskeyword in csnews_ary)
                {
                    if (news.Contains(cskeyword))
                    {
                        autoTimer.Stop();
                        timer1.Stop();
                        foreach (var runner in runs)
                        {
                            int horse = runner.Index;
                            double win = runner.win;
                            double plc = runner.place;
                            if (auto_bet)
                            {
                                for (int k = 0; k < bet_times; k++)
                                {
                                    PreBetSubmitNew(horse, win, plc, preautobetslist);
                                  //  Application.DoEvents();
                                }

                            }
                            if (auto_eat)
                            {
                                for (int k = 0; k < eat_times; k++)
                                {
                                    PreEatSubmitNew(horse, win, plc, preautoeatslist);
                                  //  Application.DoEvents();
                                }
                            }

                        }
                        acting_auto = false;
                        timer1.Start();
                        break;
                    }
                }
            }
        }
        //submitbets
        private string SubmitBets(string bet_file)
        {
            string result = null;
            try
            {
                service.OpenChannel();
                result = service.SubmitBets(bet_file);
                service.CloseChannel();
            }
            catch (Exception e)
            {
                statusLbx.Items.Add(e.ToString());
            }
            return result;
        }

        //create bet file to submit
        int transaction_id = 0;

        private void testBtn_Click(object sender, EventArgs e)
        {
            string bet_file = CreateBetFile(1);
            SubmitPGIDividend(3, bet_file);
 
        }
        static bool enabled_pgi = false;
        Thread PGI_Check_Thread = new Thread(CheckPGISevice);

        private static void CheckPGISevice()
        {
            while (flag)
            {
                Console.WriteLine("PGI status running");
                try
                {
                    string channel = service.CheckStatus();
                    enabled_pgi = channel.Contains("/");
                }
                catch (Exception e)
                {
                    Console.WriteLine("PGI status error : " + e.ToString());
                }

            }
        }

        List<FileBetRecord> fileBetRecords = new List<FileBetRecord>();
        //private string CreateBetFile(double percent)
        //{
        //    string bet_file = null;
        //    double ccrate = 1;
        //    if (ccrateTxt.Text.Length > 0)
        //    {
        //        ccrate = double.Parse(ccrateTxt.Text);
        //    }
        //    if (match_t.Count > 0)
        //    {
        //        if (race_country != "")
        //        {

        //            fileBetRecords.Clear();
        //            foreach (var match in match_t)
        //            {
        //                string amount = "";
        //                string betpool = "";
        //                string race_number = match.race.ToString();
        //                string runner_number = match.runner.ToString();

        //                if (match.win > 0)
        //                {

        //                    amount = (match.win * match.transaction / ccrate).ToString();
        //                    betpool = "WN";
        //                }
        //                if (match.plc > 0)
        //                {
        //                    amount = (match.plc * match.transaction / ccrate).ToString();
        //                    betpool = "PL";
        //                }


        //                FileBetRecord record = new FileBetRecord();
        //                record.code = code;
        //                record.race_number = race_number;
        //                record.amount = amount;
        //                record.runner_number = runner_number;
        //                record.bet_pool = betpool;
        //                fileBetRecords.Add(record);

        //            }


        //            Dictionary<string, Dictionary<string, FileBetRecord>> pools = new Dictionary<string, Dictionary<string, FileBetRecord>>();

        //            foreach (FileBetRecord fbr in fileBetRecords)
        //            {
        //                FileBetRecord record = null;
        //                Dictionary<string, FileBetRecord> bets = null;

        //                if (!pools.ContainsKey(fbr.bet_pool))
        //                    pools.Add(fbr.bet_pool, new Dictionary<string, FileBetRecord>());

        //                bets = pools[fbr.bet_pool];

        //                if (bets.ContainsKey(fbr.runner_number))
        //                    record = bets[fbr.runner_number];
        //                else
        //                {
        //                    string reference = transaction_id.ToString("0000");
        //                    transaction_id++;

        //                    record = new FileBetRecord();
        //                    record.amount = "0.00";
        //                    record.bet_pool = fbr.bet_pool;
        //                    record.code = fbr.code;
        //                    record.race_number = fbr.race_number;
        //                    record.reference = fbr.reference;
        //                    record.runner_number = fbr.runner_number;

        //                    bets.Add(record.runner_number, record);
        //                }

        //                record.amount = (double.Parse(record.amount) + double.Parse(fbr.amount)).ToString("0.00");
        //            }

        //            fileBetRecords.Clear();

        //            foreach (string key in pools.Keys)
        //            {
        //                fileBetRecords.AddRange(pools[key].Values);
        //            }

        //            //int fileBet_count = fileBetRecords.Count;
        //            //for (int k = 0; k < fileBet_count; k++)
        //            //{
        //            //    FileBetRecord record = new FileBetRecord();
        //            //    record = fileBetRecords[k];
        //            //    for (int j = k + 1; j < fileBet_count; j++)
        //            //    {
        //            //        FileBetRecord record_1 = new FileBetRecord();
        //            //        record_1 = fileBetRecords[j];
        //            //        if (record.code.Equals(record_1.code) && record.bet_pool.Equals(record_1.bet_pool) &&
        //            //            record.race_number.Equals(record_1.race_number) && record.runner_number.Equals(record_1.runner_number))
        //            //        {
        //            //            double amount = double.Parse(record.amount) + double.Parse(record_1.amount);
        //            //            record.amount = amount.ToString();
        //            //            fileBetRecords.Remove(record_1);
        //            //            fileBet_count = fileBetRecords.Count;
        //            //        }
        //            //    }
        //            //    string reference = transaction_id.ToString("0000");
        //            //    record.amount = (double.Parse(record.amount)).ToString("0.00");
        //            //    record.reference = reference;
        //            //    transaction_id++;
        //            //}
        //        }
        //    }


        //    for (int k = 0; k < fileBetRecords.Count; k++)
        //    {
        //        FileBetRecord record = fileBetRecords[k];

        //        foreach (var item in filebetLbx.Items)
        //        {
        //            string hs = item.ToString();
        //            string[] data = hs.Split('|');
        //            if (record.code.Equals(data[1]) && record.bet_pool.Equals(data[4]) &&
        //                record.race_number.Equals(data[2]) && record.runner_number.Equals(data[5]))
        //            {
        //                record.amount = ((double.Parse(record.amount) - double.Parse(data[3]))).ToString("0.00");
        //            }
        //        }

        //        record.amount = (double.Parse(record.amount) * percent).ToString("0.00");

        //        if (double.Parse(record.amount) <= 0)
        //            continue;

        //        filebetLbx.Items.Add(record.GetRecord());
        //        bet_file += record.GetRecord() + "\n";
        //    }
        //    return bet_file;
        //}
        private string CreateBetFile(double percent, int runner = -1)
        {
            string bet_file = null;
            double ccrate = 1;

            if (ccrateTxt.Text.Length > 0)
                ccrate = double.Parse(ccrateTxt.Text);

            if (match_t.Count > 0)
            {
                if (race_country != "")
                {

                    fileBetRecords.Clear();
                    foreach (var match in match_t)
                    {
                        if (runner == -1 || match.runner == runner)
                        {

                            string betpool = "";
                            string race_number = match.race.ToString();
                            string runner_number = match.runner.ToString();
                            string amount = "";
                            var transaction = match.transaction;
                            if (chk_dollerfive.Checked)
                                transaction = 5.0;

                            if (match.win > 0)
                            {

                                amount = (match.win * transaction / ccrate).ToString();
                                betpool = "WN";
                                FileBetRecord record = new FileBetRecord();
                                record.code = code;
                                record.race_number = race_number;
                                record.amount = amount;
                                record.runner_number = runner_number;
                                record.bet_pool = betpool;
                                //transaction_id++;

                                fileBetRecords.Add(record);
                            }
                            if (match.plc > 0)
                            {
                                amount = (match.plc * transaction / ccrate).ToString();
                                betpool = "PL";
                                FileBetRecord record = new FileBetRecord();
                                record.code = code;
                                record.race_number = race_number;
                                record.amount = amount;
                                record.runner_number = runner_number;
                                record.bet_pool = betpool;
                                fileBetRecords.Add(record);
                            }
                        }
                    }

                    Dictionary<string, Dictionary<string, FileBetRecord>> pools = new Dictionary<string, Dictionary<string, FileBetRecord>>();

                    foreach (FileBetRecord fbr in fileBetRecords)
                    {
                        FileBetRecord record = null;
                        Dictionary<string, FileBetRecord> bets = null;

                        if (!pools.ContainsKey(fbr.bet_pool))
                            pools.Add(fbr.bet_pool, new Dictionary<string, FileBetRecord>());

                        bets = pools[fbr.bet_pool];

                        if (bets.ContainsKey(fbr.runner_number))
                            record = bets[fbr.runner_number];
                        else
                        {
                            string reference = transaction_id.ToString("0000");
                            transaction_id++;

                            record = new FileBetRecord();
                            record.amount = "0.00";
                            record.bet_pool = fbr.bet_pool;
                            record.code = fbr.code;
                            record.race_number = fbr.race_number;
                            record.reference = fbr.reference;
                            record.runner_number = fbr.runner_number;

                            bets.Add(record.runner_number, record);
                        }

                        record.amount = (double.Parse(record.amount) + double.Parse(fbr.amount)).ToString("0.00");
                    }

                    fileBetRecords.Clear();

                    foreach (string key in pools.Keys)
                    {
                        fileBetRecords.AddRange(pools[key].Values);
                    }

                    //int fileBet_count = fileBetRecords.Count;
                    //for (int k = 0; k < fileBet_count; k++)
                    //{
                    //    FileBetRecord record = new FileBetRecord();
                    //    record = fileBetRecords[k];
                    //    for (int j = k + 1; j < fileBet_count; j++)
                    //    {
                    //        FileBetRecord record_1 = new FileBetRecord();
                    //        record_1 = fileBetRecords[j];
                    //        if (record.code.Equals(record_1.code) && record.bet_pool.Equals(record_1.bet_pool) &&
                    //            record.race_number.Equals(record_1.race_number) && record.runner_number.Equals(record_1.runner_number))
                    //        {
                    //            double amount = double.Parse(record.amount) + double.Parse(record_1.amount);
                    //            record.amount = amount.ToString("0.00");
                    //            fileBetRecords.Remove(record_1);
                    //            fileBet_count = fileBetRecords.Count;
                    //        }
                    //    }
                    //    string reference = transaction_id.ToString("0000");

                    //    record.reference = reference;
                    //    transaction_id++;
                    //}
                }
            }


            for (int k = 0; k < fileBetRecords.Count; k++)
            {
                FileBetRecord record = fileBetRecords[k];

                foreach (var item in filebetLbx.Items)
                {
                    string hs = item.ToString();
                    string[] data = hs.Split('|');

                    if (record.code.Equals(data[1]) && record.bet_pool.Equals(data[4]) &&
                        record.race_number.Equals(data[2]) && record.runner_number.Equals(data[5]))
                    {
                        record.amount = ((double.Parse(record.amount) - double.Parse(data[3]))).ToString("0.00");
                    }
                }
                var amount = (int)Math.Round(double.Parse(record.amount) * percent);
                if (amount > pgi_max_amount) amount = pgi_max_amount;
                record.amount = (amount).ToString();

                if (double.Parse(record.amount) <= 0) continue;

                filebetLbx.Items.Insert(0, record.GetRecord());
                bet_file += record.GetRecord() + "\n";
            }

            return bet_file;
        }

        string location = "";
        string country = "";
        public int pgi_max_amount = 10000;

        private void MainFrom_FormClosing(object sender, FormClosingEventArgs e)
        {
            flag = false;

            /// send the logout request ///
            if(m_api != null)
                m_api.logout();

            PGI_Check_Thread.Abort();
        }

        private void btn70_Click(object sender, EventArgs e)
        {
            string bet_file = CreateBetFile(0.7);
            SubmitPGIDividend(2, bet_file);
        }

        private void btn30_Click(object sender, EventArgs e)
        {
            string bet_file = CreateBetFile(0.3);
            SubmitPGIDividend(1, bet_file);
        }

        private void queueBetBtn_Click(object sender, EventArgs e)
        {
            string raceN = raceNLb.Text;
            string pool = poolLbx.SelectedItem.ToString();
            string runnerN = runnerNTxt.Text;
            string amount = stakeTxt.Text;

            if (enabled_pgi)
            {
                if (raceN != "" && pool != "" && runnerN != "" && amount != "")
                {
                    string filebet = transaction_id + "|" + code + "|" + raceN + "|" +
                        amount + "|" + pool + "|" + runnerN;
                    queuedBetLbx.Items.Add(filebet);
                    transaction_id++;
                }
                else
                {
                    MessageBox.Show("Please check PGI EX parameters");
                }

            }
            else
            {
                MessageBox.Show("PGI service is not ready");
            }
        }

        private void quePlcBetBtn_Click(object sender, EventArgs e)
        {
            string filebets = "";
            foreach (var item in queuedBetLbx.Items)
            {
                filebets += item.ToString() + "\n";
                subBetLbx.Items.Add(item.ToString());
            }

            SubmitPGIDividend(0, filebets);
        }

        private void RunEatAll(List<Presetting> preset)
        {
            timer1.Stop();
            TimeSpan ts = new TimeSpan(0, 0, 0, 0, Settings.Default.EatOrderDelayMS);

            foreach (ListViewItem item in dividendLview.Items)
            {
                if (item.Checked)
                {
                    var runner = item.Tag as Runner;
                    if (runner != null)
                    {
                        int horse = runner.Index;
                        double win = runner.win;
                        double plc = runner.place;
                        try
                        {
                            
                            PreEatSubmitNew(horse, win, plc, preset);
                            //Thread.Sleep(ts);
                        }
                        catch { }

                       // Application.DoEvents();
                    }
                }
            }

            timer1.Start();
        }

        private void preEatBtn_Click(object sender, EventArgs e)
        {
            RunEatAll(preeatslist);
        }
        private void preEat1Btn_Click(object sender, EventArgs e)
        {
            RunEatAll(preeats1list);
        }
        private void preEat2Btn_Click(object sender, EventArgs e)
        {
            RunEatAll(preeats2list);
        }
        private void PGIMarket()
        {
            if (string.IsNullOrEmpty(source))
            {
                return;
            }
            //       source = await GetPageSourceAsync();
            var doc = new HtmlDocument();
            doc.LoadHtml(source);
            //HtmlNode news1st = doc.GetElementbyId("news1st");
            if (doc.GetElementbyId("location_name") == null)
            {
                return;
            }
            location = doc.GetElementbyId("location_name").InnerText;
            country =  doc.GetElementbyId("vnuNM1").InnerText;
            race_country = "";
            code = "";
            string pgi_marketinfo = "";

            foreach (var item in cBMarkets)
            {
                if (item.location.Trim() == location)
                {
                    race_country = location;
                    pgi_marketinfo = country + ", " + location;
                    break;
                }
                if (item.location.Trim() == country)
                {
                    race_country = country;
                    pgi_marketinfo = location + ", " + country;
                    break;
                }

            }

            if (marketLb.Text != race_country)
                marketLb.Text = race_country;

            foreach (var item in abbreviations)
            {
                if (item.abb.Length > 0 && item.RaceName.Contains(race_country))
                {
                    code = item.abb;
                    break;
                }
            }
            if (codeLb.Text != code)
                codeLb.Text = code;

        }
        private void UpdateReadyPGIService()
        {
            if (enabled_pgi)
                pgiPbx.BackColor = Color.LightGreen;
            else
                pgiPbx.BackColor = Color.Red;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == false)
            {
                marketLview.Visible = false;
                dividendLview.Location = new Point(1041, 117);
                dividendLview.Size = new Size(845, 529);
            }
            else
            {
                marketLview.Visible = true;
                dividendLview.Location = new Point(1256, 117);
                dividendLview.Size = new Size(632, 529);
            }
        }

        private void UpdateTotalPGIBal()
        {
            double ccrate = 1;
            if (ccrateTxt.Text.Length > 0)
                ccrate = double.Parse(ccrateTxt.Text);

            if (match_t.Count > 0)
            {

                for (int j = 0; j < dividendLview.Items.Count; j++)
                {
                    var runner = dividendLview.Items[j].SubItems[0].Text;
                    string[] runs = runner.Split('.');
                    int horse = int.Parse(runs[0]);

                    string amount = "";
                    double win = 0.0;
                    double plc = 0.0;
                    double pgi_win = 0.0;
                    double pgi_plc = 0.0;

                    foreach (var match in match_t)
                    {

                        if (match.runner == horse)
                        {
                            var transaction = match.transaction;
                            if (chk_dollerfive.Checked)
                                transaction = 5.0;

                            if (match.win > 0)
                                win += match.win * transaction / ccrate;

                            if (match.plc > 0)
                                plc += match.plc * transaction / ccrate;
                        }

                    }
                    amount = ((int)Math.Round(win)).ToString() + "/" + ((int)Math.Round(plc)).ToString();
                    if (dividendLview.Items[j].SubItems[14].Text != amount)
                        dividendLview.Items[j].SubItems[14].Text = amount;

                    int index = 0;
                    foreach (var item in filebetLbx.Items)
                    {
                        string hs = item.ToString();
                        string[] bets = hs.Split('|');
                        if (horse.ToString().Equals(bets[5]) && !statusLbx.Items[index].ToString().Contains("Error :"))
                        {
                            if (bets[4] == "WN")
                                pgi_win += double.Parse(bets[3]);

                            if (bets[4] == "PL")
                                pgi_plc += double.Parse(bets[3]);
                        }

                    }

                    if (pgi_win > win || Math.Abs(win - pgi_win) / win < 0.05)
                        pgi_win = win;

                    if (pgi_plc > plc || Math.Abs(plc - pgi_plc) / plc < 0.05)
                        pgi_plc = plc;

                    string pgi = pgi_win.ToString("0.00") + "/" + pgi_plc.ToString("0.00");
                    if (dividendLview.Items[j].SubItems[15].Text != pgi)
                        dividendLview.Items[j].SubItems[15].Text = pgi;
                    double bal_win = 0.0;
                    double bal_plc = 0.0;
                    bal_win = win - pgi_win;
                    bal_plc = plc - pgi_plc;
                    string bal = bal_win.ToString("0.00") + "/" + bal_plc.ToString("0.00");
                    if (dividendLview.Items[j].SubItems[16].Text != bal)
                        dividendLview.Items[j].SubItems[16].Text = bal;
                }

            }
        }
        private void GetPGIBalance()
        {
            if (enabled_pgi)
            {
                string accountNumber = "2458004";
                string accountPin = "PGICKYL02";
                string balance = service.UpdateBalance(accountNumber, accountPin);
                if (pgiBalLb.Text != balance)
                    pgiBalLb.Text = balance;
            }
            else
                MessageBox.Show("PGI service is not ready");
        }

        private void PGIBalanceTm_Tick(object sender, EventArgs e)
        {
            GetPGIBalance();
        }

        private void clearBetsBtn_Click(object sender, EventArgs e)
        {
            queuedBetLbx.Items.Clear();
        }

        private string GetBetFile(double percent)
        {
            string bet_file = "";
            foreach (ListViewItem item in dividendLview.Items)
            {
                if (item.Checked)
                {
                    var runner = item.Tag as Runner;
                    string filebet = CreateBetFile(percent, runner.Index);
                    bet_file += filebet;
                }
            }
            return bet_file;
        }
        private void SubmitPGIDividend(int type, string file_bet)
        {
            // type = 0 dividend
            // type = 1 30%
            // type = 2 70%
            // type = 3 100%
            if (string.IsNullOrEmpty(file_bet)) return;

            if (enabled_pgi)
            {

                string history_file = path + @"\\Transaction_Histroy.csv";
                var csv = new StringBuilder();
                string result = SubmitBets(file_bet);
                string[] responses = result.Split('\n');
                foreach (var item in responses)
                {
                    if (item.Length > 0)
                    {
                        DateTime localDate = DateTime.Now;
                        string date = localDate.ToString("d");
                        string time = localDate.ToString("HH: mm:ss");
                        responsLbx.Items.Insert(0, item);
                        string[] res = item.Split('|');
                        string confirm = "";
                        var statustxt = "";

                        if (res[6] == "0")
                        {
                            confirm = res[10];
                            statustxt = res[10];
                            switch (type)
                            {
                                case 0:
                                    statustxt += " Submitted";
                                    break;
                                case 1:
                                    statustxt += " Submitted(30%)";
                                    break;
                                case 2:
                                    statustxt += " Submitted(70%)";
                                    break;
                                case 3:
                                    statustxt += " Submitted(100%)";
                                    break;
                            }
                        }
                        else
                        {
                            confirm = res[7];
                            statustxt = "Error : " + res[7];
                            switch (type)
                            {
                                case 0:
                                    statustxt += "";
                                    break;
                                case 1:
                                    statustxt += "(30%)";
                                    break;
                                case 2:
                                    statustxt += "(70%)";
                                    break;
                                case 3:
                                    statustxt += "(100%)";
                                    break;
                            }
                        }
                        statusLbx.Items.Insert(0, statustxt);
                        string transction = res[0] + "/" + res[1] + "/" + res[2] + "/" + res[3] + "/" + res[4] + "/" + res[5];

                        var newLine = string.Format("{0},{1},{2},{3}{4}", time, date, transction, confirm, Environment.NewLine);
                        csv.Append(newLine);

                    }

                }
                File.AppendAllText(history_file, csv.ToString());

            }
            else
            {
                MessageBox.Show("There is no enabled service for PGI");
            }
        }


        private void button2_Click_1(object sender, EventArgs e)
        {
            //30% pgi submit  for dividend
            timer1.Stop();
            SubmitPGIDividend(1, GetBetFile(0.3));
            timer1.Start();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //70% pgi submit for dividend
            timer1.Stop();
            SubmitPGIDividend(2, GetBetFile(0.7));
            timer1.Start();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //pgi submit for dividend

            timer1.Stop();
            SubmitPGIDividend(0, GetBetFile(1.0));
            timer1.Start();
        }

        private void ccrsaveBtn_Click(object sender, EventArgs e)
        {
            using (StreamWriter writetext = new StreamWriter(path + "\\ccrate.txt"))
            {
                if (ccrateTxt.Text.Length > 0)
                    writetext.WriteLine(ccrateTxt.Text);
            }
        }

       
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                foreach(ListViewItem item in dividendLview.Items)
                {
                    item.Checked = true;
                }
            }
            else
            {
                foreach (ListViewItem item in dividendLview.Items)
                {
                    item.Checked = false;
                }
            }
        }
        
        
        private void transactionHBtn_Click(object sender, EventArgs e)
        {
            TForm = new TransactionHistory();
            TForm.username = userLb.Text;
            TForm.sharedEnvironment = sharedEnvironment;
            TForm.Show();
        }

        private void MainFrom_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (e.KeyChar == 65) // A
            {

                checkBox4.Checked = !checkBox4.Checked;


            }
            else if(e.KeyChar==81)preEatBtn.PerformClick();// Q
            else if (e.KeyChar == 87) button7.PerformClick(); // W
            else if (e.KeyChar == 69) button8.PerformClick();// E
            else if (e.KeyChar == 83) button6.PerformClick();// S
            else if (e.KeyChar == 68) button10.PerformClick();// D
            else if (e.KeyChar == 90) button9.PerformClick();// Z
            else if (e.KeyChar == 70) button2.PerformClick();// F
            else if (e.KeyChar == 71) button5.PerformClick();// G


        }




    

        private void webView21_CoreWebView2InitializationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
        {

             webView21.CoreWebView2.Navigate("https://www.citibet.com/login.jsp");
        }

        private void WebView21_DOMContentLoaded(object sender, CoreWebView2DOMContentLoadedEventArgs e)
        {
            //string result =  webView21.ExecuteScriptAsync("document.title").Result;
        }

        private void ReadFlagsInfo()
        {
            using (StreamReader readtext = new StreamReader(path + "\\div_columns.txt"))
            {
                string readMeText = null;
                int index = 0;
                try
                {
                    while ((readMeText = readtext.ReadLine()) != null)
                    {
                        if (readMeText == "SHOW")
                            flag_columns[index] = true;
                        else
                        {
                            flag_columns[index] = false;
                            dividendLview.Columns[index + 1].Width = 0;
                        }

                        index++;
                    }
                }
                catch { }
            }

        }

        private void webView21_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            string currentUrl = webView21.Source?.ToString();

            if (!string.IsNullOrEmpty(currentUrl) && currentUrl.StartsWith("https://www.citibet.com/player.jsp"))
            {
                linksPageLoaded = true;
               
                
                //MessageBox.Show("Citibet player.jsp page is fully loaded.");
            }
            if (linksPageLoaded)
            {
                //. Connect to Active Server...
                if (!CheckSuspendState())
                {
                    linksPageLoaded = false;
                    ResetMarketInfo();
                    ResetRunnerInfo();
                    acting_auto = true;
                    cancel_option = true;
                    timer1.Start();
                    autoTimer.Start();
                }
                else
                {
                    ExitAppOnSupended("You are already suspended.");
                }
            }
            //if (e.IsSuccess)
            //{
            //    try
            //    {
            //        string source = "";
            //        source = await GetPageSourceAsync();//.ContinueWith(t =>
            //      //  {
            //       //     source = t.Result; // ⚠️ Safe here because it's in continuation
            //      //  });
            //        // outerHtml = await webView21.ExecuteScriptAsync("document.documentElement.outerHTML");
            //    }
            //    catch (Exception ex)
            //    {
            //    }

            //}
        }

        private void btn_bet_cancel_Click(object sender, EventArgs e)
        {
            webView21.CoreWebView2.Reload();
        }

        private void WriteFlagsInfo()
        {
            try
            {
                using (StreamWriter writetext = new StreamWriter(path + "\\div_columns.txt"))
                {
                    foreach (var item in flag_columns)
                    {
                        if (item)
                            writetext.WriteLine("SHOW");
                        else
                            writetext.WriteLine("HIDE");
                    }
                }
            }
            catch {  }


        }


        private async Task<string> GetPageSourceAsync()
        {
            if (webView21 != null && webView21.CoreWebView2 != null)
            {
                string js = "document.getElementsByTagName('html')[0].innerHTML";
                string result = await webView21.ExecuteScriptAsync(js);
               // string result = await webView21.ExecuteScriptAsync("document.documentElement.outerHTML;");
                return JsonConvert.DeserializeObject<string>(result); // Unescape quotes
            }

            return null;
        }
    }

}
