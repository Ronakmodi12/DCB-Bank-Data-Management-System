using System;

namespace RBI_DataEntry
{
    public static class PublicClass
    {
        public static bool firsttime;

        public static string labelstring;

        public static string Location;

        static PublicClass()
        {
            PublicClass.firsttime = true;
            PublicClass.Location = "";
        }
    }
}