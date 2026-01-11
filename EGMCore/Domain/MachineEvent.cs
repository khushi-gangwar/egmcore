namespace EGMCore.Domain
{
    public record MachineEvent(
      string Name,
      string Source,
      string Payload
  );

}
