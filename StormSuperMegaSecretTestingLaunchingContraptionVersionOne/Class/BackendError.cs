using System;
using System.Net;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class
{
    public class BackendException : Exception
    {
        public HttpStatusCode? StatusCode { get; }
        public ErrorMessage? Error { get; }   // null if the body couldn't be parsed
        public string? RawBody { get; }

        public string? ErrorCode => Error?.errorCode;
        public int? NumericErrorCode => Error?.numericErrorCode;

        public BackendException(HttpStatusCode? statusCode, ErrorMessage? error, string? rawBody, Exception? inner = null)
            : base(error?.errorMessage ?? DefaultMessage(statusCode), inner)
        {
            StatusCode = statusCode;
            Error = error;
            RawBody = rawBody;
        }

        // for when we never got a response at all, (502 or timeout or wtv)
        public BackendException(string message, Exception? inner = null) : base(message, inner) { }

        private static string DefaultMessage(HttpStatusCode? status) => status is null ? "Couldn't reach the backend." : $"The backend returned {(int)status} ({status}).";
        public override string ToString() => $"[{(int?)StatusCode} {ErrorCode} / {NumericErrorCode}] {Message}";
    }
}