namespace WatchList.Common
{
    public static class EntityValidationConstants
    {
        public static class Movie
        {
            public const int TitleMinLength = 1;
            public const int TitleMaxLength = 100;

            public const int DescriptionMinLength = 10;
            public const int DescriptionMaxLength = 3000;

            public const int ImageUrlMaxLength = 2048;

            public const int DurationMinValue = 1;
            public const int DurationMaxValue = 1000;
        }
        public static class Genre
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 30;
        }
        public static class Director
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 747;
        }
        public static class Review
        {
            public const int ContentMinLength = 10;
            public const int ContentMaxLength = 5000;

            public const int RatingMinValue = 1;
            public const int RatingMaxValue = 10;
        }
        public static class ApplicationUser
        {
            public const int DisplayNameMinLength = 3;
            public const int DisplayNameMaxLength = 30;
        }
    }
}