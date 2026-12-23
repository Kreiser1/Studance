namespace Studance.Documents.Services
{
	using System;
	using System.Collections.Frozen;
	using System.Collections.Generic;
	using System.Diagnostics;
	using System.IO;
	using System.Linq;
	using System.Threading.Tasks;

	using Python.Runtime;

	using Studance.Core.Interfaces;

	public sealed class ScriptedDocumentService : IScriptedDocumentService
	{
		public static readonly IReadOnlySet<string> AllowedModules = new HashSet<string>(StringComparer.Ordinal)
		{
			"docx",
			"zipfile",
			"io",
			"json",
			"re",
			"csv",
			"datetime"
		}.ToFrozenSet();

		public const string InputVariableName = "input_data";
		public const string OutputPathVariableName = "output_path";
		public const string TemplatePathVariableName = "template_path";

		private static readonly string[] AllowedBuiltins =
		{
			"None", "True", "False", "Exception", "ValueError", "TypeError",
			"len", "range", "enumerate", "zip", "map", "filter", "sorted",
			"str", "int", "float", "bool", "list", "dict", "set", "tuple", "bytes", "bytearray",
			"isinstance", "issubclass",
			"min", "max", "sum", "abs", "round", "print"
		};

		private static string? FindPythonDll()
		{
			string[] candidates = OperatingSystem.IsWindows()
				? ["py", "python", "python3"]
				: ["python3", "python"];

			const string queryCode =
				"import sys, os; " +
				"ver = f'{sys.version_info.major}{sys.version_info.minor}'; " +
				"dll = f'python{ver}.dll' if os.name == 'nt' else f'libpython{sys.version_info.major}.{sys.version_info.minor}.so'; " +
				"print(os.path.join(sys.base_prefix, dll))";

			foreach (string cmd in candidates)
			{
				try
				{
					using Process process = new()
					{
						StartInfo = new ProcessStartInfo
						{
							FileName = cmd,
							Arguments = $"-c \"{queryCode}\"",
							RedirectStandardOutput = true,
							RedirectStandardError = true,
							UseShellExecute = false,
							CreateNoWindow = true
						}
					};

					if (!process.Start())
						continue;

					string output = process.StandardOutput.ReadToEnd().Trim();
					process.WaitForExit(3000);

					if (process.ExitCode == 0 && File.Exists(output))
						return output;
				}
				catch { }
			}

			return null;
		}

		public Task ExecuteAsync(string scriptPath, string input, string templatePath, string outputPath)
		{
			if (!File.Exists(scriptPath))
				throw new FileNotFoundException("Скрипт не найден.", scriptPath);

			return Task.Run(() =>
			{
				string script = File.ReadAllText(scriptPath);

				if (!PythonEngine.IsInitialized)
				{
					Runtime.PythonDLL = FindPythonDll();
					PythonEngine.Initialize();
					PythonEngine.BeginAllowThreads();
				}

				using (Py.GIL())
				{
					using PyModule scope = Py.CreateScope();

					scope.Set(InputVariableName, input);
					scope.Set(OutputPathVariableName, outputPath);
					scope.Set(TemplatePathVariableName, templatePath);

					scope.Exec(script);
				}
			});
		}
	}
}
