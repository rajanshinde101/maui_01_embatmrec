namespace EmberATMReconMobile.Models;

public class LoginRequest
{
    public string UserID { get; set; } = "";
    public string Password { get; set; } = "";
    public string Token { get; set; } = "";
    public string multilogin { get; set; } = "";
    public string? UserGroup { get; set; }
}