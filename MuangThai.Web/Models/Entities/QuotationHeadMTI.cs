using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class QuotationHeadMTI
{
    public int QuotID { get; set; }
    public int BrokerID { get; set; }
    public int AgentID { get; set; }
    public string? AgentNo { get; set; }
    public string QuotationNo { get; set; } = string.Empty;
    public DateTime QuotationDate { get; set; }
    public string? CarBrand { get; set; }
    public string? CarBrandName { get; set; }
    public string? CarModel { get; set; }
    public string? CarModelName { get; set; }
    public string? CarYear { get; set; }
    public string? EngineSize { get; set; }
    public char JobType { get; set; }
    public string? CarProv { get; set; }
    public string? FuelType { get; set; }
    public string? DoorSize { get; set; }
    public string? Transmission { get; set; }
    public virtual ICollection<QuotationDetailMTI> QuotationDetailMTIs { get; set; } = new List<QuotationDetailMTI>();
}
