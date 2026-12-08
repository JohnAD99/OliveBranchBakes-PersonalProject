namespace OOPProject.Models
{
    // order stages, in order so +1 moves forward
    public enum OrderStatus
    {
        Pending,
        InPreparation,
        ReadyForPickup,
        Completed,
        Cancelled
    }
}
