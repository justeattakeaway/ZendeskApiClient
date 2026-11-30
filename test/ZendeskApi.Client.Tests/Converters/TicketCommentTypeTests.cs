using Newtonsoft.Json;
using Xunit;
using ZendeskApi.Client.Models;

namespace ZendeskApi.Client.Tests.Converters
{
    public class TicketCommentTypeTests
    {
        [Theory]
        [InlineData("Unknown")]
        [InlineData("Comment")]
        [InlineData("VoiceComment")]
        [InlineData("TpeVoiceComment")]
        public void TicketComment_Should_DeserializeType(string type)
        {
            var json = "{\"type\":\"" + type + "\",\"body\":\"hello\"}";

            var comment = JsonConvert.DeserializeObject<TicketComment>(json);

            Assert.Equal(type, comment.Type.ToString());
        }
    }
}
