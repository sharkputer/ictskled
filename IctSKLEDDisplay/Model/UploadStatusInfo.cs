using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDDisplay.Model
{
    public class UploadStatusInfo
    {
        public string SiteID { get; set; }
        public string DevID { get; set; }

        public void UpdatePingStatus()
        {
            try
            {
                DateTime now = DateTime.Now;
                string query =
                        $"INSERT INTO tb_device_status_cur " +
                        $"(site_id, device_id, con_time) " +
                        $"VALUES('{SiteID}', '{DevID}', '{now.ToString("yyyy-MM-dd HH:mm:ss")}') " +
                        $"ON DUPLICATE KEY UPDATE " +
                        $"con_time = '{now.ToString("yyyy-MM-dd HH:mm:ss")}'; ";

                GlobalVariable.Instance().DBInfo.ExcuteNonQuery(query);
            }
            catch (Exception ex)
            {
                LogFile.WriteLog($"UpdatePingStatus exception ==> {ex.Message}");
            }

        }

        public void UpdateLEDEvent(string base64)
        {
            try
            {
                DateTime now = DateTime.Now;

                string query =
                    $"INSERT INTO tb_device_status_cur " +
                    $"(site_id, device_id, con_time, img_data, data_time) VALUES " +
                    $"('{SiteID}', '{DevID}', '{now.ToString("yyyy-MM-dd HH:mm:ss")}', '{base64}', '{now.ToString("yyyy-MM-dd HH:mm:ss")}') " +
                    $"ON DUPLICATE KEY UPDATE " +
                    $"con_time = '{now.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                    $"img_data = '{base64}', " +
                    $"data_time = '{now.ToString("yyyy-MM-dd HH:mm:ss")}'; ";

                GlobalVariable.Instance().DBInfo.ExcuteNonQuery(query);
            }
            catch (Exception ex)
            {
                LogFile.WriteLog($"UpdatePingStatus exception ==> {ex.Message}");
            }
        }
    }
}
