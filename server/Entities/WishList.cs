using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace server.Entities
{
    public class WishList
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public ICollection<WishListItem>? WishListItems { get; set; }
    }
}
