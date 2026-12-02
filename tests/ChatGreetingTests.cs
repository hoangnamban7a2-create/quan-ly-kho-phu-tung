using AutoPartsManagement.Services.Common;

namespace AutoPartsManagement.Tests;

/// <summary>Bot nhận ra lời chào, kể cả khi khách gõ sai hoặc kéo dài chữ.</summary>
public class ChatGreetingTests
{
    [Theory(DisplayName = "Chat: nhận ra lời chào (kể cả gõ sai)")]
    [InlineData("helo")]
    [InlineData("Hello shop")]
    [InlineData("hellu")]
    [InlineData("hii")]
    [InlineData("hi ad")]
    [InlineData("Chào shop")]
    [InlineData("xin chào")]
    [InlineData("alooo")]
    [InlineData("shop ơi")]
    [InlineData("chào buổi sáng")]
    public void Greeting_IsRecognized(string text)
    {
        Assert.True(ChatText.IsGreeting(ChatText.Normalize(text)));
    }

    [Theory(DisplayName = "Chat: câu hỏi phụ tùng không bị nhầm là lời chào")]
    [InlineData("má phanh vios")]
    [InlineData("lò xo giảm xóc")]
    [InlineData("bugi bao nhiêu tiền")]
    [InlineData("hệ thống phanh")]
    public void ProductQuestion_IsNotGreeting(string text)
    {
        Assert.False(ChatText.IsGreeting(ChatText.Normalize(text)));
    }

    [Fact(DisplayName = "Chat: 'helo' được chuẩn hóa thành 'hello'")]
    public void Helo_NormalizesToHello()
    {
        Assert.Equal("hello", ChatText.Normalize("helo"));
    }
}
