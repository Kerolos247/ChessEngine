using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;
using System.Windows.Controls;
using System.Drawing; // محتفظين بها إذا كنت تحتاجها لأمور أخرى
using ChessDotNet;

namespace chess.Core
{
    public static class ChessCoordinates
    {
        public static string ToSquare(int row, int col)
        {
            return $"{(char)('a' + col)}{8 - row}";
        }

        public static (int row, int col) FromSquare(string square)
        {
            int col = square[0] - 'a';
            int row = 8 - (square[1] - '0');
            return (row, col);
        }

        // تم تعديل نوع الإرجاع وتحديد البنية التابعة لـ WPF بدقة لمنع الخطأ
        public static System.Windows.Point SquareToCanvasPixels(string square)
        {
            // استخدام الدالة القديمة الخاصة بك لجلب الصف والعمود
            var (row, col) = FromSquare(square);

            // مساحة رقعتك 500 بكسل، مقسمة على 8 مربعات
            double tileSize = 62.5;

            // حساب النقطة في منتصف المربع تماماً بالبكسل
            double x = (col * tileSize) + (tileSize / 2);
            double y = (row * tileSize) + (tileSize / 2);

            // استخدام النوع المباشر لـ WPF الذي يقبل الـ double
            return new System.Windows.Point(x, y);
        }

        public static string? GetKingSquare(Player player, TextBlock[,] blocks)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string sq = $"{(char)('a' + c)}{8 - r}";
                    string piece = blocks[r, c].Text;
                    if (player == Player.White && piece == "♔")
                        return sq;

                    if (player == Player.Black && piece == "♚")
                        return sq;
                }
            }
            return null;
        }
    }
}