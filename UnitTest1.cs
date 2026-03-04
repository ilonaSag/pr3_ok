using Xunit;
using CinemaTicketSystem;
namespace CinemaTicketTests
{
    public class CinemaTicketsTests
    {
        //Проверка корректных вычислений

        //без скидки
        [Fact]
        public void CalculatePrice_TicketWithoutDiscount()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 25,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal BaseTicket = 300;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(BaseTicket, actual);
        }

        // билет для детей до 6 лет
        [Fact]
        public void CalculatePrice_TicketForChild_1()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 4,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal FreeTicket = 0;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(FreeTicket, actual);
        }

        //билет для детей 6-17 лет
        [Fact]
        public void CalculatePrice_TicketForChild_2()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 15,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal Discount40Precent = 180;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount40Precent, actual);
        }

        //скидка для студентов
        [Fact]
        public void CalculatePrice_TicketForStudent()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 20,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal Discount20Precent = 240;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount20Precent, actual);
        }

        //скидка в среду
        [Fact]
        public void CalculatePrice_TicketDiscountWednesday()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 25,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(16, 0, 0)
            };
            const decimal Discount30Precent = 210;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount30Precent, actual);
        }

        //скидка утром
        [Fact]
        public void CalculatePrice_TicketDiscountMorning()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 25,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(9, 0, 0)
            };
            const decimal Discount15Precent = 255;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount15Precent, actual);
        }

        //вип скидка
        [Fact]
        public void CalculatePrice_TicketDiscountVip()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 25,
                IsStudent = false,
                IsVip = true,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(16, 0, 0)
            };
            const decimal DiscountForVip = 420;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(DiscountForVip, actual);
        }

        //несколько скидок
        [Fact]
        public void CalculatePrice_TicketSeveralDiscounts()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 20,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(9, 0, 0)
            };
            const decimal MaxDiscount = 210;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(MaxDiscount, actual);
        }

        //проверка граничных значений

        //минимальный возраст
        [Fact]
        public void CalculatePrice_MinAge()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 0,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal FreeTicket = 0;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(FreeTicket, actual);
        }
        //максимальный возраст
        [Fact]
        public void CalculatePrice_MaxAge()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 120,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal Discount50Precent = 150;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount50Precent, actual);
        }

        //граница скидок 5/6 лет
        [Fact]
        public void CalculatePrice_TicketForChildAge5()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 5,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal FreeTicket = 0;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(FreeTicket, actual);
        }
        [Fact]
        public void CalculatePrice_TicketForChildAge6()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 5,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal Discount40Precent = 180;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount40Precent, actual);
        }

        //граница скидок 17/18 лет
        [Fact]
        public void CalculatePrice_TicketForChildAge17()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 17,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal Discount40Precent = 180;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount40Precent, actual);
        }
        [Fact]
        public void CalculatePrice_TicketForAge18()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 18,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal BasePrice = 300;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(BasePrice, actual);
        }
        //граница скидок 25/26 лет
        [Fact]
        public void CalculatePrice_TicketForAge25()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 25,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal Discount40Precent = 240;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount40Precent, actual);
        }
        [Fact]
        public void CalculatePrice_TicketForAge26()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 26,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal BasePrice = 300;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(BasePrice, actual);
        }

        //граница скидок 64/65 лет
        [Fact]
        public void CalculatePrice_TicketForAge64()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 64,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal BasePrice = 300;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(BasePrice, actual);
        }
        [Fact]
        public void CalculatePrice_TicketForAge65()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 65,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            const decimal Discount50Precent = 250;
            var actual = calc.CalculatePrice(ticket);
            Assert.Equal(Discount50Precent, actual);
        }

        //проверка исключений
        [Fact]
        public void CalculatePrice_ExcrptionAgeLessThanZero()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = -1,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            //const decimal Discount50Precent = 250;
            //var actual = calc.CalculatePrice(ticket);
            //Assert.Equal(Discount50Precent, actual);
            Assert.Throws<ArgumentException>(
                ()=>calc.CalculatePrice(ticket)
                );
        }
        [Fact]
        public void CalculatePrice_ExcrptionAgeMoreThan120()
        {
            TicketPriceCalculator calc = new();
            TicketRequest ticket = new()
            {
                Age = 130,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };
            //const decimal Discount50Precent = 250;
            //var actual = calc.CalculatePrice(ticket);
            //Assert.Equal(Discount50Precent, actual);
            Assert.Throws<ArgumentException>(
                () => calc.CalculatePrice(ticket)
                );
        }
    }
}