namespace SFA.DAS.Payments.EarningEvents.Model
{
    public class ReceivedEarningCollectionPeriod
    {
        public long Id { get; set; }
        public long ReceivedEarningId { get; set; }
        public ReceivedEarning ReceivedEarning { get; set; }
        public short AcademicYear { get; set; }
        public byte CollectionPeriod { get; set; }
        public Guid InternalEarningEventId { get; set; }
    }   
}
