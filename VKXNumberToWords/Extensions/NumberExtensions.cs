using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VKXNumberToWords.Services;

namespace VKXNumberToWords.Extensions
{
    public static class VKXNumberExtensions
    {
        public static string ToVietnameseWords(this long number)
        {
            return VKXNumberReader.ToWords(number);
        }

        public static string ToVietnameseMoney(this long number)
        {
            return $"{VKXNumberReader.ToWords(number)} đồng";
        }
    }
}