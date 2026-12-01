namespace AdventOfCode.Common
{
    public static class InputReader
    {
        // Exe lives in <project>/bin/<Configuration>/<TFM>/, so walk up three levels.
        // Based on the exe location (not the working directory) so it works from both VS and `dotnet run`.
        private static readonly string ProjectRootPath =
            new DirectoryInfo(AppContext.BaseDirectory).Parent.Parent.Parent.FullName;

        public static string ReadInput(string fileName, string year)
        {
            return File.ReadAllText(Path.Combine(ProjectRootPath, year, "Inputs", fileName));
        }
    }
}
