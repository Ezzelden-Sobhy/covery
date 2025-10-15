using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.CustomNotification
{
    public class FcmRequest
    {
        public Message message { get; set; }
    }

    public class Message
    {
        public string topic { get; set; }
        public string token { get; set; }
        public Notification notification { get; set; }
        public Data data { get; set; }
        public Android android { get; set; }
        public Apns apns { get; set; }
    }

    public class Notification
    {
        public string title { get; set; }
        public string body { get; set; }
    }

    public class Data
    {
        public string story_id { get; set; }
    }

    public class Android
    {
        public AndroidNotification notification { get; set; }
    }

    public class AndroidNotification
    {
        public string click_action { get; set; }
    }

    public class Apns
    {
        public Payload payload { get; set; }
    }

    public class Payload
    {
        public Aps aps { get; set; }
    }

    public class Aps
    {
        public string category { get; set; }
    }

}
