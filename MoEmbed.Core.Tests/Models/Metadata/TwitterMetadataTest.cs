using MoEmbed.Providers;

using System;

namespace MoEmbed.Models.Metadata
{
    public class TwitterMetadataTest
    {
        [Test]
        [Arguments(
            463440424141459456L,
            "U.S. Department of the Interior (@Interior)",
            "https://pbs.twimg.com/profile_images/432081479/DOI_LOGO_200x200.jpg",
            "Sunsets don't get much better than this one over @GrandTetonNPS. #nature #sunset"
            )]
        public async Task FetchAsyncTest(long tweetId, string expectedDisplayName, string expectedProfileImageUrl, string expectedDescription)
        {
            var uri = $"https://twitter.com/Interior/status/{tweetId}";
            var target = new TwitterMetadataProvider().GetMetadata(
                new ConsumerRequest(new Uri(uri)));

            var data = await target.FetchAsync(
                            new RequestContext(
                                new MetadataService(),
                                new ConsumerRequest(new Uri(uri))));

            await Assert.That(data.Title).IsEqualTo(expectedDisplayName);
            await Assert.That(data.MetadataImage.Thumbnail.Url).IsEqualTo(expectedProfileImageUrl);
            await Assert.That(data.Description).IsEqualTo(expectedDescription);
        }

        [Test]
        [Arguments(
            1608046425149177856L,
            "https://x.com/supermomonga/status/1608046425149177856/photo/1",
            "https://pbs.twimg.com/media/FlDtq9fakAIHeKj.jpg?name=orig"
            )]
        public async Task SingleImageTest(long tweetId, string expectedLocation, string expectedRawUrl)
        {
            var uri = $"https://twitter.com/supermomonga/status/{tweetId}";
            var target = new TwitterMetadataProvider().GetMetadata(
                new ConsumerRequest(new Uri(uri)));

            var data = await target.FetchAsync(
                            new RequestContext(
                                new MetadataService(),
                                new ConsumerRequest(new Uri(uri))));

            await Assert.That(data.Medias.Count).IsEqualTo(1);
            await Assert.That(data.Medias[0].Location).IsEqualTo(expectedLocation);
            await Assert.That(data.Medias[0].RawUrl).IsEqualTo(expectedRawUrl);
        }

        [Test]
        [Arguments(
                463440424141459456L,
                "U.S. Department of the Interior (@Interior)",
                "https://pbs.twimg.com/profile_images/432081479/DOI_LOGO_200x200.jpg",
                "Sunsets don't get much better than this one over @GrandTetonNPS. #nature #sunset"
                )]
        public async Task XComFetchAsyncTest(long tweetId, string expectedDisplayName, string expectedProfileImageUrl, string expectedDescription)
        {
            var uri = $"https://x.com/Interior/status/{tweetId}";
            var target = new TwitterMetadataProvider().GetMetadata(
                new ConsumerRequest(new Uri(uri)));

            var data = await target.FetchAsync(
                            new RequestContext(
                                new MetadataService(),
                                new ConsumerRequest(new Uri(uri))));

            await Assert.That(data.Title).IsEqualTo(expectedDisplayName);
            await Assert.That(data.MetadataImage.Thumbnail.Url).IsEqualTo(expectedProfileImageUrl);
            await Assert.That(data.Description).IsEqualTo(expectedDescription);
        }

        [Test]
        [Arguments(
            "https://video.twimg.com/amplify_video/2103661029830045696/vid/avc1/3840x2026/gWuTqRj13mjZk1Ir.mp4?tag=29",
            "https://video.fxtwitter.com/amplify_video/2103661029830045696/vid/avc1/3840x2026/gWuTqRj13mjZk1Ir.mp4?tag=29")]
        [Arguments(
            "https://video-s.twimg.com/amplify_video/123/vid/avc1/1280x720/abc.mp4",
            "https://video.fxtwitter.com/amplify_video/123/vid/avc1/1280x720/abc.mp4")]
        [Arguments(
            "https://pbs.twimg.com/media/FlDtq9fakAIHeKj.jpg?name=orig",
            "https://pbs.twimg.com/media/FlDtq9fakAIHeKj.jpg?name=orig")]
        public async Task ToFxTwitterVideoUrlTest(string input, string expected)
        {
            await Assert.That(TwitterMetadata.ToFxTwitterVideoUrl(input)).IsEqualTo(expected);
        }

        [Test]
        public async Task VideoFetchTest()
        {
            const long tweetId = 2103662195196535182L;
            var uri = $"https://x.com/realDonaldTrump/status/{tweetId}";
            var target = new TwitterMetadataProvider().GetMetadata(
                new ConsumerRequest(new Uri(uri)));

            var data = await target.FetchAsync(
                            new RequestContext(
                                new MetadataService(),
                                new ConsumerRequest(new Uri(uri))));

            await Assert.That(data.Medias.Count).IsEqualTo(1);
            await Assert.That(data.Medias[0].Type).IsEqualTo(MediaTypes.Video);
            await Assert.That(data.Medias[0].Location).IsEqualTo(
                "https://x.com/realDonaldTrump/status/2103662195196535182/video/1");
            await Assert.That(data.Medias[0].RawUrl).IsEqualTo(
                "https://video.fxtwitter.com/amplify_video/2103661029830045696/vid/avc1/3840x2026/gWuTqRj13mjZk1Ir.mp4?tag=29");
        }
    }
}
