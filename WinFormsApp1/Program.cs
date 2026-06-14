namespace WinFormsApp1;

using Serilog;
using System.Text;
using System.Windows.Forms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        // ApplicationConfiguration.Initialize();
        // Application.Run(new Form1());
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                //.WriteTo.Debug(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            Log.Information("程序启动");
            ApplicationConfiguration.Initialize();
            Log.Information("项目初始化完成");

            Application.Run(new Form1());
            Log.Information("程序正常退出");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "程序异常终止");
            
            // 显示错误对话框（GUI 应用必须用这个，不能用 Console）
            MessageBox.Show(
                $"程序发生致命错误：\n\n{ex.Message}\n\n详细信息请查看 logs 目录下的日志文件。",
                "❌ 致命错误",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}