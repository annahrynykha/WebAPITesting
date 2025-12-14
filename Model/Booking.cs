using Newtonsoft.Json;
using TechTalk.SpecFlow;

namespace WebAPITesting.Model
{
    public class Booking
    {
        [JsonProperty("firstname")]
        public string FirstName { get; set; }

        [JsonProperty("lastname")]
        public string LastName { get; set; }

        [JsonProperty("totalprice")]
        public int TotalPrice { get; set; }

        [JsonProperty("depositpaid")]
        public bool Depositpaid { get; set; }

        [JsonProperty("bookingdates")]
        public BookingDates BookingDates { get; set; }

        [JsonProperty("additionalneeds")]
        public string AdditionalNeeds { get; set; }

        public override string ToString()
        {
            return $"Name: {FirstName} {LastName},\nPrice: ${TotalPrice},\n" +
                $"Deposit Paid: {Depositpaid},\nDates: ({BookingDates}),\nNeeds: '{AdditionalNeeds}'";
        }

        public Booking (Table dataTable)
        {
            var data = GetDictionary(dataTable);
            FirstName = data["firstname"];
            LastName = data["lastname"];
            TotalPrice = Convert.ToInt16(data["totalprice"]);
            Depositpaid = Convert.ToBoolean(data["depositpaid"]);
            BookingDates = new BookingDates(data["checkin"], data["checkout"]);
            AdditionalNeeds = data["additionalneeds"];
        }

        [JsonConstructor]
        public Booking (string firstname, string lastname, int totalprice, bool depositpaid, BookingDates bookingdates, string additionalneeds)
        {
            FirstName = firstname;
            LastName = lastname;
            TotalPrice = totalprice;
            Depositpaid = depositpaid;
            BookingDates = bookingdates;
            AdditionalNeeds = additionalneeds;
        }

        private static Dictionary<string, string> GetDictionary(Table dataTable)
        {
            Dictionary<string,string> dict = [];

            foreach(TableRow row in dataTable.Rows)
            {
                dict.Add(row[0],row[1]);
            }

            return dict;
        }
    }

    public class BookingDates
    {
        [JsonProperty("checkin")]
        public DateOnly Checkin { get; set; }

        [JsonProperty("checkout")]
        public DateOnly Checkout { get; set; }

        public override string ToString()
        {
            return $"Checkin: {Checkin.ToShortDateString()}, Checkout: {Checkout.ToShortDateString()}";
        }

        public BookingDates(string checkin, string checkout) 
        {
            Checkin = DateOnly.Parse(checkin);
            Checkout = DateOnly.Parse(checkout);
        }
    }

    public class BookingWithId
    {
        public int Bookingid { get; set; }
        public Booking booking { get; set; }
    }
}
