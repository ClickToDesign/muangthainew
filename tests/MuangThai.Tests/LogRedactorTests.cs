using MuangThai.Web.Utilities;

namespace MuangThai.Tests;

public class LogRedactorTests
{
    [Fact]
    public void Redact_MasksPersonalFields_KeepsBusinessFields()
    {
        var r = LogRedactor.Redact("{\"PropId\":\"123\",\"CustName\":\"สมชาย ใจดี\",\"IDCard\":\"1234567890123\",\"Email\":\"a@b.com\",\"Premium\":22500.5,\"Nested\":{\"Mobile\":\"0812345678\",\"Status\":\"OK\"}}");
        Assert.Contains("\"PropId\":\"123\"", r);
        Assert.Contains("\"Premium\":22500.5", r);
        Assert.Contains("\"Status\":\"OK\"", r);
        Assert.DoesNotContain("สมชาย", r);
        Assert.DoesNotContain("1234567890123", r);
        Assert.DoesNotContain("a@b.com", r);
        Assert.DoesNotContain("0812345678", r);
    }

    [Fact]
    public void Redact_NestedJsonString_AndPlainText()
    {
        var inner = "{\\\"FirstName\\\":\\\"Somchai\\\",\\\"Amt\\\":5}";
        var r = LogRedactor.Redact("{\"JsonData\":\"" + inner + "\"}");
        Assert.DoesNotContain("Somchai", r);
        Assert.Contains("Amt", r);
        Assert.DoesNotContain("x@y.org", LogRedactor.Redact("error for x@y.org id 1103700012345"));
        Assert.DoesNotContain("1103700012345", LogRedactor.Redact("error for x@y.org id 1103700012345"));
    }

    [Fact]
    public void Redact_MailPayload_HidesRecipients() =>
        Assert.DoesNotContain("c@d.com", LogRedactor.Redact("{\"Form\":\"a@b.com\",\"To\":\"c@d.com\",\"Subject\":\"hi\",\"Body\":\"secret\"}"));
}
