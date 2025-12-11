using System.Diagnostics;

var startInfo = new ProcessStartInfo
{
    FileName = "dotnet",
    RedirectStandardError = false,
    RedirectStandardInput = false,
    RedirectStandardOutput = false,
};

startInfo.ArgumentList.Add("test");
startInfo.ArgumentList.Add("--logger");
startInfo.ArgumentList.Add("\"console;verbosity=normal\"");
startInfo.ArgumentList.Add("--logger");
startInfo.ArgumentList.Add("GitHubActions");

Process.Start(startInfo)?.WaitForExit();
