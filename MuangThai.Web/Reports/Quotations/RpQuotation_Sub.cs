using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraReports.UI;
using MuangThai.Web.Data;
using MuangThai.Web.Utilities;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace MuangThai.Web.Reports.Quotations
{
    public partial class RpQuotation_Sub : DevExpress.XtraReports.UI.XtraReport
    {

        public string reportForName;

        public RpQuotation_Sub()
        {
            InitializeComponent();
        }

        private void RpQuotation_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {

                //xrPictureBox1.ImageUrl = Convert.ToString(pmLogoPath.Value);
                xrPictureBox1.ImageSource = DevExpress.XtraPrinting.Drawing.ImageSource.FromFile(AppHttp.MapContentPath(@"Reports/Assets/Images/mti-logo96.png"));
                List<MTI_Coverage> reportData = (List<MTI_Coverage>)this.DataSource;
                //if (reportData.Where(c => c.CampaignCode == "KMTP5").Count() > 0)
                //{
                //    lbRemarkDetail.Text += " ** กรณีทำประกันภัยรถยนต์ประเภท 3+ (Car Protect 3+) จะมีความรับผิดชอบส่วนแรกของผู้เอาประกันภัยกรณีชนกับยานพาหนะทางบกและเป็นฝ่ายผิด 2,000 บาท/ครั้ง";
                //}
                if (reportData.Count() == 0)
                {
                    this.Detail.Visible = false;
                }
            }
            catch
            {
                this.PageHeader.Visible = false;
                this.Detail.Visible = false;
                this.GroupFooter1.Visible = false;
            }
        }

        private void Detail_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string campaignCode = this.GetCurrentColumnValue("CampaignCode").ToString();
            //pmPolTypeName.Value = this.GetCurrentColumnValue("CampaignTitle");
            pmPolTypeName.Value = this.GetCurrentColumnValue("CampaignTitle").ToString();
            //pmPolTypeName.Value = AppConfig.PolicyTypeName(string.Format("{0}_{1}", this.GetCurrentColumnValue("ClassNo"), campaignCode)).Replace("ประกันภัยรถยนต์", "") + " " + this.GetCurrentColumnValue("WorkShop").ToString() + " (" + campaignCode + ")";
            pmODSI_PerTime.Value = Convert.ToDecimal(this.GetCurrentColumnValue("ODSI_PerTime")).ToString("#,##0.00");
            pmTPBI_PerPerson.Value = Convert.ToDecimal(this.GetCurrentColumnValue("TPBI_PerPerson")).ToString("#,##0.00");
            pmTPBI_PerTime.Value = Convert.ToDecimal(this.GetCurrentColumnValue("TPBI_PerTime")).ToString("#,##0.00");
            pmTPPD.Value = Convert.ToDecimal(this.GetCurrentColumnValue("TPPD")).ToString("#,##0.00");
            pmExcess.Value = Convert.ToDecimal(this.GetCurrentColumnValue("Excess")).ToString("#,##0.00");
            pmFTSI.Value = campaignCode != "KMTP5" ? Convert.ToDecimal(this.GetCurrentColumnValue("FTSI")).ToString("#,##0.00") : "0.00";
            pmGross.Value = Convert.ToDecimal(this.GetCurrentColumnValue("Gross")).ToString("#,##0.00");
            pmNetPremium.Value = Convert.ToDecimal(this.GetCurrentColumnValue("NetPremium")).ToString("#,##0.00");
            pmRohYoh1_PerPerson.Value = Convert.ToDecimal(this.GetCurrentColumnValue("RohYoh1_PerPerson")).ToString("#,##0.00");
            pmRohYoh2_PerPerson.Value = Convert.ToDecimal(this.GetCurrentColumnValue("RohYoh2_PerPerson")).ToString("#,##0.00");
            pmRohYoh3_PerTime.Value = Convert.ToDecimal(this.GetCurrentColumnValue("RohYoh3_PerTime")).ToString("#,##0.00");
            pmCoverageDetail1.Value = Convert.ToDecimal(this.GetCurrentColumnValue("Burglary")).ToString("#,##0.00");

            if (campaignCode == "2PCARE")
            {
                //pmCoverageDetail1.Value = "10,000.00";
                pmCoverageDetail2.Value = "1,000.00";
            }
            else {
                //pmCoverageDetail1.Value = "0.00";
                pmCoverageDetail2.Value = "0.00";
            }
        }

    }
}
