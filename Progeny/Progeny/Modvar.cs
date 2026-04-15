using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

using System.Management;


namespace Progeny
    {


    static class Modvar
    {

        
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]

       
        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLgin());
            //DateTime dtNew = DateTime.ParseExact("140231052025", "HHmmddMMyyyy", System.Globalization.CultureInfo.InvariantCulture);
            //if (DateTime.Now >= dtNew)
            //{
            //    Application.Exit();
            //    return;
            //}
            //else
            //{
            //    GlobalData.hddserialno = GetHDDSerialNumber().Trim();
            //    if (GlobalData.hddserialno == "96C7SHZVS")
            //    {

            //        Application.Run(new frmLgin());
            //    }
            //    //else if (GlobalData.hddserialno == "YH008289284488882702")
            //    //{
            //    //    Application.Run(new frmLgin());
            //    //}

            //    else
            //    {
            //        Application.Exit();
            //        return;
            //    }
            //}
      

        }
        public static string GetHDDSerialNumber()
        {
            #region Previous By Jameel Sir

            //Old One change  01.05/2015
            //List<string> macs = new List<string>();
            //searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive ");

            //foreach (ManagementObject wmi_HD in searcher.Get())
            //{
            //    if (wmi_HD["SerialNumber"] != null)
            //        return string.Format("{0}", wmi_HD["SerialNumber"]);
            //}

            //return string.Empty;

            #endregion

            #region By Pawan
            //           searcher = new
            //ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");

            //           string SerialNo = string.Empty;
            //           foreach (ManagementObject wmi_HD in searcher.Get())
            //           {

            //               if (wmi_HD["SerialNumber"] != null)
            //               {
            //                   SerialNo = wmi_HD["SerialNumber"].ToString();
            //                   break;
            //               }
            //           }
            //           return SerialNo; ;
            #endregion


            #region Latest Code 08042016

            System.Management.ManagementObjectSearcher Finder = new System.Management.ManagementObjectSearcher("Select * from Win32_OperatingSystem");
            string Name = "";
            string SerialNumber = "";
            foreach (ManagementObject OS in Finder.Get()) Name = OS["Name"].ToString();

            //Name = "Microsoft Windows XP Professional|C:\WINDOWS|\Device\Harddisk0\Partition1"

            int ind = Name.IndexOf("Harddisk") + 8;
            int HardIndex = Convert.ToInt16(Name.Substring(ind, 1));
            Finder = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive WHERE Index=" + HardIndex);
            foreach (ManagementObject HardDisks in Finder.Get())
                foreach (ManagementObject HardDisk in HardDisks.GetRelated("Win32_PhysicalMedia"))
                    SerialNumber = HardDisk["SerialNumber"].ToString();
            return SerialNumber;

            #endregion
        }


       
    }

    public static class GlobalData
    {
        public static string hddserialno { get; set; }

    }


}
