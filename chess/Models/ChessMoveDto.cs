using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chess.Models
{
    public record ChessMoveDto(string RoomCode, string From, string To, string? Promotion);
}

