using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BettingScrap
{
    class GotSpotAPI
    {
        public string m_bf_user;
        public string m_cb_user;
        public string m_app_id;

        private Timer m_ping_timer;
        private int m_timer_interval = 10000;

        private string m_mac;

        private string m_host_url = "http://gotspot.my/bfcb/";
        private string m_ping_url = ""; //x "http://gotspot.my/bfcb/ping?type=33";
        private string m_logout_url = ""; //x "http://gotspot.my/bfcb/logout?type=33";

        private Action<bool> _check_handler = null;

        public GotSpotAPI(string app_id, string p_bf_user, string p_cb_user)
        {
            //. initialize the class members.
            m_ping_url = $"{m_host_url}ping?type={app_id}";
            m_logout_url = $"{m_host_url}logout?type={app_id}";
            m_app_id = app_id;
            m_bf_user = p_bf_user;
            m_cb_user = p_cb_user;
            m_mac = GetMacAddress();

            //. set up the ping timer.
            m_ping_timer = new Timer();
            m_ping_timer.Interval = m_timer_interval;
            m_ping_timer.Tick += new System.EventHandler(OnTimerEvent);

            //. set up the callback function.
        }

        //. Get the mac address of the client.
        private string GetMacAddress()
        {
            string w_macAddresses = "";
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.NetworkInterfaceType != NetworkInterfaceType.Ethernet) continue;
                if (nic.OperationalStatus == OperationalStatus.Up)
                {
                    w_macAddresses += nic.GetPhysicalAddress().ToString();
                    break;
                }
            }
            string w_result = "";
            for (int i = 0; i < 11; i += 2)
            {
                if (i < 10)
                    w_result = w_result + w_macAddresses.Substring(i, 2) + ":";
                else
                    w_result = w_result + w_macAddresses.Substring(i, 2);
            }
            return w_result;
        }

        public bool check_active()
        {
            try
            {
                var w_login_date = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var w_login_time = DateTime.Now.ToShortTimeString();
                string w_request_url = m_ping_url;

                w_request_url += "&cb_user=" + m_cb_user;
                w_request_url += "&bf_user=" + m_bf_user;
                w_request_url += "&mac=" + m_mac;
                w_request_url += "&date=" + w_login_date;
                w_request_url += "&time=" + w_login_time;

                var w_client = new RestClient(w_request_url);
                var w_request = new RestRequest(Method.POST);
                IRestResponse w_response = w_client.Execute(w_request);
                JObject w_json = JsonConvert.DeserializeObject<JObject>(w_response.Content);
                if (w_json["error"].ToString() == "inactive")
                {
                    m_ping_timer.Enabled = false;
                    Call_check_handler(false);
                    return false;
                }
                else
                {
                    m_ping_timer.Enabled = true;
                    return true;
                }
            }
            catch (Exception e)
            {
                return true;
            }
        }

        private void OnTimerEvent(object sender, EventArgs e)
        {
            check_active();
        }

        public void logout()
        {
            m_ping_timer.Enabled = false;
            string w_request_url = m_logout_url;

            w_request_url += "&cb_user=" + m_cb_user;
            w_request_url += "&bf_user=" + m_bf_user;
            w_request_url += "&mac=" + m_mac;

            var w_client = new RestClient(w_request_url);
            var w_request = new RestRequest(Method.POST);
            IRestResponse w_response = w_client.Execute(w_request);
        }
        public void OnDeactive(Action<bool> OnDeactive)
        {
            _check_handler = OnDeactive;
        }
        
        private void Call_check_handler(bool p_result)
        {
            if(_check_handler != null)
            {
                RunInTask(() => _check_handler(p_result));
            }
        }
        private static void RunInTask(Action action)
        {
            Task.Factory.StartNew(action);
        }
    }
}
