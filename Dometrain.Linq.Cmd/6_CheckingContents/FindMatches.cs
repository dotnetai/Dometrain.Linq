using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dometrain.Linq.Cmd._6_CheckingContents
{
    public class FindMatches : QueryRunner
    {
        public override void Run()
        {
            //CheckIfMatchIsPresent();
            //CheckIfAllItemsMatch();
        }

        /// <summary>
        /// Check if there is at least one item that matches the criteria
        /// </summary>
        void CheckIfMatchIsPresent()
        {
            var sourceMovies = Repository.GetAllMovies();

            var isBlackWidowPresent = sourceMovies
                .Any(movie => movie.Name == "Black Widow");

            Console.WriteLine(isBlackWidowPresent);
        }

        /// <summary>
        /// Check if all items matche the criteria
        /// </summary>
        void CheckIfAllItemsMatch()
        {
            var ironManMovies = Repository.GetAllMovies()
                .Where(movie => movie.Name.StartsWith("Iron Man"));

            var areAllIronManEarlyPhases = ironManMovies
                .All(movie => movie.Phase <= 2);

            Console.WriteLine(areAllIronManEarlyPhases);
        }
    }
}
