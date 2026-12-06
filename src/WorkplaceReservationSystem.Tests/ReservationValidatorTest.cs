using WorkplaceReservationSystem.Domain;
using WorkplaceReservationSystem.Domain.Services;
using Xunit;

namespace WorkplaceReservationSystem.Tests
{
    public class ReservationValidatorTests
    {
        private readonly ReservationValidator _validator = new ReservationValidator();

        [Fact]
        public void Validate_ValidReservationInFuture_ReturnsIsValidTrue()
        {           
            var reservation = new Reservation
            {
                WorkplaceId = 1,
                UserId = 1,
                Start = DateTime.Now.AddHours(1),
                End = DateTime.Now.AddHours(3)
            };

            var result = _validator.Validate(reservation);

            Assert.True(result.IsValid);
            Assert.True(string.IsNullOrEmpty(result.ErrorMessage));
        }

        [Fact]
        public void Validate_MissingStartOrEnd_ReturnsIsValidFalse()
        {            
            var reservation = new Reservation
            {
                WorkplaceId = 1,
                UserId = 1,
                Start = null,
                End = DateTime.Now.AddHours(2)
            };
            
            var result = _validator.Validate(reservation);
            
            Assert.False(result.IsValid);
            Assert.Equal("Die Reservierung ist unvollständig.", result.ErrorMessage);
        }

        [Fact]
        public void Validate_StartWithinFiveMinutesTolerance_ReturnsIsValidTrue()
        {           
            var reservation = new Reservation
            {
                WorkplaceId = 1,
                UserId = 1,
                Start = DateTime.Now.AddMinutes(-4),
                End = DateTime.Now.AddHours(2)
            };
                        
            var result = _validator.Validate(reservation);
                        
            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_StartOlderThanFiveMinutes_ReturnsIsValidFalse()
        {            
            var reservation = new Reservation
            {
                WorkplaceId = 1,
                UserId = 1,
                Start = DateTime.Now.AddMinutes(-6),
                End = DateTime.Now.AddHours(2)
            };
            
            var result = _validator.Validate(reservation);
            
            Assert.False(result.IsValid);
            Assert.Equal("Die Startzeit darf nicht in der Vergangenheit liegen.", result.ErrorMessage);
        }

        [Theory]
        [InlineData(0)]   
        [InlineData(-30)] 
        public void Validate_EndNotAfterStart_ReturnsIsValidFalse(int offsetMinutes)
        {
            var start = DateTime.Now.AddHours(2);
            var reservation = new Reservation
            {
                WorkplaceId = 1,
                UserId = 1,
                Start = start,
                End = start.AddMinutes(offsetMinutes)
            };

            var result = _validator.Validate(reservation);

            Assert.False(result.IsValid);
            Assert.Equal("Die Startzeit muss vor der Endzeit liegen.", result.ErrorMessage);
        }

        [Fact]
        public void Validate_WithConflictingReservation_ReturnsIsValidFalse()
        {
            var reservation = new Reservation
            {
                Id = 2,
                WorkplaceId = 1,
                UserId = 1,
                Start = DateTime.Now.AddHours(1),
                End = DateTime.Now.AddHours(3)
            };

            var conflict = new Reservation
            {
                Id = 1,
                WorkplaceId = 1,
                UserId = 2,
                Start = DateTime.Now.AddHours(2),
                End = DateTime.Now.AddHours(4)
            };

            var result = _validator.Validate(reservation, conflict);

            Assert.False(result.IsValid);
            Assert.Equal("Der ausgewählte Arbeitsplatz ist im gewünschten Zeitraum belegt.", result.ErrorMessage);
        }

        [Fact]
        public void Validate_WithoutConflictingReservation_ReturnsIsValidTrue()
        {
            var reservation = new Reservation
            {
                Id = 2,
                WorkplaceId = 1,
                UserId = 1,
                Start = DateTime.Now.AddHours(1),
                End = DateTime.Now.AddHours(3)
            };

            var result = _validator.Validate(reservation, null);

            Assert.True(result.IsValid);
        }
    }
}
