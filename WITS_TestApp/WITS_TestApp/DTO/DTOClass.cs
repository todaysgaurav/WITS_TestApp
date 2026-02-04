namespace WITS_TestApp.DTO
{
    public class DTOClass
    {
      
    }
    public record ValidateUsernameResponse(
       bool IsValid,
       bool IsAvailable,
       string? Message
   );

    public record RegisterUsernameRequest(
       // Guid AccountId,
        string Username
    );
}
