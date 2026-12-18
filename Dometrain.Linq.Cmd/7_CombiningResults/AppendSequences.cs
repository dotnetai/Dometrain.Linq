using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dometrain.Linq.Cmd._7_CombiningResults
{
    public class AppendSequences : QueryRunner
    {
        public override void Run()
        {
            //ConcatenateTwoSequences();
        }

        /// <summary>
        /// Concatenate 2 sequences with similar the same element type.
        /// </summary>
        void ConcatenateTwoSequences()
        {
            var phaseOneMovies = Repository.GetPhase1Movies();
            var phaseTwoMovies = Repository.GetPhase2Movies();
            var phaseThreeMovies = Repository.GetPhase3Movies();

            var infitinySaga = phaseOneMovies
                .Concat(phaseTwoMovies)
                .Concat(phaseThreeMovies);

            PrintAll(infitinySaga);
        }
    }
}
