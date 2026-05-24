namespace Lab8.Railway;

/// <summary>
/// Base class for domain entities with an identifier.
/// </summary>
public abstract class Entity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Entity"/> class.
    /// </summary>
    protected Entity(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be positive.");
        }

        Id = id;
    }

    /// <summary>
    /// Gets the entity identifier.
    /// </summary>
    public int Id { get; }
}

/// <summary>
/// Describes a searchable domain object.
/// </summary>
public interface ISearchable
{
    /// <summary>
    /// Checks whether the object matches a keyword.
    /// </summary>
    bool Matches(string keyword);
}

/// <summary>
/// Defines supported wagon seat classes.
/// </summary>
public enum SeatClass
{
    Platskart = 1,
    Coupe = 2,
    Lux = 3,
    Intercity = 4
}

/// <summary>
/// Defines booking statuses.
/// </summary>
public enum BookingStatus
{
    Active,
    Cancelled
}

/// <summary>
/// Represents a train with its route and wagons.
/// </summary>
public sealed class Train : Entity, ISearchable
{
    private readonly List<Wagon> wagons = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="Train"/> class.
    /// </summary>
    public Train(int id, string number, string name, string from, string to, DateTime departureTime)
        : base(id)
    {
        Number = RequireText(number, nameof(number));
        Name = RequireText(name, nameof(name));
        From = RequireText(from, nameof(from));
        To = RequireText(to, nameof(to));
        DepartureTime = departureTime;
    }

    /// <summary>
    /// Gets the train number.
    /// </summary>
    public string Number { get; }

    /// <summary>
    /// Gets the train name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the departure station.
    /// </summary>
    public string From { get; private set; }

    /// <summary>
    /// Gets the arrival station.
    /// </summary>
    public string To { get; private set; }

    /// <summary>
    /// Gets the departure date and time.
    /// </summary>
    public DateTime DepartureTime { get; private set; }

    /// <summary>
    /// Gets train wagons.
    /// </summary>
    public IReadOnlyList<Wagon> Wagons => wagons;

    /// <summary>
    /// Gets a value indicating whether train has active reservations.
    /// </summary>
    public bool HasActiveBookings => wagons.Any(wagon => wagon.HasReservedSeats);

    /// <summary>
    /// Gets total seat count.
    /// </summary>
    public int TotalSeats => wagons.Sum(wagon => wagon.SeatCount);

    /// <summary>
    /// Gets reserved seat count.
    /// </summary>
    public int ReservedSeats => wagons.Sum(wagon => wagon.ReservedSeats);

    /// <summary>
    /// Gets reserved seat percentage.
    /// </summary>
    public double ReservedPercent => TotalSeats == 0 ? 0 : ReservedSeats * 100.0 / TotalSeats;

    /// <summary>
    /// Updates train route data.
    /// </summary>
    public void UpdateInfo(string name, string from, string to, DateTime departureTime)
    {
        Name = RequireText(name, nameof(name));
        From = RequireText(from, nameof(from));
        To = RequireText(to, nameof(to));
        DepartureTime = departureTime;
    }

    /// <summary>
    /// Adds a wagon to the train.
    /// </summary>
    public void AddWagon(Wagon wagon)
    {
        ArgumentNullException.ThrowIfNull(wagon);

        if (wagons.Any(existing => existing.Number == wagon.Number))
        {
            throw new InvalidOperationException("A wagon with this number already exists.");
        }

        wagons.Add(wagon);
        wagons.Sort((left, right) => left.Number.CompareTo(right.Number));
    }

    /// <summary>
    /// Removes a wagon if it has no reservations.
    /// </summary>
    public void RemoveWagon(int wagonNumber)
    {
        Wagon wagon = GetWagon(wagonNumber);

        if (wagon.HasReservedSeats)
        {
            throw new InvalidOperationException("Cannot remove a wagon with reserved seats.");
        }

        wagons.Remove(wagon);
    }

    /// <summary>
    /// Gets a wagon by number.
    /// </summary>
    public Wagon GetWagon(int wagonNumber)
    {
        return wagons.FirstOrDefault(wagon => wagon.Number == wagonNumber)
            ?? throw new InvalidOperationException("Wagon was not found.");
    }

    /// <inheritdoc />
    public bool Matches(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return false;
        }

        string value = keyword.Trim();
        return Number.Contains(value, StringComparison.CurrentCultureIgnoreCase)
            || Name.Contains(value, StringComparison.CurrentCultureIgnoreCase)
            || From.Contains(value, StringComparison.CurrentCultureIgnoreCase)
            || To.Contains(value, StringComparison.CurrentCultureIgnoreCase);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"#{Id} | Train {Number} \"{Name}\" | {From} -> {To} | {DepartureTime:dd.MM.yyyy HH:mm}";
    }

    private static string RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Text value cannot be empty.", parameterName);
        }

        return value.Trim();
    }
}

/// <summary>
/// Represents a train wagon.
/// </summary>
public sealed class Wagon : Entity
{
    private readonly List<Seat> seats;

    /// <summary>
    /// Initializes a new instance of the <see cref="Wagon"/> class.
    /// </summary>
    public Wagon(int id, int number, int seatCount, SeatClass seatClass)
        : base(id)
    {
        if (number <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Wagon number must be positive.");
        }

        if (seatCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seatCount), "Seat count must be positive.");
        }

        Number = number;
        SeatClass = seatClass;
        seats = Enumerable.Range(1, seatCount).Select(number => new Seat(number)).ToList();
    }

    /// <summary>
    /// Gets the wagon number.
    /// </summary>
    public int Number { get; }

    /// <summary>
    /// Gets the wagon seat class.
    /// </summary>
    public SeatClass SeatClass { get; }

    /// <summary>
    /// Gets wagon seats.
    /// </summary>
    public IReadOnlyList<Seat> Seats => seats;

    /// <summary>
    /// Gets total seat count.
    /// </summary>
    public int SeatCount => seats.Count;

    /// <summary>
    /// Gets reserved seat count.
    /// </summary>
    public int ReservedSeats => seats.Count(seat => seat.IsReserved);

    /// <summary>
    /// Gets free seat count.
    /// </summary>
    public int FreeSeats => SeatCount - ReservedSeats;

    /// <summary>
    /// Gets a value indicating whether wagon has reservations.
    /// </summary>
    public bool HasReservedSeats => ReservedSeats > 0;

    /// <summary>
    /// Gets reserved seat percentage.
    /// </summary>
    public double ReservedPercent => ReservedSeats * 100.0 / SeatCount;

    /// <summary>
    /// Gets a seat by number.
    /// </summary>
    public Seat GetSeat(int seatNumber)
    {
        return seats.FirstOrDefault(seat => seat.Number == seatNumber)
            ?? throw new InvalidOperationException("Seat was not found.");
    }
}

/// <summary>
/// Represents a seat inside a wagon.
/// </summary>
public sealed class Seat
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Seat"/> class.
    /// </summary>
    public Seat(int number)
    {
        Number = number;
    }

    /// <summary>
    /// Gets the seat number.
    /// </summary>
    public int Number { get; }

    /// <summary>
    /// Gets active booking identifier.
    /// </summary>
    public int? BookingId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether seat is reserved.
    /// </summary>
    public bool IsReserved => BookingId.HasValue;

    /// <summary>
    /// Reserves the seat.
    /// </summary>
    public void Reserve(int bookingId)
    {
        if (IsReserved)
        {
            throw new InvalidOperationException("Seat is already reserved.");
        }

        BookingId = bookingId;
    }

    /// <summary>
    /// Releases the seat.
    /// </summary>
    public void Release()
    {
        if (!IsReserved)
        {
            throw new InvalidOperationException("Seat is already free.");
        }

        BookingId = null;
    }
}

/// <summary>
/// Represents a passenger seat booking.
/// </summary>
public sealed class Booking : Entity, ISearchable
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Booking"/> class.
    /// </summary>
    public Booking(int id, string passengerName, string passengerPhone, Train train, Wagon wagon, Seat seat, DateOnly bookingDate)
        : base(id)
    {
        PassengerName = RequireText(passengerName, nameof(passengerName));
        PassengerPhone = RequireText(passengerPhone, nameof(passengerPhone));
        Train = train;
        Wagon = wagon;
        Seat = seat;
        BookingDate = bookingDate;
        Status = BookingStatus.Active;
    }

    /// <summary>
    /// Gets passenger full name.
    /// </summary>
    public string PassengerName { get; private set; }

    /// <summary>
    /// Gets passenger phone.
    /// </summary>
    public string PassengerPhone { get; private set; }

    /// <summary>
    /// Gets the booked train.
    /// </summary>
    public Train Train { get; }

    /// <summary>
    /// Gets the booked wagon.
    /// </summary>
    public Wagon Wagon { get; private set; }

    /// <summary>
    /// Gets the booked seat.
    /// </summary>
    public Seat Seat { get; private set; }

    /// <summary>
    /// Gets booking date.
    /// </summary>
    public DateOnly BookingDate { get; }

    /// <summary>
    /// Gets booking status.
    /// </summary>
    public BookingStatus Status { get; private set; }

    /// <summary>
    /// Gets a value indicating whether booking is active.
    /// </summary>
    public bool IsActive => Status == BookingStatus.Active;

    /// <summary>
    /// Cancels the booking.
    /// </summary>
    public void Cancel()
    {
        EnsureActive();
        Seat.Release();
        Status = BookingStatus.Cancelled;
    }

    /// <summary>
    /// Changes passenger data.
    /// </summary>
    public void ChangePassenger(string passengerName, string passengerPhone)
    {
        EnsureActive();
        PassengerName = RequireText(passengerName, nameof(passengerName));
        PassengerPhone = RequireText(passengerPhone, nameof(passengerPhone));
    }

    /// <summary>
    /// Changes the booked seat.
    /// </summary>
    public void ChangeSeat(Wagon newWagon, Seat newSeat)
    {
        EnsureActive();

        if (newSeat.IsReserved)
        {
            throw new InvalidOperationException("New seat is already reserved.");
        }

        Seat.Release();
        newSeat.Reserve(Id);
        Wagon = newWagon;
        Seat = newSeat;
    }

    /// <summary>
    /// Checks whether booking was created on the date.
    /// </summary>
    public bool HasDate(DateOnly date)
    {
        return BookingDate == date;
    }

    /// <inheritdoc />
    public bool Matches(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return false;
        }

        string value = keyword.Trim();
        return PassengerName.Contains(value, StringComparison.CurrentCultureIgnoreCase)
            || PassengerPhone.Contains(value, StringComparison.CurrentCultureIgnoreCase)
            || Train.Matches(value);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"Booking #{Id} | {PassengerName}, {PassengerPhone} | train {Train.Number}, wagon {Wagon.Number}, seat {Seat.Number} | {BookingDate:dd.MM.yyyy} | {Status}";
    }

    private void EnsureActive()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("Cancelled booking cannot be changed.");
        }
    }

    private static string RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Text value cannot be empty.", parameterName);
        }

        return value.Trim();
    }
}

/// <summary>
/// Provides railway cash desk operations.
/// </summary>
public sealed class RailwayCashDesk
{
    private readonly List<Train> trains = new();
    private readonly List<Booking> bookings = new();
    private int nextTrainId = 1;
    private int nextBookingId = 1;

    /// <summary>
    /// Gets all trains.
    /// </summary>
    public IReadOnlyList<Train> Trains => trains;

    /// <summary>
    /// Gets all bookings.
    /// </summary>
    public IReadOnlyList<Booking> Bookings => bookings;

    /// <summary>
    /// Adds a train.
    /// </summary>
    public Train AddTrain(string number, string name, string from, string to, DateTime departureTime)
    {
        if (trains.Any(train => train.Number.Equals(number.Trim(), StringComparison.CurrentCultureIgnoreCase)))
        {
            throw new InvalidOperationException("Train with this number already exists.");
        }

        Train train = new(nextTrainId++, number, name, from, to, departureTime);
        trains.Add(train);
        return train;
    }

    /// <summary>
    /// Removes a train if it has no active bookings.
    /// </summary>
    public void RemoveTrain(int trainId)
    {
        Train train = GetTrain(trainId);

        if (train.HasActiveBookings)
        {
            throw new InvalidOperationException("Cannot remove a train with active bookings.");
        }

        trains.Remove(train);
    }

    /// <summary>
    /// Gets a train by identifier.
    /// </summary>
    public Train GetTrain(int trainId)
    {
        return trains.FirstOrDefault(train => train.Id == trainId)
            ?? throw new InvalidOperationException("Train was not found.");
    }

    /// <summary>
    /// Adds a booking.
    /// </summary>
    public Booking AddBooking(string passengerName, string passengerPhone, int trainId, int wagonNumber, int seatNumber, DateOnly bookingDate)
    {
        Train train = GetTrain(trainId);
        Wagon wagon = train.GetWagon(wagonNumber);
        Seat seat = wagon.GetSeat(seatNumber);

        if (seat.IsReserved)
        {
            throw new InvalidOperationException("Selected seat is already reserved.");
        }

        Booking booking = new(nextBookingId++, passengerName, passengerPhone, train, wagon, seat, bookingDate);
        seat.Reserve(booking.Id);
        bookings.Add(booking);
        return booking;
    }

    /// <summary>
    /// Cancels a booking.
    /// </summary>
    public void CancelBooking(int bookingId)
    {
        GetBooking(bookingId).Cancel();
    }

    /// <summary>
    /// Changes the booked seat.
    /// </summary>
    public void ChangeBookingSeat(int bookingId, int wagonNumber, int seatNumber)
    {
        Booking booking = GetBooking(bookingId);
        Wagon wagon = booking.Train.GetWagon(wagonNumber);
        Seat seat = wagon.GetSeat(seatNumber);
        booking.ChangeSeat(wagon, seat);
    }

    /// <summary>
    /// Gets a booking by identifier.
    /// </summary>
    public Booking GetBooking(int bookingId)
    {
        return bookings.FirstOrDefault(booking => booking.Id == bookingId)
            ?? throw new InvalidOperationException("Booking was not found.");
    }

    /// <summary>
    /// Searches trains by keyword.
    /// </summary>
    public IEnumerable<Train> SearchTrains(string keyword)
    {
        return trains.Where(train => train.Matches(keyword));
    }

    /// <summary>
    /// Searches bookings by date.
    /// </summary>
    public IEnumerable<Booking> SearchBookingsByDate(DateOnly date)
    {
        return bookings.Where(booking => booking.HasDate(date));
    }
}
