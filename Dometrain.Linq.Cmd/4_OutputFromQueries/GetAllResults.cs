using Dometrain.Linq.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dometrain.Linq.Cmd._4_OutputFromQueries
{
    public class GetAllResults : QueryRunner
    {
        public override void Run()
        {
            
        }

        /// <summary>
        /// Just iterate over an IEnumerable to get the results.
        /// </summary>
        private void LoopOverResults()
        {
            var sourceMovies = Repository.GetAllMovies();

            var query = sourceMovies
                .Where(IsSpiderManMovie);

            foreach (var movie in query)
            {
                Console.WriteLine(movie);
            }
        }

        /// <summary>
        /// Input interface = output interface.
        /// </summary>
        private void LoopOverQueryableResults()
        {
            var sourceMovies = Repository.GetAllMoviesAsQueryable();

            var query = sourceMovies
                .Where(movie => IsSpiderManMovie(movie));

            foreach (var movie in query)
            {
                Console.WriteLine(movie);
            }
        }
        
        /// <summary>
        /// Materializing to a collection type is pretty common too.
        /// </summary>
        private void ResultAsGenericList()
        {
            var sourceMovies = Repository.GetAllMovies();

            var query = sourceMovies
                .Where(IsSpiderManMovie);

            var result = query.ToList();

            PrintAll(result);
        }

        /// <summary>
        /// Apart from lists, there are many collection types to choose from.
        /// </summary>
        private void ResultAsArray()
        {
            var sourceMovies = Repository.GetAllMovies();

            var query = sourceMovies
                .Where(IsSpiderManMovie);

            var result = query.ToArray();

            PrintAll(result);
        }

        /// <summary>
        /// Getting the results out as a dictionary is just a tiny bit different.
        /// </summary>
        private void ResultAsDictionary()
        {
            var sourceMovies = Repository.GetAllMovies();

            var query = sourceMovies
                .Where(IsSpiderManMovie);

            var result = query.ToDictionary(
                movie => movie.MovieId,
                movie => movie.Name);

            foreach (var movieId in result.Keys)
            {
                Console.WriteLine(result[movieId]);
            }
        }

        private static bool IsSpiderManMovie(Movie movie)
        {
            return movie.Name.Contains("Spider-Man");
        }
    }
}
