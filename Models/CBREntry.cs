namespace EmberATMReconMobile.Models;

public class CBREntry
{
    public decimal SYSTRNNO { get; set; }

    public decimal SYSUPLOADNO { get; set; }

    public DateTime? BUSINESSDATE { get; set; }

    public DateTime? FILEDATE { get; set; }

    public string? FILETYPECD { get; set; }

    public string? EJPULL { get; set; }

    public decimal SYSPULLNO { get; set; }

    public decimal SYSTRNNO_SW { get; set; }

    public string? TERMINALID { get; set; }

    public DateTime? EODDATE { get; set; }

    public string? EODTIME { get; set; }

    public decimal OPENING { get; set; }

    public decimal REPLENISH { get; set; }

    public decimal CASHDEPOSITTOBANK { get; set; }

    public decimal CUSTDEPOSITED { get; set; }

    public decimal DISPENSED { get; set; }

    public decimal OVERAGE { get; set; }

    public decimal SHORTAGE { get; set; }

    public string? REMARKS { get; set; }

    public decimal RECONSHORT { get; set; }

    public decimal RECONEXCESS { get; set; }

    public decimal PHYSICALBAL { get; set; }

    public decimal SWITCHBAL { get; set; }

    public decimal CLOSINGBAL { get; set; }

    public string? SOURCE { get; set; }

    public string? STATUS { get; set; }

    public string? CREATEDBY { get; set; }

    public DateTime? CREATEDDT { get; set; }

    public string? AUTHORISEDBY { get; set; }

    public DateTime? AUTHORISEDDT { get; set; }

    // Present in repository logic but not in shared cbr_trans.
    // Confirm that cbr_transtrans exposes this property.
    public string RECORDSTATUS { get; set; } = "01";
}