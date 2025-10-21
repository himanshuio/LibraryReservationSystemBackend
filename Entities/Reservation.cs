namespace LibraryReservationSystemAPI.Entities
{
    public class Reservation
    {
        public int Id { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public int BookId { get; set; }

        // Reservation Info
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // Navigation Properties
        public User? User { get; set; }
        public Book? Book { get; set; }
    }

}
