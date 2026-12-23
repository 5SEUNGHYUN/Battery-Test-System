using Monitor.userclass;
using System;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    public class UserModel
    {
        [Key]
        public long UserKey { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string AccessToken { get; set; }
        public string FloorId { get; set; }
        public string BayId { get; set; }
        public DateTime Date { get; set; }

        [EnumDataType(typeof(Role))]
        public Role Role { get; set; }
    }
}
