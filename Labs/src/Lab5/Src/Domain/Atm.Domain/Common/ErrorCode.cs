namespace Atm.Domain.Common;

public enum ErrorCode
{
    Unknown = 0,

    InvalidArgument,
    InvalidCredentials,

    Unauthorized,
}