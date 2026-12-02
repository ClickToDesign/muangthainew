using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class MIT_CompulsoryChecking
    {
        public string PropId { get; set; }
        public string RefNo { get; set; }
        public string PolicyNo { get; set; }
        public string BarCode { get; set; }
        public string ContractNumber { get; set; }
        public string CampaignCode { get; set; }
        public string PackageCode { get; set; }
        public decimal Gross { get; set; }
        public decimal Stamp { get; set; }
        public decimal Tax { get; set; }
        public decimal NetPremium { get; set; }
        public string Step { get; set; }
        public string Url { get; set; }
        public string ReceiptUrl { get; set; }
        public string Attachment1Url { get; set; }
        public string Attachment2Url { get; set; }
        public string Attachment3Url { get; set; }
        public string Result { get; set; }
        public bool GetReceipt { get; set; }
        public bool Success { get; set; }
        public string Description { get; set; }
        public string BytePdf { get; set; }
        public string ByteReceipt { get; set; }
        public string ByteAttachment1 { get; set; }
    }
}