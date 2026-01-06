using FCG.Shared.EventService.Enums;
using FCG.Shared.Transactional;
using FCG_Libraries.Domain.Libraries.Exceptions;
using FCG_Libraries.Domain.Libraries.Exceptions.Library;

namespace FCG_Libraries.Domain.Libraries.Entities
{
    public class Library : Entity
    {
        #region Constructors
        private Library(Guid id, Guid userId, Guid gameId, EOrderStatus status, decimal? pricePaid, EPaymentType paymentType) : base(id)
        {
            UserId = userId;
            GameId = gameId;
            Status = status;
            PricePaid = pricePaid;
            PaymentType = paymentType;
        }
        #endregion

        #region Properties

        public Guid UserId { get; private set; }
        public Guid GameId { get; private set; }
        public EOrderStatus Status { get; private set; }
        public decimal? PricePaid { get; private set; }
        public EPaymentType PaymentType { get; private set; }
        #endregion

        #region Factory Methods

        public static Library Create(Guid userId, Guid gameId, decimal? pricePaid, EPaymentType paymentType)
            => Create(Guid.NewGuid(), userId, gameId, pricePaid, paymentType);

        public static Library Create(Guid itemId, Guid userId, Guid gameId, decimal? pricePaid, EPaymentType paymentType)
        {
            if (userId == Guid.Empty)
                throw new InvalidUserException(ErrorMessage.Library.UserRequired);

            if (gameId == Guid.Empty)
                throw new InvalidGameException(ErrorMessage.Library.GameRequired);

            if (!Enum.IsDefined(typeof(EPaymentType), paymentType))
                throw new InvalidPaymentException(ErrorMessage.Library.InvalidPaymentType);

            if (pricePaid < 0)
                throw new InvalidPriceException(ErrorMessage.Library.PricePaidNegative);

            return new Library(itemId, userId, gameId, EOrderStatus.Owned, pricePaid, paymentType);
        }

        #endregion

        #region Methods

        public void UpdateStatus(EOrderStatus status)
        {
            if (!Enum.IsDefined(typeof(EOrderStatus), status))
                throw new InvalidStatusException(ErrorMessage.Library.InvalidStatus);

            Status = status;

            UpdateLastDateChanged();
        }

        #endregion
    }
}
