// HelpSphere.Infrastructure/Common/TrackingIdGenerator.cs
using System.Security.Cryptography;
using HelpSphere.Application.Interfaces.Services;

namespace HelpSphere.Infrastructure.Common;

public class TrackingIdGenerator : ITrackingIdGenerator
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ0123456789";

    public string Generate()
    {
        Span<char> segment1 = stackalloc char[3];
        Span<char> segment2 = stackalloc char[3];
        Span<char> segment3 = stackalloc char[4];

        FillRandom(segment1);
        FillRandom(segment2);
        FillRandom(segment3);

        return $"{new string(segment1)}-{new string(segment2)}-{new string(segment3)}";
    }

    private static void FillRandom(Span<char> destination)
    {
        for (var i = 0; i < destination.Length; i++)
            destination[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
    }
}