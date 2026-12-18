using Dometrain.Linq.Data.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dometrain.Linq.Cmd._6_CheckingContents
{
    public class CheckingForSingleItem : QueryRunner
    {
        public override void Run()
        {
            //CheckIfItemIsPresent();
            //CheckIfItemIsPresentByComparer();
        }

        /// <summary>
        /// Check if an item exists in a source.
        /// </summary>
        void CheckIfItemIsPresent()
        {
            var blackWidow = Repository.GetByName("Black Widow");

            var sourceMovies = Repository.GetAllMovies();

            var isMoviePresent = sourceMovies.Contains(blackWidow);

            Console.WriteLine(isMoviePresent);
        }

        /// <summary>
        /// Check if an item exists in a source.
        /// </summary>
        void CheckIfItemIsPresentByComparer()
        {
            var blackWindow = new Movie
            {
                MovieId = Guid.NewGuid(),
                Name = "Black Widow",
                ReleaseDate = DateOnly.MinValue
            };

            var sourceMovies = Repository.GetAllMovies();

            var result = sourceMovies
                .Contains(blackWindow, new MovieComparer());

            Console.WriteLine(result);
        }
    }

    class MovieComparer : IEqualityComparer<Movie>
    {
        public bool Equals(Movie? x, Movie? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (ReferenceEquals(x, null)) return false;
            if (ReferenceEquals(y, null)) return false;
            if (x.GetType() != y.GetType()) return false;
            return x.Name == y.Name;
        }

        public int GetHashCode([DisallowNull] Movie obj)
        {
            return obj.Name.GetHashCode();
        }
    }
}
