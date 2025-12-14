using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPITesting.Model
{
    public class BookingID
    {
        [JsonProperty("bookingid")]
        public int bookingid { get; set; }
    }
}
