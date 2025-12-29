using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VKXNumberToWords.Services
{
    public static class VKXNumberReader
    {
        private static readonly string[] ChuSo =
        {
        "không", "một", "hai", "ba", "bốn",
        "năm", "sáu", "bảy", "tám", "chín"
        };

        private static readonly string[] DonVi =
        {
            "",
            " nghìn",
            " triệu",
            " tỷ",
            " nghìn tỷ",
            " triệu tỷ",
            " tỷ tỷ"
        };

        public static string ToWords(long number)
        {
            if (number == 0) return "không";
            if (number < 0) return "âm " + ToWords(Math.Abs(number));

            string result = "";
            int donViIndex = 0;

            while (number > 0)
            {
                int baSo = (int)(number % 1000);
                if (baSo > 0)
                {
                    result = ReadThreeDigits(baSo) + DonVi[donViIndex] + " " + result;
                }

                number /= 1000;
                donViIndex++;
            }

            return result.Trim();
        }

        private static string ReadThreeDigits(int number)
        {
            int tram = number / 100;
            int chuc = (number % 100) / 10;
            int donvi = number % 10;

            string result = "";

            if (tram > 0)
            {
                result += ChuSo[tram] + " trăm";
                if (chuc == 0 && donvi > 0)
                    result += " lẻ";
            }

            if (chuc > 1)
            {
                result += " " + ChuSo[chuc] + " mươi";

                if (donvi == 1)
                    result += " mốt";
                else if (donvi == 4)
                    result += " tư";
                else if (donvi == 5)
                    result += " lăm";
                else if (donvi > 0)
                    result += " " + ChuSo[donvi];
            }
            else if (chuc == 1)
            {
                result += " mười";

                if (donvi == 5)
                    result += " lăm";
                else if (donvi > 0)
                    result += " " + ChuSo[donvi];
            }
            else if (chuc == 0 && donvi > 0)
            {
                result += " " + ChuSo[donvi];
            }

            return result.Trim();
        }
    }
}