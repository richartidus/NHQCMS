using System;

namespace Nato.Cms.Common
{
    public static class NumberOrdinal
    {
        /// <summary>
        /// Code stolen from this stackoverflow: http://stackoverflow.com/questions/69262/is-there-an-easy-way-in-net-to-get-st-nd-rd-and-th-endings-for-number
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static string Ordinal(int number)
        {
            string suffix = string.Empty;

            int ones = number % 10;
            int tens = (int)Math.Floor(number / 10M) % 10;

            if (tens == 1)
            {
                suffix = "th";
            }
            else
            {
                switch (ones)
                {
                    case 1:
                        suffix = "st";
                        break;

                    case 2:
                        suffix = "nd";
                        break;

                    case 3:
                        suffix = "rd";
                        break;

                    default:
                        suffix = "th";
                        break;
                }
            }

            return string.Format("{0}{1}", number, suffix);
        }
    }
}
