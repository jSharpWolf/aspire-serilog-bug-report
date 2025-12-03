// See https://aka.ms/new-console-template for more information

using Serilog;

var loggerCfg = new LoggerConfiguration()
    .WriteTo
    .Console();
var logger = loggerCfg.CreateLogger();

while (true)
{
    logger.Information("This should be written as single line.");
    await Task.Delay(1000);
}