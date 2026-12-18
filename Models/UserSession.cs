namespace EmberATMReconMobile.Models;

public class UserSession
{
    public decimal SysUserNo { get; set; }

    public string UserID { get; set; } = "";

    public string UserName { get; set; } = "";

    public string SessionID { get; set; } = "";

    public string GroupCode { get; set; } = "";

    public string UserLevel { get; set; } = "";

    public string LoginStatus { get; set; } = "";

    public string UserStatus { get; set; } = "";

    public string BankName { get; set; } = "";
}