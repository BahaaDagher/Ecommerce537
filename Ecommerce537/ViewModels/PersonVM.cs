using Ecommerce537.Models;

namespace Ecommerce537.ViewModels
{
    public class PersonVM
    {
        public IEnumerable<Person> Persons {  get; set; }
        public int Count {  get; set; }
    }
}
