using System;

namespace AkademiQMongoDb.Dtos.SubscribeDto
{
    public class GetSubscribeByIdDto
    {
        public string SubscribeId { get; set; }
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
