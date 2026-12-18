namespace EmberATMReconMobile.Models;

public class AtmDetails
{
    public string ATMID { get; set; } = "";
    public string ADDRESS { get; set; } = "";
    public string GLACCNO { get; set; } = "";
    public string BALANCE { get; set; } = "";
    public string LASTCUTOFFDATE { get; set; } = "";
    public string SYSSTARTDATE { get; set; } = "";
    public string H_SYSSTARTTIME { get; set; } = "";
    public DateTime? H_SYSSTARTDATE { get; set; }
    public string H_ATMCASHLOADTYPE { get; set; } = "";
    public string ATMCASHLOADTYPE { get; set; } = "";
}