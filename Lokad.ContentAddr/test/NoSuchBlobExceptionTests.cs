using Xunit;

namespace Lokad.ContentAddr.Tests;

public sealed class NoSuchBlobExceptionTests
{
    private static readonly Hash Sample = Hash.FromBytes(new byte[32]);

    [Fact]
    public void Message_without_location()
    {
        var e = new NoSuchBlobException("realm", Sample);
        Assert.Equal($"Blob {Sample} not found in realm 'realm'.", e.Message);
    }

    [Fact]
    public void Message_with_location()
    {
        var e = new NoSuchBlobException("realm", Sample, "somewhere");
        Assert.Equal($"Blob {Sample} not found in realm 'realm'.\nAt: somewhere", e.Message);
    }
}
