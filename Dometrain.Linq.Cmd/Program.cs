using Dometrain.Linq.Cmd._3_FilteringAndOrdering;
using Dometrain.Linq.Cmd._4_OutputFromQueries;
using Dometrain.Linq.Cmd._5_PartialResults;

new WhereConditions().Run();
new Ordering().Run();
new DeferredExecution().Run();
new GetAllResults().Run();
new GetSingleItem().Run();
new ProjectingResults().Run();
new ChunkedResult().Run();
new GroupedResults().Run();
new SkipAndTake().Run();