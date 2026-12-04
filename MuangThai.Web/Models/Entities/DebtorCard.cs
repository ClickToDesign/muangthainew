using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class DebtorCard
{
    public int DebCardID { get; set; }
    public string DebCardNo { get; set; } = string.Empty;
    public int QuotPolID { get; set; }
    public string QuotDocNo { get; set; } = string.Empty;
    public DateTime TranDate { get; set; }
    public int InsureID { get; set; }
    public int AgentID { get; set; }
    public string? Prefix { get; set; }
    public string? DebCode { get; set; }
    public string? DebName { get; set; }
    public string? Address { get; set; }
    public string? SubDistrict { get; set; }
    public string? District { get; set; }
    public string Province { get; set; } = string.Empty;
    public string? ZipCode { get; set; }
    public string? Phone { get; set; }
    public string? Mobile { get; set; }
    public string? Licno { get; set; }
    public string? Remark { get; set; }
    public char DebStatus { get; set; }
    public char? RecType { get; set; }
    public decimal FeePerc { get; set; }
    public decimal FeeBaht { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<DebCardFollow> DebCardFollows { get; set; } = new List<DebCardFollow>();
}
