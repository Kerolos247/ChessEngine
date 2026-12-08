using System;
using System.Collections.Generic;

namespace chess.Models;

public record SignupRequestDto(
    string Username,
    string Email,
    string Password
);

public record LoginRequestDto(
    string UsernameOrEmail,
    string Password
);

public record AuthResponseDto(
    bool Succeeded,
    string? Token = null,
    DateTime? ExpiresAtUtc = null,
    Guid? UserId = null,
    string? Username = null,
    string? ErrorMessage = null
);

public record MatchResponseDto(
    Guid Id,
    string Result,
    string Mode,
    DateTime PlayedAtUtc
)
{
    public string FormattedDate => PlayedAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
}

public record PagedMatchesResponseDto(
    List<MatchResponseDto> Items,
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages,
    bool HasPreviousPage,
    bool HasNextPage
);

public record CreateMatchRequestDto(
    string Result,
    string Mode
);

public record UnsolvedPuzzleResponseDto(
    Guid PuzzleId,
    string FenBoardState,
    string SolutionMoves
);

public record SolvedPuzzleItemDto(
    Guid PuzzleId,
    string FenBoardState,
    string SolutionMoves,
    DateTime SolvedAtUtc
)
{
    public string ShortPuzzleId => PuzzleId.ToString()[..8].ToUpperInvariant();
    public string FormattedSolvedAt => SolvedAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
}
