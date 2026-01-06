using FCG.Shared.EventLog.Contracts;
using FCG.Shared.EventService.Enums;

namespace FCG_Libraries.Domain.Libraries.EventSourcing
{
    public class LibraryItemCreatedEventLog(Guid ItemId, Guid UserId, Guid GameId, EOrderStatus Status, decimal? PricePaid, EPaymentType PaymentType) : EventLogMessage
    {
        public Guid ItemId { get; private set; } = ItemId;
        public Guid UserId { get; private set; } = UserId;
        public Guid GameId { get; private set; } = GameId;
        public EOrderStatus Status { get; private set; } = Status;
        public decimal? PricePaid { get; private set; } = PricePaid;
        public EPaymentType PaymentType { get; private set; } = PaymentType;
    }
}
